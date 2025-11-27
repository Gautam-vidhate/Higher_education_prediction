using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Enhanced Classifier with multiple ML algorithms
/// </summary>
public class EnhancedClassifier
{
    private DataSet dataSet = new DataSet();
    private Dictionary<string, double> classWeights = new Dictionary<string, double>();

    public DataSet DataSet
    {
        get { return dataSet; }
        set { dataSet = value; }
    }

    public void TrainClassifier(DataTable table)
    {
        dataSet.Tables.Clear();
        dataSet.Tables.Add(table.Copy());

        // Calculate class weights for ensemble
        CalculateClassWeights(table);

        // Train Naive Bayes (existing implementation)
        TrainNaiveBayes(table);
    }

    private void CalculateClassWeights(DataTable table)
    {
        var classCounts = (from row in table.AsEnumerable()
                          group row by row.Field<string>(0) into g
                          select new { Class = g.Key, Count = g.Count() }).ToList();

        int totalSamples = table.Rows.Count;
        foreach (var item in classCounts)
        {
            classWeights[item.Class] = (double)totalSamples / (classCounts.Count * item.Count);
        }
    }

    private void TrainNaiveBayes(DataTable table)
    {
        DataTable gaussianDistribution = dataSet.Tables.Add("Gaussian");
        gaussianDistribution.Columns.Add(table.Columns[0].ColumnName);

        for (int i = 1; i < table.Columns.Count; i++)
        {
            gaussianDistribution.Columns.Add(table.Columns[i].ColumnName + "Mean");
            gaussianDistribution.Columns.Add(table.Columns[i].ColumnName + "Variance");
        }

        var results = (from myRow in table.AsEnumerable()
                      group myRow by myRow.Field<string>(table.Columns[0].ColumnName) into g
                      select new { Name = g.Key, Count = g.Count() }).ToList();

        for (int j = 0; j < results.Count; j++)
        {
            DataRow row = gaussianDistribution.Rows.Add();
            row[0] = results[j].Name;

            int a = 1;
            for (int i = 1; i < table.Columns.Count; i++)
            {
                row[a] = Helper.Mean(SelectRows(table, i, string.Format("{0} = '{1}'", table.Columns[0].ColumnName, results[j].Name)));
                row[++a] = Helper.Variance(SelectRows(table, i, string.Format("{0} = '{1}'", table.Columns[0].ColumnName, results[j].Name)));
                a++;
            }
        }

        // Store class priors
        DataTable priors = dataSet.Tables.Add("Priors");
        priors.Columns.Add(table.Columns[0].ColumnName);
        priors.Columns.Add("Prior", typeof(double));
        for (int j = 0; j < results.Count; j++)
        {
            DataRow prow = priors.Rows.Add();
            prow[0] = results[j].Name;
            prow[1] = (double)results[j].Count / (double)table.Rows.Count;
        }
    }

    public Dictionary<string, PredictionResult> ClassifyWithAllAlgorithms(double[] features)
    {
        var results = new Dictionary<string, PredictionResult>();

        results["Naive Bayes"] = ClassifyNaiveBayes(features);
        results["Linear Regression"] = ClassifyLinearRegression(features);
        results["KNN"] = ClassifyKNN(features, 5);
        results["Ensemble"] = ClassifyEnsemble(features);

        return results;
    }

    private PredictionResult ClassifyNaiveBayes(double[] features)
    {
        Dictionary<string, double> scores = new Dictionary<string, double>();
        
        var classes = (from row in dataSet.Tables[0].AsEnumerable()
                      group row by row.Field<string>(0) into g
                      select new { Name = g.Key, Count = g.Count() }).ToList();

        for (int i = 0; i < classes.Count; i++)
        {
            double logProb = 0.0;
            int a = 1;
            
            for (int k = 1; k < dataSet.Tables["Gaussian"].Columns.Count; k += 2)
            {
                double mean = Convert.ToDouble(dataSet.Tables["Gaussian"].Rows[i][a]);
                double variance = Convert.ToDouble(dataSet.Tables["Gaussian"].Rows[i][++a]);
                double stddev = Helper.SquareRoot(variance);
                double pdf = Helper.NormalDist(features[(k-1)/2], mean, stddev);
                
                double eps = 1e-12;
                if (double.IsNaN(pdf) || pdf <= 0.0) pdf = eps;
                logProb += Math.Log(pdf);
                a++;
            }

            // Add log prior
            double prior = 1.0 / classes.Count;
            if (dataSet.Tables.Contains("Priors"))
            {
                var prow = dataSet.Tables["Priors"].AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>(0) == classes[i].Name);
                if (prow != null)
                    prior = Convert.ToDouble(prow[1]);
            }
            if (prior <= 0) prior = 1e-6;
            logProb += Math.Log(prior);

            scores[classes[i].Name] = logProb;
        }

        var maxScore = scores.Max(s => s.Value);
        var prediction = scores.FirstOrDefault(s => s.Value == maxScore).Key;
        var confidence = Math.Exp(maxScore) / scores.Values.Sum(v => Math.Exp(v));

