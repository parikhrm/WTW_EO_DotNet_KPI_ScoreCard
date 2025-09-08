using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Scorecard
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            reset_overall();
            EmpDetails obj_empdetails = new EmpDetails();
        }

        public void reset_overall()
        {
            //scorecard_data_associates();
            workflowandescalationerrors.Enabled = false;
            associate_list();
            reportingmanger_list();
            notmet.ReadOnly = true;
            partiallymet.ReadOnly = true;
            met.ReadOnly = true;
            exceeds.ReadOnly = true;
            farexceeds.ReadOnly = true;
            //year_list();
            //year.SelectedIndex = -1;
            year.CustomFormat = "yyyy";
            year.ShowUpDown = true;
            year.Value = DateTime.Now;
            accesslevel_list();
            
        }
 
        public void scorecard_data_associates()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandText = "exec dbo.usp_monthlyscorecard_dotnet_test @intidparam,@associatenameparam,@yearparam";
                cmd.Parameters.AddWithValue("@intidparam", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@associatenameparam", associatename.Text);
                if (year.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@yearparam", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@yearparam", year.Text);
                }
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error generated details :" + ab.ToString());
            }
        }

        public void associate_list()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandText = "exec dbo.usp_associatelist_monthlyscorecard_dotnet @intidparam, @reportingmanagerparam";
                cmd.Parameters.AddWithValue("@intidparam", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@reportingmanagerparam", reportingmanagername.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                associatename.DataSource = dt;
                associatename.DisplayMember = "EmpName";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void accesslevel_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                accesslevel.Visible = false;
                accesslevel_2.Visible = false;
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                string intid = Environment.UserName.ToString();
                obj_empdetails.accesslevel_list(dtaa,intid);
                accesslevel.DataSource = dtaa;
                accesslevel.DisplayMember = "AccessLevel";
                accesslevel_2.DataSource = dtaa;
                accesslevel_2.DisplayMember = "AuditTool_Access";
                conn.Close();
                //accesslevel.SelectedIndex = -1;
                if (accesslevel.Text == "Read")
                {
                    //workflowandescalationerrors.Enabled = false;
                    updatekpi.Enabled = false;
                    //audittool.Enabled = false;
                }
                else
                {
                    //workflowandescalationerrors.Enabled = true;
                    updatekpi.Enabled = true;
                    //audittool.Enabled = true;
                }

                if (accesslevel_2.Text == "Admin")
                {
                    audittool.Enabled = true;
                    finalratings.Enabled = true;
                    managerfeedback.Enabled = true;
                }
                else
                {
                    audittool.Enabled = false;
                    finalratings.Enabled = false;
                    managerfeedback.Enabled = false;
                }
                
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void reportingmanger_list()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandText = "exec dbo.usp_reportingmanagerlist_monthlyscorecard_dotnet @intidparam";
                cmd.Parameters.AddWithValue("@intidparam", Environment.UserName.ToString());
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                reportingmanagername.DataSource = dt;
                reportingmanagername.DisplayMember = "ReportingManager";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error generated details :" + ab.ToString());
            }

        }

        //public void year_list()
        //{
        //    try
        //    {
        //        if (conn.State == ConnectionState.Open)
        //        {
        //            conn.Close();
        //        }
        //        SqlDataAdapter sda = new SqlDataAdapter();
        //        DataTable dt = new DataTable();
        //        conn.ConnectionString = connectionstringtxt;
        //        cmd.Connection = conn;
        //        conn.Open();
        //        cmd.Parameters.Clear();
        //        cmd.CommandText = "select distinct year as Year from dates where 1=1 and Year >= (select distinct min(year(Month)) as Year from tbl_monthlykpiscorecard_dotnet) order by Year asc";
        //        sda.SelectCommand = cmd;
        //        sda.Fill(dt);
        //        year.DataSource = dt;
        //        year.DisplayMember = "Year";
        //        conn.Close();
        //    }
        //    catch (Exception ab)
        //    {
        //        MessageBox.Show("Error Generated Details :" + ab.ToString());
        //    }
        //}

        private void associatename_SelectedIndexChanged(object sender, EventArgs e)
        {
            scorecard_data_associates();
            //reportingmanger_list();
        }

        private void reportingmanagername_SelectedIndexChanged(object sender, EventArgs e)
        {
            //scorecard_data_associates();
            associate_list();
        }

     

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
              foreach (DataGridViewRow myrow in dataGridView1.Rows)
              {


                if ((myrow.Cells[3].Value is int) && ((int)myrow.Cells[3].Value > 89.99))
                {
                    myrow.Cells[3].Style.BackColor = Color.Green;
                }
               
                else if ((myrow.Cells[3].Value is int) && ((int)myrow.Cells[3].Value == 0))
                {
                    myrow.Cells[3].Style.BackColor = Color.Lavender;
                }
                else if (myrow.Cells[3].Value == null)
                {
                    myrow.Cells[3].Style.BackColor = Color.WhiteSmoke;
                }
                else
                {
                    myrow.Cells[3].Style.BackColor = Color.Orange;
                }

                if ((myrow.Cells[4].Value is int) && ((int)myrow.Cells[4].Value > 99.99))
                {
                    myrow.Cells[4].Style.BackColor = Color.Green;
                }
                else if ((myrow.Cells[4].Value is int) && ((int)myrow.Cells[4].Value == 0))
                {
                    myrow.Cells[4].Style.BackColor = Color.Lavender;
                }
                else if (myrow.Cells[4].Value == null)
                {
                    myrow.Cells[4].Style.BackColor = Color.WhiteSmoke;
                }
                else
                {
                    myrow.Cells[4].Style.BackColor = Color.Orange;
                }

                if ((myrow.Cells[5].Value is int) && ((int)myrow.Cells[5].Value > 84.99))
                {
                    myrow.Cells[5].Style.BackColor = Color.Green;
                }
                else if ((myrow.Cells[5].Value is int) && ((int)myrow.Cells[5].Value == 0))
                {
                    myrow.Cells[5].Style.BackColor = Color.Lavender;
                }
                else if (myrow.Cells[5].Value == null)
                {
                    myrow.Cells[5].Style.BackColor = Color.WhiteSmoke;
                }
                else
                {
                    myrow.Cells[5].Style.BackColor = Color.Orange;
                }

                if ((myrow.Cells[7].Value is int) && ((int)myrow.Cells[7].Value > 97.99))
                {
                    myrow.Cells[7].Style.BackColor = Color.Green;
                }
                else if ((myrow.Cells[7].Value is int) && ((int)myrow.Cells[7].Value == 0))
                {
                    myrow.Cells[7].Style.BackColor = Color.Lavender;
                }
                else if (myrow.Cells[7].Value == null)
                {
                    myrow.Cells[7].Style.BackColor = Color.WhiteSmoke;
                }
                else
                {
                    myrow.Cells[7].Style.BackColor = Color.Orange;
                }

                

                dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[7].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[8].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[9].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[10].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void year_ValueChanged(object sender, EventArgs e)
        {
            year.CustomFormat = "yyyy";
            scorecard_data_associates();
        }

        private void year_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                year.CustomFormat = " ";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 obj_form2 = new Form2();
            obj_form2.Show();
            this.Hide();
        }

        private void updatekpi_Click(object sender, EventArgs e)
        {
            this.Hide();
            ParamtersAddedbyLMs obj_parameters = new ParamtersAddedbyLMs();
            obj_parameters.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            AuditWorkflow obj_auditworkflow = new AuditWorkflow();
            obj_auditworkflow.Show();
        }

        private void managerfeedback_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerFeedBack_Form obj_form1 = new ManagerFeedBack_Form();
            obj_form1.Show();
        }

        private void finalratings_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_KPIScoreCard_FinalRating_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }    
    }
}
