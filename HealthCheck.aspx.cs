using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class HealthCheck : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        try
        {
            var csSettings = ConfigurationManager.ConnectionStrings["Password"];
            if (csSettings == null)
            {
                lblStatus.Text = "Connection string 'Password' not found in Web.config.";
                return;
            }

            string cs = csSettings.ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                lblStatus.Text += "DB connection: OK<br/>";

                try
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM trainingdata", con))
                    {
                        object o = cmd.ExecuteScalar();
                        lblStatus.Text += "trainingdata rows: " + (o == null ? "0" : o.ToString()) + "<br/>";
                    }
                }
                catch (Exception ex)
                {
                    lblStatus.Text += "Could not query 'trainingdata' table: " + ex.Message + "<br/>";
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text += "DB check failed: " + ex.Message;
        }
    }
}