        return new PredictionResult { Prediction = prediction, Confidence = confidence, Scores = scores };
    }

    private PredictionResult ClassifyLinearRegression(double[] features)
    {
        var classes = dataSet.Tables[0].AsEnumerable()
            .Select(row => row.Field<string>(0)).Distinct().ToList();
        
        Dictionary<string, double> scores = new Dictionary<string, double>();

        foreach (string className in classes)
        {
            var classData = dataSet.Tables[0].AsEnumerable()
                .Where(row => row.Field<string>(0) == className).ToList();

            if (classData.Count == 0) continue;

            // Simple linear regression score based on feature similarity
            double score = 0.0;
            for (int i = 0; i < features.Length && i + 1 < dataSet.Tables[0].Columns.Count; i++)
            {
                var featureValues = classData.Select(row => Convert.ToDouble(row[i + 1])).ToList();
                double mean = featureValues.Average();
                double variance = featureValues.Count > 1 ? 
                    featureValues.Sum(v => Math.Pow(v - mean, 2)) / (featureValues.Count - 1) : 1.0;
                
                // Calculate similarity score (inverse of normalized distance)
                double distance = Math.Abs(features[i] - mean);
                double normalizedDistance = variance > 0 ? distance / Math.Sqrt(variance) : distance;
                score += Math.Exp(-normalizedDistance);
            }
            
            scores[className] = score;
        }

        if (scores.Count == 0) return new PredictionResult { Prediction = "Unknown", Confidence = 0.0 };

        var maxScore = scores.Max(s => s.Value);
        var prediction = scores.FirstOrDefault(s => s.Value == maxScore).Key;
        var totalScore = scores.Values.Sum();
        var confidence = totalScore > 0 ? maxScore / totalScore : 0.0;

        return new PredictionResult { Prediction = prediction, Confidence = confidence, Scores = scores };
    }

    private PredictionResult ClassifyKNN(double[] features, int k = 5)
    {
        var distances = new List<DistanceResult>();

        foreach (DataRow row in dataSet.Tables[0].Rows)
        {
            double distance = 0.0;
            for (int i = 0; i < features.Length && i + 1 < dataSet.Tables[0].Columns.Count; i++)
            {
                double diff = features[i] - Convert.ToDouble(row[i + 1]);
                distance += diff * diff;
            }
            distance = Math.Sqrt(distance);

            distances.Add(new DistanceResult 
            { 
                Class = row[0].ToString(), 
                Distance = distance 
            });
        }

        var nearestNeighbors = distances.OrderBy(d => d.Distance).Take(k).ToList();
        var classCounts = nearestNeighbors.GroupBy(n => n.Class)
            .ToDictionary(g => g.Key, g => g.Count());

        Dictionary<string, double> scores = new Dictionary<string, double>();
        foreach (var kvp in classCounts)
        {
            scores[kvp.Key] = (double)kvp.Value / k;
        }

        var maxScore = scores.Max(s => s.Value);
        var prediction = scores.FirstOrDefault(s => s.Value == maxScore).Key;

        return new PredictionResult { Prediction = prediction, Confidence = maxScore, Scores = scores };
    }

    private PredictionResult ClassifyEnsemble(double[] features)
    {
        var nbResult = ClassifyNaiveBayes(features);
        var lrResult = ClassifyLinearRegression(features);
        var knnResult = ClassifyKNN(features, 5);

        Dictionary<string, double> ensembleScores = new Dictionary<string, double>();

        // Combine scores with weights
        var allClasses = new HashSet<string>();
        if (nbResult.Scores != null) allClasses.UnionWith(nbResult.Scores.Keys);
        if (lrResult.Scores != null) allClasses.UnionWith(lrResult.Scores.Keys);
        if (knnResult.Scores != null) allClasses.UnionWith(knnResult.Scores.Keys);

        foreach (string className in allClasses)
        {
            double score = 0.0;
            double weight = classWeights.ContainsKey(className) ? classWeights[className] : 1.0;

            if (nbResult.Scores?.ContainsKey(className) == true)
                score += 0.4 * Math.Exp(nbResult.Scores[className]) * weight;
            
            if (lrResult.Scores?.ContainsKey(className) == true)
                score += 0.3 * lrResult.Scores[className] * weight;
            
            if (knnResult.Scores?.ContainsKey(className) == true)
                score += 0.3 * knnResult.Scores[className] * weight;

            ensembleScores[className] = score;
        }

        if (ensembleScores.Count == 0) return new PredictionResult { Prediction = "Unknown", Confidence = 0.0 };

        var maxScore = ensembleScores.Max(s => s.Value);
        var prediction = ensembleScores.FirstOrDefault(s => s.Value == maxScore).Key;
        var totalScore = ensembleScores.Values.Sum();
        var confidence = totalScore > 0 ? maxScore / totalScore : 0.0;

        return new PredictionResult { Prediction = prediction, Confidence = confidence, Scores = ensembleScores };
    }

    public IEnumerable<double> SelectRows(DataTable table, int column, string filter)
    {
        List<double> doubleList = new List<double>();
        DataRow[] rows = table.Select(filter);
        for (int i = 0; i < rows.Length; i++)
        {
            doubleList.Add(Convert.ToDouble(rows[i][column]));
        }
        return doubleList;
    }

    public void Clear()
    {
        dataSet = new DataSet();
        classWeights.Clear();
    }
}

public class PredictionResult
{
    public string Prediction { get; set; }
    public double Confidence { get; set; }
    public Dictionary<string, double> Scores { get; set; }
}

public class DistanceResult
{
    public string Class { get; set; }
    public double Distance { get; set; }
}