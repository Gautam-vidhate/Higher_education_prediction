using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EnhancedTrainingData : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Password"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["add"] == "add")
            {
                Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", "alert('Successfully Data Submitted !!!')", true);
                Session["add"] = "";
            }
            LoadMainStreams();
            LoadStatistics();
            LoadRecentData();
        }
    }

    private void LoadMainStreams()
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter("select distinct stream from main_stream", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add("--Select--");
            
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DropDownList2.Items.Add(ds.Tables[0].Rows[i][0].ToString());
                }
            }
        }
        catch (Exception ex)
        {
            // Handle error
        }
    }

    private void LoadStatistics()
    {
        try
        {
            // Get total records
            SqlDataAdapter da = new SqlDataAdapter("select count(*) from trainingdata", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalRecords.Text = dt.Rows[0][0].ToString();

            // Get unique streams
            da = new SqlDataAdapter("select count(distinct mstream) from trainingdata", con);
            dt = new DataTable();
            da.Fill(dt);
            lblUniqueStreams.Text = dt.Rows[0][0].ToString();

            // Get average scores
            da = new SqlDataAdapter("select avg(cast(apti as float)), avg(cast(maths as float)) from trainingdata", con);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                lblAvgAptitude.Text = Convert.ToDouble(dt.Rows[0][0]).ToString("F1");
                lblAvgMaths.Text = Convert.ToDouble(dt.Rows[0][1]).ToString("F1");
            }

            // Calculate performance distribution
            CalculatePerformanceDistribution();
        }
        catch (Exception ex)
        {
            // Handle error
            lblTotalRecords.Text = "0";
            lblUniqueStreams.Text = "0";
            lblAvgAptitude.Text = "0";
            lblAvgMaths.Text = "0";
        }
    }

    private void CalculatePerformanceDistribution()
    {
        try
        {
            // Get total count
            SqlDataAdapter da = new SqlDataAdapter("select count(*) from trainingdata", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            int totalRecords = Convert.ToInt32(dt.Rows[0][0]);

            if (totalRecords > 0)
            {
                // High performers (average score > 12)
                da = new SqlDataAdapter("select count(*) from trainingdata where (cast(apti as float) + cast(maths as float) + cast(eng as float))/3 > 12", con);
                dt = new DataTable();
                da.Fill(dt);
                int highPerformers = Convert.ToInt32(dt.Rows[0][0]);
                lblHighPerformers.Text = ((double)highPerformers / totalRecords * 100).ToString("F0");

                // Average performers (score 8-12)
                da = new SqlDataAdapter("select count(*) from trainingdata where (cast(apti as float) + cast(maths as float) + cast(eng as float))/3 between 8 and 12", con);
                dt = new DataTable();
                da.Fill(dt);
                int avgPerformers = Convert.ToInt32(dt.Rows[0][0]);
                lblAvgPerformers.Text = ((double)avgPerformers / totalRecords * 100).ToString("F0");

                // Low performers (score < 8)
                da = new SqlDataAdapter("select count(*) from trainingdata where (cast(apti as float) + cast(maths as float) + cast(eng as float))/3 < 8", con);
                dt = new DataTable();
                da.Fill(dt);
                int lowPerformers = Convert.ToInt32(dt.Rows[0][0]);
                lblLowPerformers.Text = ((double)lowPerformers / totalRecords * 100).ToString("F0");
            }
        }
        catch (Exception ex)
        {
            lblHighPerformers.Text = "0";
            lblAvgPerformers.Text = "0";
            lblLowPerformers.Text = "0";
        }
    }

    private void LoadRecentData()
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter("select top 10 mstream, stream, apti, maths, eng, ssc, hsc from trainingdata order by id desc", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        catch (Exception ex)
        {
            // Handle error
        }
    }

    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Add("--Select--");
            
            if (DropDownList2.SelectedItem.Text != "--Select--")
            {
                SqlDataAdapter da = new SqlDataAdapter($"select name from main_stream where stream='{DropDownList2.SelectedItem.Text}'", con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DropDownList1.Items.Add(ds.Tables[0].Rows[i][0].ToString());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle error
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            // Validation
            if (DropDownList2.SelectedItem.Text == "--Select--")
            {
                Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", "alert('Please select Main Stream!')", true);
                return;
            }
            
            if (DropDownList1.SelectedItem.Text == "--Select--")
            {
                Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", "alert('Please select Specific Stream!')", true);
                return;
            }

            // Validate numeric inputs
            if (!IsValidScore(TextBox1.Text, "Aptitude") ||
                !IsValidScore(TextBox2.Text, "Mathematics") ||
                !IsValidScore(TextBox3.Text, "English") ||
                !IsValidPercentage(TextBox4.Text, "SSC") ||
                !IsValidPercentage(TextBox5.Text, "HSC"))
            {
                return;
            }

            // Insert data with additional fields for enhanced ML
            con.Open();
            string query = @"insert into trainingdata 
                           (mstream, stream, apti, maths, eng, ssc, hsc, sscm1, sscm2, sscm3, hscm1, hscm2, hscm3) 
                           values (@mstream, @stream, @apti, @maths, @eng, @ssc, @hsc, @sscm1, @sscm2, @sscm3, @hscm1, @hscm2, @hscm3)";
            
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@mstream", DropDownList2.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@stream", DropDownList1.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@apti", TextBox1.Text);
            cmd.Parameters.AddWithValue("@maths", TextBox2.Text);
            cmd.Parameters.AddWithValue("@eng", TextBox3.Text);
            cmd.Parameters.AddWithValue("@ssc", TextBox4.Text);
            cmd.Parameters.AddWithValue("@hsc", TextBox5.Text);
            
            // Generate sample subject marks (in real scenario, these would be input fields)
            Random rand = new Random();
            double sscBase = Convert.ToDouble(TextBox4.Text);
            double hscBase = Convert.ToDouble(TextBox5.Text);
            
            cmd.Parameters.AddWithValue("@sscm1", Math.Min(100, sscBase + rand.Next(-5, 6)));
            cmd.Parameters.AddWithValue("@sscm2", Math.Min(100, sscBase + rand.Next(-5, 6)));
            cmd.Parameters.AddWithValue("@sscm3", Math.Min(100, sscBase + rand.Next(-5, 6)));
            cmd.Parameters.AddWithValue("@hscm1", Math.Min(100, hscBase + rand.Next(-5, 6)));
            cmd.Parameters.AddWithValue("@hscm2", Math.Min(100, hscBase + rand.Next(-5, 6)));
            cmd.Parameters.AddWithValue("@hscm3", Math.Min(100, hscBase + rand.Next(-5, 6)));
            
            cmd.ExecuteNonQuery();
            con.Close();

            // Clear form
            ClearForm();
            
            // Reload statistics and data
            LoadStatistics();
            LoadRecentData();
            
            Session["add"] = "add";
            Response.Redirect("EnhancedTrainingData.aspx");
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", $"alert('Error: {ex.Message}')", true);
        }
    }

    private bool IsValidScore(string score, string fieldName)
    {
        if (string.IsNullOrEmpty(score))
        {
            Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", $"alert('Please enter {fieldName} score!')", true);
            return false;
        }

        if (!int.TryParse(score, out int value) || value < 0 || value > 15)
        {
            Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", $"alert('{fieldName} score must be between 0 and 15!')", true);
            return false;
        }

        return true;
    }

    private bool IsValidPercentage(string percentage, string fieldName)
    {
        if (string.IsNullOrEmpty(percentage))
        {
            Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", $"alert('Please enter {fieldName} percentage!')", true);
            return false;
        }

        if (!double.TryParse(percentage, out double value) || value < 0 || value > 100)
        {
            Page.ClientScript.RegisterStartupScript(GetType(), "msgtype", $"alert('{fieldName} percentage must be between 0 and 100!')", true);
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        DropDownList2.SelectedIndex = 0;
        DropDownList1.Items.Clear();
        DropDownList1.Items.Add("--Select--");
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox4.Text = "";
        TextBox5.Text = "";
    }
}