using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace Lab3
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private string driverFilePath;
        private string carFilePath;
        private string OutputFile;
        private string InitialData;
        protected void Page_Load(object sender, EventArgs e)
        {
            OutputFile = Server.MapPath("~/App_Data/Results.txt");
            InitialData = Server.MapPath("~/App_Data/InitialData.txt");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int min = int.Parse(TextBoxMin.Text);
            int max = int.Parse(TextBoxMax.Text);

            Label4.Visible = false;
            Label8.Visible = false;

            if (!FileUpload1.HasFile|| !FileUpload2.HasFile)
            {
                Label4.Text = "Nepasirinkti failai";
                Label4.Visible = true;
                return;
            }
            if (min >= max)
            {
                Label4.Text = "Klaida: 'Nuo' turi būti mažesnis už 'Iki'.";
                Label4.Visible = true;
                return;
            }

            driverFilePath = Server.MapPath("~/App_Data/") + FileUpload1.FileName;
            carFilePath = Server.MapPath("~/App_Data/") + FileUpload2.FileName;

            FileUpload1.SaveAs(driverFilePath);
            FileUpload2.SaveAs(carFilePath);
           

            File.Delete(OutputFile);

            ExecuteTask();
        }
    }
}