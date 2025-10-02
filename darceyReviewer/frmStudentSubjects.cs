using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace darceyReviewer
{
    public partial class frmStudentSubjects : Form
    {
        string filter;
        public frmStudentSubjects(string filter_data)
        {
            InitializeComponent();
            this.filter = filter_data;
        }

        private void frmStudentSubjects_Load(object sender, EventArgs e)
        {
            this.dataTableBindingSource.Filter = "course_code = '"+filter+"'";
            // TODO: This line of code loads data into the 'my_datasets.DataTable' table. You can move, or remove it, as needed.
            this.dataTableTableAdapter.Fill(this.my_datasets.DataTable);
            this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            this.reportViewer1.ZoomMode = ZoomMode.Percent;
            this.reportViewer1.ZoomPercent = 100;
            this.reportViewer1.RefreshReport();
        }
    }
}
