using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ManageQuestions : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Password"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadStatistics();
            LoadQuestions();
        }
    }

    private void LoadStatistics()
    {
        try
        {
            con.Open();
            
            // Total questions
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM questions", con))
            {
                lblTotalQuestions.Text = cmd.ExecuteScalar().ToString();
            }
            
            // Aptitude questions
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM questions WHERE type = 'Aptitude'", con))
            {
                lblAptitudeCount.Text = cmd.ExecuteScalar().ToString();
            }
            
            // Maths questions
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM questions WHERE type = 'Maths'", con))
            {
                lblMathsCount.Text = cmd.ExecuteScalar().ToString();
            }
            
            // English questions
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM questions WHERE type = 'English'", con))
            {
                lblEnglishCount.Text = cmd.ExecuteScalar().ToString();
            }
            
            con.Close();
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }

    private void LoadQuestions()
    {
        try
        {
            string query = "SELECT qid, type, question, a1, a2, a3, a4, ans FROM questions";
            
            if (!string.IsNullOrEmpty(ddlFilterType.SelectedValue))
            {
                query += " WHERE type = @type";
            }
            
            query += " ORDER BY qid DESC";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(ddlFilterType.SelectedValue))
                {
                    cmd.Parameters.AddWithValue("@type", ddlFilterType.SelectedValue);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        rptQuestions.DataSource = dt;
                        rptQuestions.DataBind();
                        pnlNoQuestions.Visible = false;
                    }
                    else
                    {
                        rptQuestions.DataSource = null;
                        rptQuestions.DataBind();
                        pnlNoQuestions.Visible = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle error
            pnlNoQuestions.Visible = true;
        }
    }

    protected void ddlFilterType_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadQuestions();
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        LoadStatistics();
        LoadQuestions();
    }

    protected void rptQuestions_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteQuestion")
        {
            string qid = e.CommandArgument.ToString();
            DeleteQuestion(qid);
        }
    }

    private void DeleteQuestion(string qid)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM questions WHERE qid = @qid", con))
            {
                cmd.Parameters.AddWithValue("@qid", qid);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsAffected > 0)
                {
                    LoadStatistics();
                    LoadQuestions();
                    Page.ClientScript.RegisterStartupScript(GetType(), "success", "alert('Question deleted successfully!');", true);
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(GetType(), "error", "alert('Failed to delete question!');", true);
                }
            }
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            Page.ClientScript.RegisterStartupScript(GetType(), "error", "alert('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }
}