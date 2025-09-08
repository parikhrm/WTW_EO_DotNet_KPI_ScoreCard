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
    public partial class AuditWorkflow : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public AuditWorkflow()
        {
            InitializeComponent();
            accesscheck_list();
        }

        private void AuditWorkflow_Load(object sender, EventArgs e)
        {
            status_list();
            searchby_status_list();
            auditassignedto_list();
            reset_overall();
        }

        public void reset_overall()
        {
            datagridview_display_overall();
            label1.Visible = false;
            id.Visible = false;
            //requestid.Enabled = false;
            auditstatus.SelectedIndex = -1;
            //searchby_auditassignedto.SelectedIndex = -1;
            assignedto.SelectedIndex = -1;
            observation.Text = string.Empty;
            button1.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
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
                cmd.CommandText = "dbo.usp_kpiscorecard_audittool_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@UploadedBy",Environment.UserName.ToString());

                conn.Open();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                MessageBox.Show("" + uploadmessage.ToString());
                cmd.Parameters.Clear();
                reset_overall();
                conn.Close();
                auditassignedto_list();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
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

                 if (string.IsNullOrEmpty(searchby_auditassignedto.Text) && string.IsNullOrEmpty(searchby_requestid.Text) && string.IsNullOrEmpty(searchby_auditstatus.Text))
                 {
                     cmd.CommandType = CommandType.Text;
                     cmd.CommandText = "select ID,RequestID,PartyName,RequestDate,Pending_Ageing,AssignedTo,OutstandingStatus,RequestStatus,DataSource,b.EmpName as AuditAssignedTo,AuditStatus,Observation, case when AuditStatus is null then 'Pending' else AuditStatus end as AuditStatus_Final  from dbo.tbl_kpiscorecard_audit_tracker_dotnet a with(nolock) inner join dbo.tbl_emp_details b with(nolock) on a.AuditAssignedTo = b.[EmpID - New] where 1=1 and a.IsDeleted = 0 and a.UploadedBy = 'parikhrm' order by RequestDate desc";
                 }
                 else
                 {
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.CommandText = "dbo.usp_kpiscorecard_audit_tracker_datagridview_search_dotnet";
                     if (string.IsNullOrEmpty(searchby_auditassignedto.Text))
                     {
                         cmd.Parameters.AddWithValue("@AuditAssignedTo",DBNull.Value);
                     }
                     else
                     {
                         cmd.Parameters.AddWithValue("@AuditAssignedTo",searchby_auditassignedto.Text);
                     }
                     if (string.IsNullOrEmpty(searchby_requestid.Text))
                     {
                         cmd.Parameters.AddWithValue("@RequestID",DBNull.Value);
                     }
                     else
                     {
                         cmd.Parameters.AddWithValue("@RequestID",searchby_requestid.Text);
                     }
                     if (string.IsNullOrEmpty(searchby_auditstatus.Text))
                     {
                         cmd.Parameters.AddWithValue("@AuditStatus",DBNull.Value);
                     }
                     else
                     {
                         cmd.Parameters.AddWithValue("@AuditStatus",searchby_auditstatus.Text);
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

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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
                cmd.CommandText = "dbo.usp_kpiscorecard_audittool_update_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@LastUpdatedBy",Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@ID",id.Text);
                if (string.IsNullOrEmpty(auditstatus.Text))
                {
                    cmd.Parameters.AddWithValue("@AuditStatus", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AuditStatus", auditstatus.Text);
                }
                if (string.IsNullOrEmpty(observation.Text))
                {
                    cmd.Parameters.AddWithValue("@Observation", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Observation", observation.Text);
                }
                if (string.IsNullOrEmpty(assignedto.Text))
                {
                    cmd.Parameters.AddWithValue("@AssignedTo", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@AssignedTo", assignedto.Text);
                }

                conn.Open();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                MessageBox.Show("" + uploadmessage.ToString());
                cmd.Parameters.Clear();
                reset_overall();
                conn.Close();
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
                    id.Text = row.Cells["txtID"].Value.ToString();
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    auditstatus.Text = row.Cells["txtAuditStatus"].Value.ToString();
                    observation.Text = row.Cells["txtObservation"].Value.ToString();
                    assignedto.Text = row.Cells["txtAssignedTo"].Value.ToString();
                }
            }
            else
            {
                requestid.Focus();
            }
        }

        public void status_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                Status obj_status = new Status();
                DataTable dtaa = new DataTable();
                obj_status.status_list(dtaa);
                auditstatus.DataSource = dtaa;
                auditstatus.DisplayMember = "Status";
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void searchby_status_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                Status obj_status = new Status();
                DataTable dtaa = new DataTable();
                obj_status.audit_status_list (dtaa);
                searchby_auditstatus.DataSource = dtaa;
                searchby_auditstatus.DisplayMember = "Status";
                conn.Close();
                searchby_auditstatus.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void accesscheck_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                accesscheck.Visible = false;
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                obj_empdetails.accesslevel_list(dtaa,Environment.UserName.ToString());
                accesscheck.DataSource = dtaa;
                accesscheck.DisplayMember = "AuditTool_Randomizer_Access";
                conn.Close();
                if (accesscheck.Text == "Associate")
                {
                    //button1.Enabled = false;
                }
                else
                {
                    //button1.Enabled = true;
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void auditassignedto_list()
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
                obj_empdetails.auditassignedto_list(dtaa);
                obj_empdetails.empname_list_overall(dtaa1);

                searchby_auditassignedto.DataSource = dtaa;
                searchby_auditassignedto.DisplayMember = "EmpName";
                assignedto.DataSource = dtaa1;
                assignedto.DisplayMember = "EmpName";
                
                conn.Close();
                searchby_auditassignedto.SelectedIndex = -1;
                assignedto.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
        }

        private void searchby_auditassignedto_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchby_auditassignedto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                searchby_auditassignedto.SelectedIndex = -1;
            }
        }

        private void searchby_requestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_kpiscorecard_audit_tracker_audittrail_dotnet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void exporttoexcel_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_KPIScorecard_AuditTracker_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void searchby_auditstatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                searchby_auditstatus.SelectedIndex = -1;
            }
        }

        private void searchby_auditstatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }
    }
}
