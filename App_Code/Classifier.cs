using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Classifier
/// </summary>
public class Classifier
{
    private DataSet dataSet = new DataSet();

    public DataSet DataSet
    {
        get { return dataSet; }
        set { dataSet = value; }
    }

    public void TrainClassifier(DataTable table)
    {
        dataSet.Tables.Add(table);

        //table
        DataTable GaussianDistribution = dataSet.Tables.Add("Gaussian");
        GaussianDistribution.Columns.Add(table.Columns[0].ColumnName);

        //columns
        for (int i = 1; i < table.Columns.Count; i++)
        {
            GaussianDistribution.Columns.Add(table.Columns[i].ColumnName + "Mean");
            GaussianDistribution.Columns.Add(table.Columns[i].ColumnName + "Variance");
        }

    //calc data: find distinct class labels and their counts
    var results = (from myRow in table.AsEnumerable()
               group myRow by myRow.Field<string>(table.Columns[0].ColumnName) into g
               select new { Name = g.Key, Count = g.Count() }).ToList();

        for (int j = 0; j < results.Count; j++)
        {
            DataRow row = GaussianDistribution.Rows.Add();
            row[0] = results[j].Name;

            int a = 1;
            for (int i = 1; i < table.Columns.Count; i++)
            {
                row[a] = Helper.Mean(SelectRows(table, i, string.Format("{0} = '{1}'", table.Columns[0].ColumnName, results[j].Name)));
                row[++a] = Helper.Variance(SelectRows(table, i, string.Format("{0} = '{1}'", table.Columns[0].ColumnName, results[j].Name)));
                a++;
            }
        }
        // Store class priors as an extra table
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

    public string Classify(double[] obj)
    {
        // Use log probabilities to avoid underflow; score stores log-probabilities
        Dictionary<string, double> score = new Dictionary<string, double>();

        var results = (from myRow in dataSet.Tables[0].AsEnumerable()
                       group myRow by myRow.Field<string>(dataSet.Tables[0].Columns[0].ColumnName) into g
                       select new { Name = g.Key, Count = g.Count() }).ToList();

        // For each class, compute sum of log(pdf(feature|class)) + log(prior)
        for (int i = 0; i < results.Count; i++)
        {
            double logProb = 0.0;
            int a = 1, b = 1;
            for (int k = 1; k < dataSet.Tables["Gaussian"].Columns.Count; k = k + 2)
            {
                double mean = Convert.ToDouble(dataSet.Tables["Gaussian"].Rows[i][a]);
                double variance = Convert.ToDouble(dataSet.Tables["Gaussian"].Rows[i][++a]);
                double stddev = Helper.SquareRoot(variance);
                double pdf = Helper.NormalDist(obj[b - 1], mean, stddev);
                // Avoid log(0) by clamping pdf to a tiny positive value
                double eps = 1e-12;
                if (double.IsNaN(pdf) || pdf <= 0.0) pdf = eps;
                logProb += Math.Log(pdf);
                a++; b++;
            }

            // add log prior if available
            double prior = 1.0 / results.Count;
            if (dataSet.Tables.Contains("Priors"))
            {
                var prow = dataSet.Tables["Priors"].AsEnumerable().FirstOrDefault(r => r.Field<string>(0) == results[i].Name);
                if (prow != null)
                {
                    prior = Convert.ToDouble(prow[1]);
                }
            }
            if (prior <= 0) prior = 1e-6;
            logProb += Math.Log(prior);

            score.Add(results[i].Name, logProb);
        }

        // pick class with maximum log-probability
        double maxOne = score.Max(c => c.Value);
        var name = (from c in score
                    where c.Value == maxOne
                    select c.Key).FirstOrDefault();
        return name;
    }

    #region Helper Function

    public IEnumerable<double> SelectRows(DataTable table, int column, string filter)
    {
        List<double> _doubleList = new List<double>();
        DataRow[] rows = table.Select(filter);
        for (int i = 0; i < rows.Length; i++)
        {
            double cl = (double)rows[i][column];
            _doubleList.Add((double)rows[i][column]);
        }

        return _doubleList;
    }

    public void Clear()
    {
        dataSet = new DataSet();
    }

    #endregion
}
