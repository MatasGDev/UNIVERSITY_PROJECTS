using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Lab4.Classes;
namespace Lab4
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private string DataPath;
        private string ResultsPath;
        private string KartojasiPath;
        private string DidziausiPath;
        private string MikrorajonaiPath;
        protected void Page_Load(object sender, EventArgs e)
        {
            ErrorLabel.Visible = false;
            ErrorLabel.Text = "";
        }
        
        protected void Button1_Click(object sender, EventArgs e)
        {
            DataPath = Server.MapPath("~/App_Data");
            ResultsPath = Path.Combine(DataPath, "Results.txt");
            KartojasiPath = Path.Combine(DataPath, "Kartojasi.csv");
            DidziausiPath = Path.Combine(DataPath, "Didziausi.csv");
            MikrorajonaiPath = Path.Combine(DataPath, "Mikrorajonai.csv");

    
            try
            {
                DeleteOldFiles();
            }
            catch
            {
                string error = "Cannot use result files.";

                ErrorLabel.Text = error;
                ErrorLabel.Visible = true;
                
                string cleanMessage = error.Replace("'", "").Replace("\r", "").Replace("\n", " ");

                HttpContext.Current.Response.Write($"<script>alert('Klaida: {cleanMessage}');</script>");
                return;
            }


            if (FileUpload1.HasFiles)
            {
                List<string> SelectedFiles = new List<string>();

                List<HttpPostedFile> PostedFiles = FileUpload1.PostedFiles.ToList();

                PostedFileSave(PostedFiles, ref SelectedFiles);

                Label3.Text = $"Įkelta failų: {FileUpload1.PostedFiles.Count}";

                ExecuteTask(SelectedFiles);
            }
            else
            {
                Label3.Text = "Nepasirinkti jokie failai.";
            }

        }
    }
}