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
using System.Data.OleDb;
using System.Configuration;

namespace Scorecard
{
    public partial class ParamtersAddedbyLMs : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();
        
        public ParamtersAddedbyLMs()
        {
            InitializeComponent();
        }

        private void ParamtersAddedbyLMs_Load(object sender, EventArgs e)
        {
            
            //associatename_list();
            reportingmanager_list();
            reset_overall();
        }

        public void reset_overall()
        {
            associatename.SelectedIndex = -1;
            date.CustomFormat = " ";
            overprocessedcases.Text = string.Empty;
            //openitems.Text = string.Empty;
            aomaccuracy.Text = string.Empty;
            ideasimplemented.Text = string.Empty;
            insert.Enabled = true;
            update.Enabled = false;
            requestid.Enabled = false;
            datagridview_display_overall();
            associatename.Enabled = false;
            reportingmanager.SelectedIndex = -1;
            cmf.SelectedIndex = -1;
            searchby_reportingmanager.SelectedIndex = -1;
            searchby_associatename.Enabled = false;
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void date_ValueChanged(object sender, EventArgs e)
        {
            date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                date.CustomFormat = " ";
            }
        }

        private void date_MouseHover(object sender, EventArgs e)
        {
            date.CustomFormat = "dd-MMMM-yyyy";
        }

        public void associatename_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                DataTable dtaa1 = new DataTable();

                obj_empdetails.empname_list_basedonreportingmanager_overall (dtaa,reportingmanager.Text);
                associatename.DataSource = dtaa;
                associatename.DisplayMember = "EmpName";

                obj_empdetails.empname_list_updatekpi_searchbasedonreportingmanager_overall (dtaa, searchby_reportingmanager.Text);
                searchby_associatename.DataSource = dtaa1;
                searchby_associatename.DisplayMember = "EmpName";


                conn.Close();
                associatename.SelectedIndex = -1;
                searchby_associatename.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void associatename_searchby_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
               
                obj_empdetails.empname_list_updatekpi_searchbasedonreportingmanager_overall(dtaa, searchby_reportingmanager.Text);
                searchby_associatename.DataSource = dtaa;
                searchby_associatename.DisplayMember = "EmpName";


                conn.Close();
                associatename.SelectedIndex = -1;
                searchby_associatename.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void reportingmanager_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                DataTable dtaa1 = new DataTable();

                obj_empdetails.reportingmanager_list_overall (dtaa);
                reportingmanager.DataSource = dtaa;
                reportingmanager.DisplayMember = "Reporting Manager";

                obj_empdetails.reportingmanager_updatekpi_search_list_overall(dtaa1);
                searchby_reportingmanager.DataSource = dtaa1;
                searchby_reportingmanager.DisplayMember = "Reporting Manager";

                conn.Close();
                
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void datagridview_display_overall()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();

