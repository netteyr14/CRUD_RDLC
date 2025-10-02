using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace darceyReviewer
{
    public partial class frmShowGrades : Form
    {
        classcon cls = new classcon();
        //cls is the one inheriting the methods/functions na galing sa classcon.cs(blueprint ni cls).
        //Need mo lagi I declare to per frm for CRUD(Create/Insert, Read/Get_Data, Update, Delete).
        public frmShowGrades()
        {
            InitializeComponent();
        }

        private void frmShowGrades_Load(object sender, EventArgs e)
        {
            //loading data for dgv's
            string sql_dgv = "select stud_num, fname, lname, subj_code, subj_desc, course_code, course_desc, grading from vw_grading";
            cls.loaddgv(dgv_vw_grading, sql_dgv);
            //loading data fo cbo's
            string sql_filter_course = "select cid, course_code from tbl_course";
            string displaymem = "course_code";
            string valuemem = "cid";
            cls.loadcbo(cbo_print_filter, sql_filter_course, displaymem, valuemem);

            //This section is para ma-reset yung selection ng dgv's
            // means reseting yung mismong selection sa dgv
            dgv_vw_grading.BeginInvoke((Action) (() => dgv_vw_grading.FindForm().ActiveControl = null));



            cbo_print_type.Items.Add("Print Students");
            cbo_print_type.Items.Add("Print Courses");
            cbo_print_type.Items.Add("Print Grades");
            cbo_print_type.SelectedIndex = 0;
        }

        private void tsStudentForm_Click(object sender, EventArgs e)
        {
            //to open forms, first is create muna ng object named open_frmStudentForm.
            //In this case open_frmStudentForm will inherits frmStudentForm().
            //now open_frmStudentForm is an object na binase kay frmStudentForm.
            //object means it represent something. Animals, Person, or a windows form etc.
            frmStudentForm open_frmStudentForm = new frmStudentForm();

            //ShowDialog() will not allow you na mag interract on other forms behind it.
            //Show() will allow you to switch on previious/behind forms
            //Close() will close the window
            open_frmStudentForm.ShowDialog();
        }

        private void tsCourseForm_Click(object sender, EventArgs e)
        {
            //try mo nalang tuloy sa mga to for practice
        }

        private void tsSubjectForm_Click(object sender, EventArgs e)
        {
            //try mo nalang tuloy sa mga to for practice
        }

        private void tsGradeForm_Click(object sender, EventArgs e)
        {
            //try mo nalang tuloy sa mga to for practice
        }

        private void tsPrint_Click(object sender, EventArgs e)
        {
            //idk pano explanation nito so gawin ko nalang.
            //step 1: gawa ka dataset. sa solution explorer add ka lang. same lang kung paano mag add ng forms
            //step 2: connect mo yun sa server explorer. if wala ka makita nasa View(sa taas malapit sa icon ng VS)
            //step 3: expand mo yung connection then makikita mo mga views and tables doon. Drag mo lang yung gusto mong table na gamitin as datasets

            //step 1: gawa ka ng rdlc file. same sa kung paano ka gumagawa ng forms and datasets. sa sulution explorer
            //setp 2: sa left side hanapin mo yung toolbox. if wala punta ka sa views ulit click mo doon toolbox(dapat naka focus/opened/selected ka sa rdlc mo ah)
            //step 3: drag and drop mo yung table then add ka ng mga column doon based sa kung anong pinapa-print ni sir

            //step 1: last is gawa ka ng form named frm<named ng print mo>(related named para di nakakalito)
            //step 2: sa toolbox ulit(dapat itong frm yung focus/opened/selected ah) hanapin mo reporting then drag and drop mo.
            //step 3: dock mo as fill then sa taas piliin mo yung rdlc format na gusto mo lumabas doon. yung katulad na settings lang sa dgv's

            //yung mga codes copy mo nalang

            if (cbo_print_type.SelectedIndex == 0) {
                frmStudentList print_student_list = new frmStudentList(cbo_print_filter.Text);
                print_student_list.ShowDialog();
            } else if (cbo_print_type.SelectedIndex == 1) {
                frmStudentSubjects print_student_subjects = new frmStudentSubjects(cbo_print_filter.Text);
                print_student_subjects.ShowDialog();
            } else if (cbo_print_type.SelectedIndex == 2) {
                frmStudentGrades print_student_grades = new frmStudentGrades(cbo_print_filter.Text);
                print_student_grades.ShowDialog();
            }
        }

        private void tsRefresh_Click(object sender, EventArgs e)
        {
            string sql_dgv = "select stud_num, fname, lname, subj_code, subj_desc, course_code, course_desc, grading from vw_grading";
            cls.loaddgv(dgv_vw_grading, sql_dgv);

            string sql_filter_course = "select cid, course_code from tbl_course";
            string displaymem = "course_code";
            string valuemem = "cid";
            cls.loadcbo(cbo_print_filter, sql_filter_course, displaymem, valuemem);

            dgv_vw_grading.BeginInvoke((Action)(() => dgv_vw_grading.FindForm().ActiveControl = null));
        }
    }
}
