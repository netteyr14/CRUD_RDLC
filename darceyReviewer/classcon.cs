using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//trio lagi to
using System.Data;
using System.Data.Odbc;
using System.Windows.Forms;
namespace darceyReviewer
{
    public class classcon //public class to lagi. Baka kasi internal class nakalagay pag create mo
    {
        OdbcConnection con;
        string conStr = "server=localhost;" +
            "uid=root;pwd=Ambin123456123456;" +
            "database=dbgrading;" +
            "Driver={MYSQL ODBC 3.51 Driver}";
        public classcon() { 
            con = new OdbcConnection(conStr);
        }
        //laging public void. wag public static void, kasi di mo access mga function don.
        public void connect() {
            if (con.State == ConnectionState.Closed) { 
                con.Open(); //if close daw, then i-open yung connection sa db
            }
        }

        public void loaddgv(DataGridView received_dgv, string received_sql) {
            //wag kalimutan i-call if mag-query ka sa db
            connect();

            //da is i-cocollect yung data na hiningi ng sql-query. con is the db connection
            OdbcDataAdapter da = new OdbcDataAdapter(received_sql, con);
            //dt is a table-source. nag create lang ng blank table-source
            DataTable dt = new DataTable();
            //da.fill(dt) = lagyan/i-fill ng data si dt gamit ang data ni da
            da.Fill(dt);
            //receive_dgv is yung actual table mo. receive_dgv.DataSource = dt; means that na gawing source daw ni receive_dgv si dt
            received_dgv.DataSource = dt;
            //clear yung blue-highlight selection sa receive_dgv. Visually lang to ah, di talaga naka diselect.
            received_dgv.ClearSelection();
            //da.Dispose(); means na burahin yung data sa da.
            da.Dispose();
            //close the db connection kasi tapos na.
            con.Close();
        }

        public void loadcbo(ComboBox received_cbo, string received_sql, string column_name, string primary_key_value) {
            connect();
            //The same on cbo getting the data from db
            OdbcDataAdapter da = new OdbcDataAdapter(received_sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            received_cbo.DataSource = dt;

            //DisplayMember is yung mga selection(drop down options)
            //ValueMember is yung integer value na katumbas ng bawat option. 
            received_cbo.DisplayMember = column_name;
            received_cbo.ValueMember = primary_key_value;

            da.Dispose();
            con.Close();
        }

        public void insert_or_update(student_info received_student_info, string received_sql, string where_clause="") {
            connect();
            OdbcCommand cmd = new OdbcCommand(received_sql, con);

            //if empty ang where clause that means we are using insert
            if (string.IsNullOrEmpty(where_clause))
            {
                //dapat kung ano pagkakasunod ng sql query mo ganon din dito sa mga cmd.Parameters.AddWithValue();
                cmd.Parameters.AddWithValue("?", received_student_info.stud_num);
                cmd.Parameters.AddWithValue("?", received_student_info.fname);
                cmd.Parameters.AddWithValue("?", received_student_info.lname);
                cmd.Parameters.AddWithValue("?", received_student_info.course_no);
                MessageBox.Show("Insert Successfully!");

            } else if(!string.IsNullOrEmpty(where_clause)) { //if not empty then we are using update which need a where clause
                
                cmd.Parameters.AddWithValue("?", received_student_info.stud_num);
                cmd.Parameters.AddWithValue("?", received_student_info.fname);
                cmd.Parameters.AddWithValue("?", received_student_info.lname);
                cmd.Parameters.AddWithValue("?", received_student_info.course_no);
                cmd.Parameters.AddWithValue("?", where_clause);
                MessageBox.Show("Update Successfully!");

            }
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void delete(string received_sql, string studnum) {
            connect();

            OdbcCommand cmd = new OdbcCommand(received_sql, con);
            cmd.Parameters.AddWithValue("?", studnum);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Delete Successfully!");
        }

        public bool checkfields(Control received_groupbox) {

            //sa kada item daw ng received_groupbox.Controls is yun yung bilang ng loop
            //if may 8 items ka (4 labels, 3 textboxes, and 1 combobox in this case) then 8 loops din.
            foreach (Control item in received_groupbox.Controls) {
                //per loop i-check daw if textbox ba si item this loop
                //if yes then true, if false then this particular loop will end. another loop will start again
                if (item is TextBox is_a_textbox) {
                    //now it checks if may laman ba yung textbox or wala. pag wala then next loop again
                    if (string.IsNullOrEmpty(is_a_textbox.Text)) {
                        //if walang laman return false. para to sa if block doon sa Add/Edit button mo
                        return false;
                    }
                }
            }
            //if all the item is may laman then it will return true. starting the insert or update.
            return true;
        }
    }
}
