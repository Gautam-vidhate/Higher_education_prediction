using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class AddQuestions : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Password"].ConnectionString);
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadQuestionCount();
        }
        
        if (Session["add"] == "add")
        {
            ShowMessage("Question added successfully!", "success");
            Session["add"] = "";
            LoadQuestionCount();
        }
        
        // Add client-side validation
        Button1.OnClientClick = "return validateForm();";
    }
    
    private void LoadQuestionCount()
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM questions", con))
            {
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                lblQuestionCount.Text = $"Total Questions: {count}";
                con.Close();
            }
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            lblQuestionCount.Text = "Total Questions: 0";
        }
    }
    
    private void ShowMessage(string message, string type)
    {
        pnlMessage.Visible = true;
        lblMessage.Text = message;
        
        if (type == "success")
        {
            pnlMessage.CssClass = "success-message";
        }
        else
        {
            pnlMessage.CssClass = "error-message";
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        // Server-side validation
        if (string.IsNullOrEmpty(DropDownList1.SelectedValue))
        {
            ShowMessage("Please select a question type!", "error");
            return;
        }

        if (string.IsNullOrWhiteSpace(TextBox1.Text))
        {
            ShowMessage("Question is required!", "error");
            return;
        }

        if (string.IsNullOrWhiteSpace(TextBox2.Text) || string.IsNullOrWhiteSpace(TextBox3.Text) ||
            string.IsNullOrWhiteSpace(TextBox4.Text) || string.IsNullOrWhiteSpace(TextBox5.Text))
        {
            ShowMessage("All options are required!", "error");
            return;
        }

        if (string.IsNullOrEmpty(ddlCorrectAnswer.SelectedValue))
        {
            ShowMessage("Please select the correct answer!", "error");
            return;
        }

        try
        {
            // Get next question ID
            int count = GetNextQuestionId();
            
            // Get the correct answer text based on selected option
            string correctAnswerText = GetCorrectAnswerText();
            
            // Insert question using parameterized query
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "INSERT INTO questions (qid, type, question, a1, a2, a3, a4, ans) VALUES (@qid, @type, @question, @a1, @a2, @a3, @a4, @ans)";
                
                cmd.Parameters.AddWithValue("@qid", count);
                cmd.Parameters.AddWithValue("@type", DropDownList1.SelectedValue);
                cmd.Parameters.AddWithValue("@question", TextBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@a1", TextBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@a2", TextBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@a3", TextBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@a4", TextBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@ans", correctAnswerText);
                
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            
            // Clear form fields
            ClearForm();
            
            Session["add"] = "add";
            Response.Redirect("AddQuestions.aspx");
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            ShowMessage("Error adding question: " + ex.Message, "error");
        }
    }
    
    private string GetCorrectAnswerText()
    {
        switch (ddlCorrectAnswer.SelectedValue)
        {
            case "A": return TextBox2.Text.Trim();
            case "B": return TextBox3.Text.Trim();
            case "C": return TextBox4.Text.Trim();
            case "D": return TextBox5.Text.Trim();
            default: return "";
        }
    }
    
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearForm();
        pnlMessage.Visible = false;
    }
    
    private int GetNextQuestionId()
    {
        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 qid FROM questions ORDER BY qid DESC", con))
        {
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt32(ds.Tables[0].Rows[0][0]) + 1;
                }
                return 101;
            }
        }
    }
    
    private void ClearForm()
    {
        DropDownList1.SelectedIndex = 0;
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox4.Text = "";
        TextBox5.Text = "";
        ddlCorrectAnswer.SelectedIndex = 0;
        pnlMessage.Visible = false;
    }
}