                if (string.IsNullOrEmpty(searchby_associatename.Text) && string.IsNullOrEmpty(searchby_reportingmanager.Text) )
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,ReportingManager,AssociateName,EmpID,Date,OverProcessedCases,AOMAccuracy,IdeasImplemented,CMF,LastUpdatedBy from dbo.tbl_kpiscorecard_newparameters_dotnet with(nolock) where isdeleted = 0 order by RequestID";
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_kpiscorecard_newparameters_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchby_associatename.Text))
                    {
                        cmd.Parameters.AddWithValue("@EmpName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EmpName", searchby_associatename.Text);
                    }
                    if (string.IsNullOrEmpty(searchby_reportingmanager.Text))
                    {
                        cmd.Parameters.AddWithValue("@ReportingManagerName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ReportingManagerName", searchby_reportingmanager.Text);
                    }
                }
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void insert_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_kpiscorecard_newparameters_insert_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@ReportingManager",reportingmanager.Text);
                cmd.Parameters.AddWithValue("@AssociateName", associatename.Text);
                cmd.Parameters.AddWithValue("@Date",date.Value);
                if (string.IsNullOrEmpty(cmf.Text))
                {
                    cmd.Parameters.AddWithValue("@CMF", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CMF", cmf.Text);
                }
                if (string.IsNullOrEmpty(overprocessedcases.Text))
                {
                    cmd.Parameters.AddWithValue("@OverProcessedCases", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OverProcessedCases", overprocessedcases.Text);
                }
                //if (string.IsNullOrEmpty(openitems.Text))
                //{
                //    cmd.Parameters.AddWithValue("@OpenIteams", 0);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@OpenIteams", openitems.Text);
                //}
                if (string.IsNullOrEmpty(aomaccuracy.Text))
                {
                    cmd.Parameters.AddWithValue("@AOMAccuracy", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AOMAccuracy", aomaccuracy.Text);
                }
                if (string.IsNullOrEmpty(ideasimplemented.Text))
                {
                    cmd.Parameters.AddWithValue("@IdeasImplemented", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@IdeasImplemented", ideasimplemented.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedby",Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());


                //if conditions
                if (string.IsNullOrEmpty(associatename.Text))
                {
                    MessageBox.Show("Please update Associate Name");
                }
                else if (date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Date");
                }
                else if (string.IsNullOrEmpty(reportingmanager.Text))
                {
                    MessageBox.Show("Please update Reporting Manager");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }
            }

            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    associatename.Text = row.Cells["txtAssociateName"].Value.ToString();
                    reportingmanager.Text = row.Cells["txtReportingManager"].Value.ToString();
                    date.Text = row.Cells["txtDate"].Value.ToString();
                    date.CustomFormat = "dd-MMMM-yyyy";
                    overprocessedcases.Text = row.Cells["txtOverProcessedCases"].Value.ToString();
                    //openitems.Text = row.Cells["txtOpenItems"].Value.ToString();
                    aomaccuracy.Text = row.Cells["txtAOMAccuracy"].Value.ToString();
                    ideasimplemented.Text = row.Cells["txtIdeasImplemented"].Value.ToString();
                    cmf.Text = row.Cells["txtCMF"].Value.ToString();

                }
                update.Enabled = true;
                insert.Enabled = false;
            }
            
            else
            {
                requestid.Focus();
                update.Enabled = false;
                insert.Enabled = true;
            }
        }

        private void reportingmanager_SelectedIndexChanged(object sender, EventArgs e)
        {
            associatename.Enabled = true;
            associatename_list();
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_kpiscorecard_newparameters_update_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                cmd.Parameters.AddWithValue("@AssociateName", associatename.Text);
                cmd.Parameters.AddWithValue("@ReportingManager",reportingmanager.Text);
                cmd.Parameters.AddWithValue("@Date", date.Value);
                if (string.IsNullOrEmpty(cmf.Text))
                {
                    cmd.Parameters.AddWithValue("@CMF", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CMF", cmf.Text);
                }
                if (string.IsNullOrEmpty(overprocessedcases.Text))
                {
                    cmd.Parameters.AddWithValue("@OverProcessedCases", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OverProcessedCases", overprocessedcases.Text);
                }
                //if (string.IsNullOrEmpty(openitems.Text))
                //{
                //    cmd.Parameters.AddWithValue("@OpenIteams", 0);
                //}
                //else
                //{
                //    cmd.Parameters.AddWithValue("@OpenIteams", openitems.Text);
                //}
                if (string.IsNullOrEmpty(aomaccuracy.Text))
                {
                    cmd.Parameters.AddWithValue("@AOMAccuracy", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AOMAccuracy", aomaccuracy.Text);
                }
                if (string.IsNullOrEmpty(ideasimplemented.Text))
                {
                    cmd.Parameters.AddWithValue("@IdeasImplemented", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@IdeasImplemented", ideasimplemented.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedby", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                //if conditions
                if (string.IsNullOrEmpty(associatename.Text))
                {
                    MessageBox.Show("Please update Associate Name");
                }
                else if (date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Date");
                }
                else if (string.IsNullOrEmpty(reportingmanager.Text))
                {
                    MessageBox.Show("Please update Reporting Manager");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }
            }

            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
        }

        private void cmf_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                cmf.SelectedIndex = -1;
            }
        }

        private void searchby_reportingmanager_SelectedIndexChanged(object sender, EventArgs e)
        {
            searchby_associatename.Enabled = true;
            associatename_searchby_list();
            datagridview_display_overall();
        }

        private void searchby_associatename_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }
    }
}
