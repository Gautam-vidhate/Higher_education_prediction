using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EnhancedResult : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Password"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTestResults();
            PerformEnhancedPrediction();
        }
    }

    private void LoadTestResults()
    {
        // Load test scores from session or database
        if (Session["testScores"] != null)
        {
            var testScores = (Dictionary<string, int>)Session["testScores"];
            
            score.Text = testScores.ContainsKey("aptitude") ? testScores["aptitude"].ToString() : "0";
            score1.Text = testScores.ContainsKey("maths") ? testScores["maths"].ToString() : "0";
            score2.Text = testScores.ContainsKey("english") ? testScores["english"].ToString() : "0";
            
            aq.Text = testScores.ContainsKey("aptitudeAnswered") ? testScores["aptitudeAnswered"].ToString() : "0";
            aq1.Text = testScores.ContainsKey("mathsAnswered") ? testScores["mathsAnswered"].ToString() : "0";
            aq2.Text = testScores.ContainsKey("englishAnswered") ? testScores["englishAnswered"].ToString() : "0";
            
            total.Text = total1.Text = total2.Text = "15";
            
            uq.Text = (15 - Convert.ToInt32(aq.Text)).ToString();
            uq1.Text = (15 - Convert.ToInt32(aq1.Text)).ToString();
            uq2.Text = (15 - Convert.ToInt32(aq2.Text)).ToString();
        }
        else
        {
            // Default values if no session data
            score.Text = score1.Text = score2.Text = "0";
            total.Text = total1.Text = total2.Text = "15";
            aq.Text = aq1.Text = aq2.Text = "0";
            uq.Text = uq1.Text = uq2.Text = "15";
        }
    }

    private void PerformEnhancedPrediction()
    {
        try
        {
            string uid = Session["id"]?.ToString() ?? "1";
            
            // Get user's SSC and HSC marks
            SqlDataAdapter da = new SqlDataAdapter($"select ssc,hsc from register where sid='{uid}'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            
            string ssc = "75", hsc = "75"; // Default values
            if (ds.Tables[0].Rows.Count > 0)
            {
                ssc = ds.Tables[0].Rows[0][0].ToString();
                hsc = ds.Tables[0].Rows[0][1].ToString();
            }

            // Get subject marks
            var subjectMarks = GetSubjectMarks(uid);

            // Prepare training data
            DataTable trainingTable = PrepareTrainingData();
            
            // Create enhanced classifier
            EnhancedClassifier classifier = new EnhancedClassifier();
            classifier.TrainClassifier(trainingTable);

            // Prepare features for prediction
            double[] features = {
                Convert.ToDouble(score.Text),
                Convert.ToDouble(score1.Text),
                Convert.ToDouble(score2.Text),
                Convert.ToDouble(ssc),
                Convert.ToDouble(hsc),
                subjectMarks[0], subjectMarks[1], subjectMarks[2], // SSC top 3
                subjectMarks[3], subjectMarks[4], subjectMarks[5]  // HSC top 3
            };

            // Get predictions from all algorithms
            var predictions = classifier.ClassifyWithAllAlgorithms(features);

            // Display results
            DisplayPredictionResults(predictions);
            
            // Generate recommendations
            GenerateRecommendations(predictions["Ensemble"].Prediction);

        }
        catch (Exception ex)
        {
            // Handle errors gracefully
            nbPrediction.Text = lrPrediction.Text = knnPrediction.Text = ensemblePrediction.Text = "Error in prediction";
            nbConfidence.Text = lrConfidence.Text = knnConfidence.Text = ensembleConfidence.Text = "0";
            nbConfidenceBar.Text = lrConfidenceBar.Text = knnConfidenceBar.Text = ensembleConfidenceBar.Text = "0";
        }
    }

    private double[] GetSubjectMarks(string uid)
    {
        double[] marks = new double[6]; // SSC top 3, HSC top 3
        
        try
        {
            // Get SSC marks
            SqlDataAdapter sscDa = new SqlDataAdapter($"select top 3 marks from marks_details where course='SSC' and uid='{uid}' order by marks desc", con);
            DataSet sscDs = new DataSet();
            sscDa.Fill(sscDs);
            
            for (int i = 0; i < Math.Min(3, sscDs.Tables[0].Rows.Count); i++)
            {
                marks[i] = Convert.ToDouble(sscDs.Tables[0].Rows[i][0]);
            }

            // Get HSC marks
            SqlDataAdapter hscDa = new SqlDataAdapter($"select top 3 marks from marks_details where course='HSC' and uid='{uid}' order by marks desc", con);
            DataSet hscDs = new DataSet();
            hscDa.Fill(hscDs);
            
            for (int i = 0; i < Math.Min(3, hscDs.Tables[0].Rows.Count); i++)
            {
                marks[i + 3] = Convert.ToDouble(hscDs.Tables[0].Rows[i][0]);
            }
        }
        catch
        {
            // Default marks if no data found
            for (int i = 0; i < 6; i++)
                marks[i] = 75.0;
        }

        return marks;
    }

    private DataTable PrepareTrainingData()
    {
        DataTable table = new DataTable();
        table.Columns.Add("Stream");
        table.Columns.Add("Aptitude", typeof(double));
        table.Columns.Add("Maths", typeof(double));
        table.Columns.Add("English", typeof(double));
        table.Columns.Add("SSC", typeof(double));
        table.Columns.Add("HSC", typeof(double));
        table.Columns.Add("sm1", typeof(double));
        table.Columns.Add("sm2", typeof(double));
        table.Columns.Add("sm3", typeof(double));
        table.Columns.Add("hm1", typeof(double));
        table.Columns.Add("hm2", typeof(double));
        table.Columns.Add("hm3", typeof(double));

        SqlDataAdapter da = new SqlDataAdapter("select mstream,apti,maths,eng,ssc,hsc,sscm1,sscm2,sscm3,hscm1,hscm2,hscm3 from trainingdata", con);
        DataSet ds = new DataSet();
        da.Fill(ds);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            table.Rows.Add(
                row[0].ToString(),
                Convert.ToDouble(row[1]),
                Convert.ToDouble(row[2]),
                Convert.ToDouble(row[3]),
                Convert.ToDouble(row[4]),
                Convert.ToDouble(row[5]),
                Convert.ToDouble(row[6]),
                Convert.ToDouble(row[7]),
                Convert.ToDouble(row[8]),
                Convert.ToDouble(row[9]),
                Convert.ToDouble(row[10]),
                Convert.ToDouble(row[11])
            );
        }

        return table;
    }

    private void DisplayPredictionResults(Dictionary<string, PredictionResult> predictions)
    {
        // Naive Bayes
        if (predictions.ContainsKey("Naive Bayes"))
        {
            var nb = predictions["Naive Bayes"];
            nbPrediction.Text = nb.Prediction ?? "Unknown";
            nbConfidence.Text = (nb.Confidence * 100).ToString("F1");
            nbConfidenceBar.Text = (nb.Confidence * 100).ToString("F0");
        }

        // Linear Regression
        if (predictions.ContainsKey("Linear Regression"))
        {
            var lr = predictions["Linear Regression"];
            lrPrediction.Text = lr.Prediction ?? "Unknown";
            lrConfidence.Text = (lr.Confidence * 100).ToString("F1");
            lrConfidenceBar.Text = (lr.Confidence * 100).ToString("F0");
        }

        // KNN
        if (predictions.ContainsKey("KNN"))
        {
            var knn = predictions["KNN"];
            knnPrediction.Text = knn.Prediction ?? "Unknown";
            knnConfidence.Text = (knn.Confidence * 100).ToString("F1");
            knnConfidenceBar.Text = (knn.Confidence * 100).ToString("F0");
        }

        // Ensemble
        if (predictions.ContainsKey("Ensemble"))
        {
            var ensemble = predictions["Ensemble"];
            ensemblePrediction.Text = ensemble.Prediction ?? "Unknown";
            ensembleConfidence.Text = (ensemble.Confidence * 100).ToString("F1");
            ensembleConfidenceBar.Text = (ensemble.Confidence * 100).ToString("F0");
        }
    }

    private void GenerateRecommendations(string primaryPrediction)
    {
        try
        {
            // Get related courses based on test scores
            string query = $@"
                SELECT DISTINCT mstream 
                FROM trainingdata 
                WHERE apti <= {Convert.ToInt32(score.Text) + 2} 
                AND maths <= {Convert.ToInt32(score1.Text) + 2} 
                AND eng <= {Convert.ToInt32(score2.Text) + 2}
                ORDER BY mstream";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            string recommendations = "<ul class='course-list'>";
            
            // Add primary prediction first
            if (!string.IsNullOrEmpty(primaryPrediction))
            {
                recommendations += $"<li class='course-item'><strong>🎯 Primary Recommendation:</strong> {primaryPrediction}</li>";
            }

            // Add other suitable courses
            foreach (DataRow row in dt.Rows)
            {
                string course = row[0].ToString();
                if (course != primaryPrediction)
                {
                    recommendations += $"<li class='course-item'>📚 {course}</li>";
                }
            }

            recommendations += "</ul>";
            recommendationsList.Text = recommendations;
        }
        catch
        {
            recommendationsList.Text = "<ul class='course-list'><li class='course-item'>Unable to generate recommendations at this time.</li></ul>";
        }
    }
}