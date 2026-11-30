using System;
using System.Web.UI;
using System.IO;
namespace Lab5
{
    public partial class WebForm1 : Page
    {
        private string dataPath;
        protected void Page_Load(object sender, EventArgs e)
        {
            dataPath = Server.MapPath("~/Test2");

            File.Delete(Server.MapPath("~/Results/Results.txt"));

            if (!IsPostBack)
            {
                PopulateDateDropDown();
                ResultsPanel1.Visible = false;
                ResultsPanel2.Visible = false;
                LabelError.Visible = false;
            }
        }
        
        protected void Button1_Click(object sender, EventArgs e)
        {
            ClearError();
            try
            {
               
                ExecuteInactiveHours();
                RenderInitialDataServers();
                RenderInitialDataLogs();
            }
            catch (Exception ex)
            {
                ResultsPanel1.Visible = false;
                ResultsPanel2.Visible = false;
                ShowError(ex.Message);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            ClearError();
            try
            {
                string selected = DropDownListDates.SelectedValue;

                if (string.IsNullOrEmpty(selected))
                    throw new Exception("Select data from the DropDownList.");

                if (!DateTime.TryParse(selected, out DateTime selectedDate))
                    throw new Exception($"Incorrect data form: '{selected}'.");

               
                ExecuteLeastActiveSenders(selectedDate);
                RenderInitialDataServers();
                RenderInitialDataLogs();
            }
            catch (Exception ex)
            {
                ResultsPanel1.Visible = false;
                ResultsPanel2.Visible = false;
                ShowError(ex.Message);
            }
        }
    }
}
