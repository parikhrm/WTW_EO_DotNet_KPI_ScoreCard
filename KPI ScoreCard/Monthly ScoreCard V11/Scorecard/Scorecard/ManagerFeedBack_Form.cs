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
using System.Configuration;
using System.IO;

namespace Scorecard
{
    public partial class ManagerFeedBack_Form : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        public ManagerFeedBack_Form()
        {
            InitializeComponent();
        }

        private void ManagerFeedBack_Form_Load(object sender, EventArgs e)
        {
            reportingmanager_list();
            //empname_list();
            reset_overall();
            searchby_empname_list();
        }

        public void reset_overall()
        {
            month.CustomFormat = " ";
            reportingmanager.SelectedIndex = -1;
            empname.SelectedIndex = -1;
            comments.Text = string.Empty;
            requestid.Text = string.Empty;
            isnumeric_urgent_escalations.Visible = false;
            isnumeric_urgent_escalations.Value = 0;
            isnumeric_quality_errors.Visible = false;
            isnumeric_quality_errors.Value = 0;
            isnumeric_compliance_training.Visible = false;
            isnumeric_compliance_training.Value = 0;
            isnumeric_dataprivacy.Visible = false;
            isnumeric_dataprivacy.Value = 0;
            isnumeric_action_request.Visible = false;
            isnumeric_action_request.Value = 0;
            isnumeric_cpd.Visible = false;
            isnumeric_cpd.Value = 0;
            isnumeric_onetoone.Visible = false;
            isnumeric_onetoone.Value = 0;
            isnumeric_self_assessment.Visible = false;
            isnumeric_self_assessment.Value = 0;
            isnumeric_leaves_manegement.Visible = false;
            isnumeric_leaves_manegement.Value = 0;
            isnumeric_internal_process.Visible = false;
            isnumeric_internal_process.Value = 0;
            isnumeric_followups.Visible = false;
            isnumeric_followups.Value = 0;
            isnumeric_ind_events.Visible = false;
            isnumeric_ind_events.Value = 0;
            isnumeric_team_huddle.Visible = false;
            isnumeric_team_huddle.Value = 0;
            isnumeric_team_meetings.Visible = false;
            isnumeric_team_meetings.Value = 0;
            isnumeric_team_building.Visible = false;
            isnumeric_team_building.Value = 0;
            update.Enabled = false;
            insert.Enabled = true;
            requestid.Enabled = false;
            datagridview_display_overall();
            urgent_escalations1.Checked = false;
            urgent_escalations2.Checked = false;
            urgent_escalations3.Checked = false;
            urgent_escalations4.Checked = false;
            urgent_escalations5.Checked = false;
            quality_errors1.Checked = false;
            quality_errors2.Checked = false;
            quality_errors3.Checked = false;
            quality_errors4.Checked = false;
            quality_errors5.Checked = false;
            compliance_training1.Checked = false;
            compliance_training2.Checked = false;
            compliance_training3.Checked = false;
            compliance_training4.Checked = false;
            compliance_training5.Checked = false;
            dataprivacy_1.Checked = false;
            dataprivacy_2.Checked = false;
            dataprivacy_3.Checked = false;
            dataprivacy_4.Checked = false;
            dataprivacy_5.Checked = false;
            action_request1.Checked = false;
            action_request2.Checked = false;
            action_request3.Checked = false;
            action_request4.Checked = false;
            action_request5.Checked = false;
            cpd_trainings1.Checked = false;
            cpd_trainings2.Checked = false;
            cpd_trainings3.Checked = false;
            cpd_trainings4.Checked = false;
            cpd_trainings5.Checked = false;
            onetoone_1.Checked = false;
            onetoone_2.Checked = false;
            onetoone_3.Checked = false;
            onetoone_4.Checked = false;
            onetoone_5.Checked = false;
            self_assessment1.Checked = false;
            self_assessment2.Checked = false;
            self_assessment3.Checked = false;
            self_assessment4.Checked = false;
            self_assessment5.Checked = false;
            leaves_management1.Checked = false;
            leaves_management2.Checked = false;
            leaves_management3.Checked = false;
            leaves_management4.Checked = false;
            leaves_management5.Checked = false;
            internal_process_trainings1.Checked = false;
            internal_process_trainings2.Checked = false;
            internal_process_trainings3.Checked = false;
            internal_process_trainings4.Checked = false;
            internal_process_trainings5.Checked = false;
            followups_1.Checked = false;
            followups_2.Checked = false;
            followups_3.Checked = false;
            followups_4.Checked = false;
            followups_5.Checked = false;
            ind_events_trainings1.Checked = false;
            ind_events_trainings2.Checked = false;
            ind_events_trainings3.Checked = false;
            ind_events_trainings4.Checked = false;
            ind_events_trainings5.Checked = false;
            team_huddle1.Checked = false;
            team_huddle2.Checked = false;
            team_huddle3.Checked = false;
            team_huddle4.Checked = false;
            team_huddle5.Checked = false;
            team_meetings1.Checked = false;
            team_meetings2.Checked = false;
            team_meetings3.Checked = false;
            team_meetings4.Checked = false;
            team_meetings5.Checked = false;
            team_building1.Checked = false;
            team_building2.Checked = false;
            team_building3.Checked = false;
            team_building4.Checked = false;
            team_building5.Checked = false;
        }
        private void label1_MouseHover(object sender, EventArgs e)
        {
            //MessageBox.Show("Timely action of Urgent/escalation within the shift or give timely handover (within 24 hrs).");
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label1, "Timely action of Urgent/escalation within the shift or give timely handover (within 24 hrs)");
        }

        private void label2_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip2 = new System.Windows.Forms.ToolTip();
            ToolTip2.SetToolTip(label2, "All corrective action on Quality errors to be completed within 24 hrs of feedback provided");
        }

        private void label3_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label3, "Timely completion of all compliance trainings/modules (virtual/CBT's) as per the internal deadline");
        }

        private void label4_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label4, "Adhere to  the  WTW Data Privacy and Information Security policy");
        }

        private void label5_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label5, "Action request as per the assigned mailbox/SS requests in FIFO method as per allocation sheet, without chasers or reminders to ensure TAT Meet. Share status of allocation before shift end");
        }

        private void label6_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label6, "To ensure CPD hours are met (this can be done by upskilling oneself by nominating for courses in skill serve/Coursera/process trainings/percipio)(guidance-~4 hrs to be achieved quarterly)");
        }

        private void label7_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label7, "1-2-1 involvement: Actively participate in 1-2-1s and provide and receive feedback for/from LM's");
        }

        private void label8_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label8, "To share your self assessment on a half yearly and annually basis with your Line Manager");
        }

        private void label9_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label9, "All leaves (planned & unplanned) to be updated on Absence Management within 2 working days of return from leave");
        }

        private void label10_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label10, "Participate/nominate in internal process trainings & refreshers arranged by Quality Team");
        }

        private void label11_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label11, "Proactively pick follow-ups of team mates for colleagues on leave/attrited");
        }

        private void label12_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label12, "Participate in at least one I&D event and one I&D trainings/workshops)");
        }

        private void label13_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label13, "To lead the team huddles at least once a  month");
        }

        private void label14_MouseHover(object sender, EventArgs e)
        {
            System.Windows.Forms.ToolTip ToolTip1 = new System.Windows.Forms.ToolTip();
            ToolTip1.SetToolTip(label14, "Actively participate in team meetings or calls scheduled with stakeholders wherever applicable");
        }

        private void month_ValueChanged(object sender, EventArgs e)
        {
            month.CustomFormat = "MMM-yyyy";
        }

        private void month_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                month.CustomFormat = " ";
            }
        }

        public void reportingmanager_list()
        {
            EmpDetails obj_empdetails = new EmpDetails();
            DataTable dtaa = new DataTable();
            obj_empdetails.reportingmanager_list_overall(dtaa);
            reportingmanager.DataSource = dtaa;
            reportingmanager.DisplayMember = "Reporting Manager";
            conn.Close();
        }

        public void empname_list()
        {
            EmpDetails obj_empdetails = new EmpDetails();

            DataTable dtaa = new DataTable();
 
            string reportingmgr = reportingmanager.Text;

            obj_empdetails.empname_list_basedonreportingmanager_overall(dtaa, reportingmgr);


            empname.DataSource = dtaa;
            empname.DisplayMember = "EmpName";

            conn.Close();
            empname.SelectedIndex = -1;
        }

        public void searchby_empname_list()
        {
            EmpDetails obj_empdetails = new EmpDetails();

            
            DataTable dtaa1 = new DataTable();

            
            obj_empdetails.empname_list_overall(dtaa1);

            
            searchby_empname.DataSource = dtaa1;
            searchby_empname.DisplayMember = "EmpName";

            conn.Close();
            searchby_empname.SelectedIndex = -1;
        }

        private void urgent_escalations1_CheckedChanged(object sender, EventArgs e)
        {
            if (urgent_escalations1.Checked)
            {
                isnumeric_urgent_escalations.Value = 1;
                urgent_escalations2.Checked = false;
                urgent_escalations3.Checked = false;
                urgent_escalations4.Checked = false;
                urgent_escalations5.Checked = false;
            }
        }

        private void urgent_escalations2_CheckedChanged(object sender, EventArgs e)
        {
            if (urgent_escalations2.Checked)
            {
                isnumeric_urgent_escalations.Value = 2;
                urgent_escalations1.Checked = false;
                urgent_escalations3.Checked = false;
                urgent_escalations4.Checked = false;
                urgent_escalations5.Checked = false;
            }
        }

        private void urgent_escalations3_CheckedChanged(object sender, EventArgs e)
        {
            if (urgent_escalations3.Checked)
            {
                isnumeric_urgent_escalations.Value = 3;
                urgent_escalations1.Checked = false;
                urgent_escalations2.Checked = false;
                urgent_escalations4.Checked = false;
                urgent_escalations5.Checked = false;
            }
        }

        private void urgent_escalations4_CheckedChanged(object sender, EventArgs e)
        {
            if (urgent_escalations4.Checked)
            {
                isnumeric_urgent_escalations.Value = 4;
                urgent_escalations1.Checked = false;
                urgent_escalations2.Checked = false;
                urgent_escalations3.Checked = false;
                urgent_escalations5.Checked = false;
            }
        }

        private void urgent_escalations5_CheckedChanged(object sender, EventArgs e)
        {
            if (urgent_escalations5.Checked)
            {
                isnumeric_urgent_escalations.Value = 5;
                urgent_escalations1.Checked = false;
                urgent_escalations2.Checked = false;
                urgent_escalations3.Checked = false;
                urgent_escalations4.Checked = false;
            }
        }

        private void quality_errors1_CheckedChanged(object sender, EventArgs e)
        {
            if (quality_errors1.Checked)
            {
                isnumeric_quality_errors.Value = 1;
                quality_errors2.Checked = false;
                quality_errors3.Checked = false;
                quality_errors4.Checked = false;
                quality_errors5.Checked = false;
            }
        }

        private void quality_errors2_CheckedChanged(object sender, EventArgs e)
        {
            if (quality_errors2.Checked)
            {
                isnumeric_quality_errors.Value = 2;
                quality_errors1.Checked = false;
                quality_errors3.Checked = false;
                quality_errors4.Checked = false;
                quality_errors5.Checked = false;
            }
        }

        private void quality_errors3_CheckedChanged(object sender, EventArgs e)
        {
            if (quality_errors3.Checked)
            {
                isnumeric_quality_errors.Value = 3;
                quality_errors1.Checked = false;
                quality_errors2.Checked = false;
                quality_errors4.Checked = false;
                quality_errors5.Checked = false;
            }
        }

        private void quality_errors4_CheckedChanged(object sender, EventArgs e)
        {
            if (quality_errors4.Checked)
            {
                isnumeric_quality_errors.Value = 4;
                quality_errors1.Checked = false;
                quality_errors2.Checked = false;
                quality_errors3.Checked = false;
                quality_errors5.Checked = false;
            }
        }

        private void quality_errors5_CheckedChanged(object sender, EventArgs e)
        {
            if (quality_errors5.Checked)
            {
                isnumeric_quality_errors.Value = 5;
                quality_errors1.Checked = false;
                quality_errors2.Checked = false;
                quality_errors4.Checked = false;
                quality_errors5.Checked = false;
            }
        }

        private void compliance_training1_CheckedChanged(object sender, EventArgs e)
        {
            if (compliance_training1.Checked)
            {
                isnumeric_compliance_training.Value = 1;
                compliance_training2.Checked = false;
                compliance_training3.Checked = false;
                compliance_training4.Checked = false;
                compliance_training5.Checked = false;
            }
        }

        private void compliance_training2_CheckedChanged(object sender, EventArgs e)
        {
            if (compliance_training2.Checked)
            {
                isnumeric_compliance_training.Value = 2;
                compliance_training1.Checked = false;
                compliance_training3.Checked = false;
                compliance_training4.Checked = false;
                compliance_training5.Checked = false;
            }
        }

        private void compliance_training3_CheckedChanged(object sender, EventArgs e)
        {
            if (compliance_training3.Checked)
            {
                isnumeric_compliance_training.Value = 3;
                compliance_training1.Checked = false;
                compliance_training2.Checked = false;
                compliance_training4.Checked = false;
                compliance_training5.Checked = false;
            }
        }

        private void compliance_training4_CheckedChanged(object sender, EventArgs e)
        {
            if (compliance_training4.Checked)
            {
                isnumeric_compliance_training.Value = 4;
                compliance_training1.Checked = false;
                compliance_training2.Checked = false;
                compliance_training3.Checked = false;
                compliance_training5.Checked = false;
            }
        }

        private void compliance_training5_CheckedChanged(object sender, EventArgs e)
        {
            if (compliance_training5.Checked)
            {
                isnumeric_compliance_training.Value = 5;
                compliance_training1.Checked = false;
                compliance_training2.Checked = false;
                compliance_training3.Checked = false;
                compliance_training4.Checked = false;
            }
        }

        private void dataprivacy_1_CheckedChanged(object sender, EventArgs e)
        {
            if (dataprivacy_1.Checked)
            {
                isnumeric_dataprivacy.Value = 1;
                dataprivacy_2.Checked = false;
                dataprivacy_3.Checked = false;
                dataprivacy_4.Checked = false;
                dataprivacy_5.Checked = false;
            }
        }

        private void dataprivacy_2_CheckedChanged(object sender, EventArgs e)
        {
            if (dataprivacy_2.Checked)
            {
                isnumeric_dataprivacy.Value = 2;
                dataprivacy_1.Checked = false;
                dataprivacy_3.Checked = false;
                dataprivacy_4.Checked = false;
                dataprivacy_5.Checked = false;
            }
        }

        private void dataprivacy_3_CheckedChanged(object sender, EventArgs e)
        {
            if (dataprivacy_3.Checked)
            {
                isnumeric_dataprivacy.Value = 3;
                dataprivacy_1.Checked = false;
                dataprivacy_2.Checked = false;
                dataprivacy_4.Checked = false;
                dataprivacy_5.Checked = false;
            }
        }

        private void dataprivacy_4_CheckedChanged(object sender, EventArgs e)
        {
            if (dataprivacy_4.Checked)
            {
                isnumeric_dataprivacy.Value = 4;
                dataprivacy_1.Checked = false;
                dataprivacy_2.Checked = false;
                dataprivacy_3.Checked = false;
                dataprivacy_5.Checked = false;
            }
        }

        private void dataprivacy_5_CheckedChanged(object sender, EventArgs e)
        {
            if (dataprivacy_5.Checked)
            {
                isnumeric_dataprivacy.Value = 5;
                dataprivacy_1.Checked = false;
                dataprivacy_2.Checked = false;
                dataprivacy_3.Checked = false;
                dataprivacy_4.Checked = false;
            }
        }

        private void action_request1_CheckedChanged(object sender, EventArgs e)
        {
            if (action_request1.Checked)
            {
                isnumeric_action_request.Value = 1;
                action_request2.Checked = false;
                action_request3.Checked = false;
                action_request4.Checked = false;
                action_request5.Checked = false;
            }
        }

        private void action_request2_CheckedChanged(object sender, EventArgs e)
        {
            if (action_request2.Checked)
            {
                isnumeric_action_request.Value = 2;
                action_request1.Checked = false;
                action_request3.Checked = false;
                action_request4.Checked = false;
                action_request5.Checked = false;
            }
        }

        private void action_request3_CheckedChanged(object sender, EventArgs e)
        {
            if (action_request3.Checked)
            {
                isnumeric_action_request.Value = 3;
                action_request1.Checked = false;
                action_request2.Checked = false;
                action_request4.Checked = false;
                action_request5.Checked = false;
            }
        }

        private void action_request4_CheckedChanged(object sender, EventArgs e)
        {
            if (action_request4.Checked)
            {
                isnumeric_action_request.Value = 4;
                action_request1.Checked = false;
                action_request2.Checked = false;
                action_request3.Checked = false;
                action_request5.Checked = false;
            }
        }

        private void action_request5_CheckedChanged(object sender, EventArgs e)
        {
            if (action_request5.Checked)
            {
                isnumeric_action_request.Value = 5;
                action_request1.Checked = false;
                action_request2.Checked = false;
                action_request3.Checked = false;
                action_request4.Checked = false;
            }
        }

        private void cpd_trainings1_CheckedChanged(object sender, EventArgs e)
        {
            if (cpd_trainings1.Checked)
            {
                isnumeric_cpd.Value = 1;
                cpd_trainings2.Checked = false;
                cpd_trainings3.Checked = false;
                cpd_trainings4.Checked = false;
                cpd_trainings5.Checked = false;
            }
        }

        private void cpd_trainings2_CheckedChanged(object sender, EventArgs e)
        {
            if (cpd_trainings2.Checked)
            {
                isnumeric_cpd.Value = 2;
                cpd_trainings1.Checked = false;
                cpd_trainings3.Checked = false;
                cpd_trainings4.Checked = false;
                cpd_trainings5.Checked = false;
            }
        }

        private void cpd_trainings3_CheckedChanged(object sender, EventArgs e)
        {
            if (cpd_trainings3.Checked)
            {
                isnumeric_cpd.Value = 3;
                cpd_trainings1.Checked = false;
                cpd_trainings2.Checked = false;
                cpd_trainings4.Checked = false;
                cpd_trainings5.Checked = false;
            }
        }

        private void cpd_trainings4_CheckedChanged(object sender, EventArgs e)
        {
            if (cpd_trainings4.Checked)
            {
                isnumeric_cpd.Value = 4;
                cpd_trainings1.Checked = false;
                cpd_trainings2.Checked = false;
                cpd_trainings3.Checked = false;
                cpd_trainings5.Checked = false;
            }
        }

        private void cpd_trainings5_CheckedChanged(object sender, EventArgs e)
        {
            if (cpd_trainings5.Checked)
            {
                isnumeric_cpd.Value = 5;
                cpd_trainings1.Checked = false;
                cpd_trainings2.Checked = false;
                cpd_trainings3.Checked = false;
                cpd_trainings4.Checked = false;
            }
        }

        private void onetoone_1_CheckedChanged(object sender, EventArgs e)
        {
            if (onetoone_1.Checked)
            {
                isnumeric_onetoone.Value = 1;
                onetoone_2.Checked = false;
                onetoone_3.Checked = false;
                onetoone_4.Checked = false;
                onetoone_5.Checked = false;
            }
        }

        private void onetoone_2_CheckedChanged(object sender, EventArgs e)
        {
            if (onetoone_2.Checked)
            {
                isnumeric_onetoone.Value = 2;
                onetoone_1.Checked = false;
                onetoone_3.Checked = false;
                onetoone_4.Checked = false;
                onetoone_5.Checked = false;
            }
        }

        private void onetoone_3_CheckedChanged(object sender, EventArgs e)
        {
            if (onetoone_3.Checked)
            {
                isnumeric_onetoone.Value = 3;
                onetoone_1.Checked = false;
                onetoone_2.Checked = false;
                onetoone_4.Checked = false;
                onetoone_5.Checked = false;
            }
        }

        private void onetoone_4_CheckedChanged(object sender, EventArgs e)
        {
            if (onetoone_4.Checked)
            {
                isnumeric_onetoone.Value = 4;
                onetoone_1.Checked = false;
                onetoone_2.Checked = false;
                onetoone_3.Checked = false;
                onetoone_5.Checked = false;
            }
        }

        private void onetoone_5_CheckedChanged(object sender, EventArgs e)
        {
            if (onetoone_5.Checked)
            {
                isnumeric_onetoone.Value = 5;
                onetoone_1.Checked = false;
                onetoone_2.Checked = false;
                onetoone_3.Checked = false;
                onetoone_4.Checked = false;
            }
        }

        private void self_assessment1_CheckedChanged(object sender, EventArgs e)
        {
            if (self_assessment1.Checked)
            {
                isnumeric_self_assessment.Value = 1;
                self_assessment2.Checked = false;
                self_assessment3.Checked = false;
                self_assessment4.Checked = false;
                self_assessment5.Checked = false;
            }
        }

        private void self_assessment2_CheckedChanged(object sender, EventArgs e)
        {
            if (self_assessment2.Checked)
            {
                isnumeric_self_assessment.Value = 2;
                self_assessment1.Checked = false;
                self_assessment3.Checked = false;
                self_assessment4.Checked = false;
                self_assessment5.Checked = false;
            }
        }

        private void self_assessment3_CheckedChanged(object sender, EventArgs e)
        {
            if (self_assessment3.Checked)
            {
                isnumeric_self_assessment.Value = 3;
                self_assessment1.Checked = false;
                self_assessment2.Checked = false;
                self_assessment4.Checked = false;
                self_assessment5.Checked = false;
            }
        }

        private void self_assessment4_CheckedChanged(object sender, EventArgs e)
        {
            if (self_assessment4.Checked)
            {
                isnumeric_self_assessment.Value = 4;
                self_assessment1.Checked = false;
                self_assessment2.Checked = false;
                self_assessment3.Checked = false;
                self_assessment5.Checked = false;
            }
        }

        private void self_assessment5_CheckedChanged(object sender, EventArgs e)
        {
            if (self_assessment5.Checked)
            {
                isnumeric_self_assessment.Value = 5;
                self_assessment1.Checked = false;
                self_assessment2.Checked = false;
                self_assessment3.Checked = false;
                self_assessment4.Checked = false;
            }
        }

        private void leaves_management1_CheckedChanged(object sender, EventArgs e)
        {
            if (leaves_management1.Checked)
            {
                isnumeric_leaves_manegement.Value = 1;
                leaves_management2.Checked = false;
                leaves_management3.Checked = false;
                leaves_management4.Checked = false;
                leaves_management5.Checked = false;
            }
        }

        private void reportingmanager_SelectedIndexChanged(object sender, EventArgs e)
        {
            empname_list();
        }

        private void internal_process_trainings1_CheckedChanged(object sender, EventArgs e)
        {
            if (internal_process_trainings1.Checked)
            {
                isnumeric_internal_process.Value = 1;
                internal_process_trainings2.Checked = false;
                internal_process_trainings3.Checked = false;
                internal_process_trainings4.Checked = false;
                internal_process_trainings5.Checked = false;
            }
        }

        private void leaves_management5_CheckedChanged(object sender, EventArgs e)
        {
            if (leaves_management5.Checked)
            {
                isnumeric_leaves_manegement.Value = 5;
                leaves_management1.Checked = false;
                leaves_management2.Checked = false;
                leaves_management3.Checked = false;
                leaves_management4.Checked = false;
            }
        }

        private void leaves_management2_CheckedChanged(object sender, EventArgs e)
        {
            if (leaves_management2.Checked)
            {
                isnumeric_leaves_manegement.Value = 2;
                leaves_management1.Checked = false;
                leaves_management3.Checked = false;
                leaves_management4.Checked = false;
                leaves_management5.Checked = false;
            }
        }

        private void leaves_management3_CheckedChanged(object sender, EventArgs e)
        {
            if (leaves_management3.Checked)
            {
                isnumeric_leaves_manegement.Value = 3;
                leaves_management1.Checked = false;
                leaves_management2.Checked = false;
                leaves_management4.Checked = false;
                leaves_management5.Checked = false;
            }
        }

        private void leaves_management4_CheckedChanged(object sender, EventArgs e)
        {
            if (leaves_management4.Checked)
            {
                isnumeric_leaves_manegement.Value = 4;
                leaves_management1.Checked = false;
                leaves_management2.Checked = false;
                leaves_management3.Checked = false;
                leaves_management5.Checked = false;
            }
        }

        private void internal_process_trainings2_CheckedChanged(object sender, EventArgs e)
        {
            if (internal_process_trainings2.Checked)
            {
                isnumeric_internal_process.Value = 2;
                internal_process_trainings1.Checked = false;
                internal_process_trainings3.Checked = false;
                internal_process_trainings4.Checked = false;
                internal_process_trainings5.Checked = false;
            }
        }

        private void internal_process_trainings3_CheckedChanged(object sender, EventArgs e)
        {
            if (internal_process_trainings3.Checked)
            {
                isnumeric_internal_process.Value = 3;
                internal_process_trainings1.Checked = false;
                internal_process_trainings2.Checked = false;
                internal_process_trainings4.Checked = false;
                internal_process_trainings5.Checked = false;
            }
        }

        private void internal_process_trainings4_CheckedChanged(object sender, EventArgs e)
        {
            if (internal_process_trainings4.Checked)
            {
                isnumeric_internal_process.Value = 4;
                internal_process_trainings1.Checked = false;
                internal_process_trainings2.Checked = false;
                internal_process_trainings3.Checked = false;
                internal_process_trainings5.Checked = false;
            }
        }

        private void internal_process_trainings5_CheckedChanged(object sender, EventArgs e)
        {
            if (internal_process_trainings5.Checked)
            {
                isnumeric_internal_process.Value = 5;
                internal_process_trainings1.Checked = false;
                internal_process_trainings2.Checked = false;
                internal_process_trainings3.Checked = false;
                internal_process_trainings4.Checked = false;
            }
        }

        private void followups_1_CheckedChanged(object sender, EventArgs e)
        {
            if (followups_1.Checked)
            {
                isnumeric_followups.Value = 1;
                followups_2.Checked = false;
                followups_3.Checked = false;
                followups_4.Checked = false;
                followups_5.Checked = false;
            }
        }

        private void followups_2_CheckedChanged(object sender, EventArgs e)
        {
            if (followups_2.Checked)
            {
                isnumeric_followups.Value = 2;
                followups_1.Checked = false;
                followups_3.Checked = false;
                followups_4.Checked = false;
                followups_5.Checked = false;
            }
        }

        private void followups_3_CheckedChanged(object sender, EventArgs e)
        {
            if (followups_3.Checked)
            {
                isnumeric_followups.Value = 3;
                followups_1.Checked = false;
                followups_2.Checked = false;
                followups_4.Checked = false;
                followups_5.Checked = false;
            }
        }

        private void followups_4_CheckedChanged(object sender, EventArgs e)
        {
            if (followups_4.Checked)
            {
                isnumeric_followups.Value = 4;
                followups_1.Checked = false;
                followups_2.Checked = false;
                followups_3.Checked = false;
                followups_5.Checked = false;
            }
        }

        private void followups_5_CheckedChanged(object sender, EventArgs e)
        {
            if (followups_5.Checked)
            {
                isnumeric_followups.Value = 5;
                followups_1.Checked = false;
                followups_2.Checked = false;
                followups_3.Checked = false;
                followups_4.Checked = false;
            }
        }

        private void ind_events_trainings1_CheckedChanged(object sender, EventArgs e)
        {
            if (ind_events_trainings1.Checked)
            {
                isnumeric_ind_events.Value = 1;
                ind_events_trainings2.Checked = false;
                ind_events_trainings3.Checked = false;
                ind_events_trainings4.Checked = false;
                ind_events_trainings5.Checked = false;
            }
        }

        private void ind_events_trainings2_CheckedChanged(object sender, EventArgs e)
        {
            if (ind_events_trainings2.Checked)
            {
                isnumeric_ind_events.Value = 2;
                ind_events_trainings1.Checked = false;
                ind_events_trainings3.Checked = false;
                ind_events_trainings4.Checked = false;
                ind_events_trainings5.Checked = false;
            }
        }

        private void ind_events_trainings3_CheckedChanged(object sender, EventArgs e)
        {
            if (ind_events_trainings3.Checked)
            {
                isnumeric_ind_events.Value = 3;
                ind_events_trainings1.Checked = false;
                ind_events_trainings2.Checked = false;
                ind_events_trainings4.Checked = false;
                ind_events_trainings5.Checked = false;
            }
        }

        private void ind_events_trainings4_CheckedChanged(object sender, EventArgs e)
        {
            if (ind_events_trainings4.Checked)
            {
                isnumeric_ind_events.Value = 4;
                ind_events_trainings1.Checked = false;
                ind_events_trainings2.Checked = false;
                ind_events_trainings3.Checked = false;
                ind_events_trainings5.Checked = false;
            }
        }

        private void ind_events_trainings5_CheckedChanged(object sender, EventArgs e)
        {
            if (ind_events_trainings5.Checked)
            {
                isnumeric_ind_events.Value = 5;
                ind_events_trainings1.Checked = false;
                ind_events_trainings2.Checked = false;
                ind_events_trainings3.Checked = false;
                ind_events_trainings4.Checked = false;
            }
        }

        private void team_huddle1_CheckedChanged(object sender, EventArgs e)
        {
            if (team_huddle1.Checked)
            {
                isnumeric_team_huddle.Value = 1;
                team_huddle2.Checked = false;
                team_huddle3.Checked = false;
                team_huddle4.Checked = false;
                team_huddle5.Checked = false;
            }
        }

        private void team_huddle2_CheckedChanged(object sender, EventArgs e)
        {
            if (team_huddle2.Checked)
            {
                isnumeric_team_huddle.Value = 2;
                team_huddle1.Checked = false;
                team_huddle3.Checked = false;
                team_huddle4.Checked = false;
                team_huddle5.Checked = false;
            }
        }

        private void team_huddle3_CheckedChanged(object sender, EventArgs e)
        {
            if (team_huddle3.Checked)
            {
                isnumeric_team_huddle.Value = 3;
                team_huddle1.Checked = false;
                team_huddle2.Checked = false;
                team_huddle4.Checked = false;
                team_huddle5.Checked = false;
            }
        }

        private void team_huddle4_CheckedChanged(object sender, EventArgs e)
        {
            if (team_huddle4.Checked)
            {
                isnumeric_team_huddle.Value = 4;
                team_huddle1.Checked = false;
                team_huddle2.Checked = false;
                team_huddle3.Checked = false;
                team_huddle5.Checked = false;
            }
        }

        private void team_huddle5_CheckedChanged(object sender, EventArgs e)
        {
            if (team_huddle5.Checked)
            {
                isnumeric_team_huddle.Value = 5;
                team_huddle1.Checked = false;
                team_huddle2.Checked = false;
                team_huddle3.Checked = false;
                team_huddle4.Checked = false;
            }
        }

        private void team_meetings1_CheckedChanged(object sender, EventArgs e)
        {
            if (team_meetings1.Checked)
            {
                isnumeric_team_meetings.Value = 1;
                team_meetings2.Checked = false;
                team_meetings3.Checked = false;
                team_meetings4.Checked = false;
                team_meetings5.Checked = false;
            }
        }

        private void team_meetings2_CheckedChanged(object sender, EventArgs e)
        {
            if (team_meetings2.Checked)
            {
                isnumeric_team_meetings.Value = 2;
                team_meetings1.Checked = false;
                team_meetings3.Checked = false;
                team_meetings4.Checked = false;
                team_meetings5.Checked = false;
            }
        }

        private void team_meetings3_CheckedChanged(object sender, EventArgs e)
        {
            if (team_meetings3.Checked)
            {
                isnumeric_team_meetings.Value = 3;
                team_meetings1.Checked = false;
                team_meetings2.Checked = false;
                team_meetings4.Checked = false;
                team_meetings5.Checked = false;
            }
        }

        private void team_meetings4_CheckedChanged(object sender, EventArgs e)
        {
            if (team_meetings4.Checked)
            {
                isnumeric_team_meetings.Value = 4;
                team_meetings1.Checked = false;
                team_meetings2.Checked = false;
                team_meetings3.Checked = false;
                team_meetings5.Checked = false;
            }
        }

        private void team_meetings5_CheckedChanged(object sender, EventArgs e)
        {
            if (team_meetings5.Checked)
            {
                isnumeric_team_meetings.Value = 5;
                team_meetings1.Checked = false;
                team_meetings2.Checked = false;
                team_meetings3.Checked = false;
                team_meetings4.Checked = false;
            }
        }

        private void team_building1_CheckedChanged(object sender, EventArgs e)
        {
            if (team_building1.Checked)
            {
                isnumeric_team_building.Value = 1;
                team_building2.Checked = false;
                team_building3.Checked = false;
                team_building4.Checked = false;
                team_building5.Checked = false;
            }
        }

        private void team_building2_CheckedChanged(object sender, EventArgs e)
        {
            if (team_building2.Checked)
            {
                isnumeric_team_building.Value = 2;
                team_building1.Checked = false;
                team_building3.Checked = false;
                team_building4.Checked = false;
                team_building5.Checked = false;
            }
        }

        private void team_building3_CheckedChanged(object sender, EventArgs e)
        {
            if (team_building3.Checked)
            {
                isnumeric_team_building.Value = 3;
                team_building1.Checked = false;
                team_building2.Checked = false;
                team_building4.Checked = false;
                team_building5.Checked = false;
            }
        }

        private void team_building4_CheckedChanged(object sender, EventArgs e)
        {
            if (team_building4.Checked)
            {
                isnumeric_team_building.Value = 4;
                team_building1.Checked = false;
                team_building2.Checked = false;
                team_building3.Checked = false;
                team_building5.Checked = false;
            }
        }

        private void team_building5_CheckedChanged(object sender, EventArgs e)
        {
            if (team_building5.Checked)
            {
                isnumeric_team_building.Value = 5;
                team_building1.Checked = false;
                team_building2.Checked = false;
                team_building3.Checked = false;
                team_building4.Checked = false;
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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
                cmd.CommandText = "dbo.usp_kpiscorecard_managerfeedback_insert_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@Month",month.Value.Date);
                cmd.Parameters.AddWithValue("@ReportingManager", reportingmanager.Text);
                cmd.Parameters.AddWithValue("@EmpName",empname.Text);
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@Urgent_Escalations", isnumeric_urgent_escalations.Value);
                cmd.Parameters.AddWithValue("@Quality_Errors",isnumeric_quality_errors.Value);
                cmd.Parameters.AddWithValue("@Compliance_Trainings",isnumeric_compliance_training.Value);
                cmd.Parameters.AddWithValue("@DataPrivacy", isnumeric_dataprivacy.Value);
                cmd.Parameters.AddWithValue("@AcionRequest",isnumeric_action_request.Value);
                cmd.Parameters.AddWithValue("@CPD_Trainings",isnumeric_cpd.Value);
                cmd.Parameters.AddWithValue("@OneToOne",isnumeric_onetoone.Value);
                cmd.Parameters.AddWithValue("@Self_Assessment",isnumeric_self_assessment.Value);
                cmd.Parameters.AddWithValue("@Leaves_Management",isnumeric_leaves_manegement.Value);
                cmd.Parameters.AddWithValue("@Internal_Process",isnumeric_internal_process.Value);
                cmd.Parameters.AddWithValue("@Followups",isnumeric_followups.Value);
                cmd.Parameters.AddWithValue("@IND_Event",isnumeric_ind_events.Value);
                cmd.Parameters.AddWithValue("@Team_Huddle",isnumeric_team_huddle.Value);
                cmd.Parameters.AddWithValue("@Team_Meetings",isnumeric_team_meetings.Value);
                cmd.Parameters.AddWithValue("@Team_Building", isnumeric_team_building.Value);

                ///if conditions
                if (month.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Month");
                }
                else if (string.IsNullOrEmpty(reportingmanager.Text))
                {
                    MessageBox.Show("Please update Reporting Manager");
                }
                else if (string.IsNullOrEmpty(empname.Text))
                {
                    MessageBox.Show("Please update EmpName");
                }
                else if (isnumeric_urgent_escalations.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Urgent Escalations");
                }
                else if (isnumeric_quality_errors.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Quality Error");
                }
                else if (isnumeric_compliance_training.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Compliance Training");
                }
                else if (isnumeric_dataprivacy.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Data Privacy");
                }
                else if (isnumeric_action_request.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Action Request");
                }
                else if (isnumeric_cpd.Value == 0)
                {
                    MessageBox.Show("Please select a rating for CPD Training");
                }
                else if (isnumeric_onetoone.Value == 0)
                {
                    MessageBox.Show("Please select a rating for One to One");
                }
                else if (isnumeric_self_assessment.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Self Assessment");
                }
                else if (isnumeric_leaves_manegement.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Leaves Management");
                }
                else if (isnumeric_internal_process.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Internal Process");
                }
                else if (isnumeric_followups.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Followups");
                }
                else if (isnumeric_ind_events.Value == 0)
                {
                    MessageBox.Show("Please select a rating for IND events");
                }
                else if (isnumeric_team_huddle.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Huddle");
                }
                else if (isnumeric_team_meetings.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Meetings");
                }
                else if (isnumeric_team_building.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Building");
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
                cmd.CommandText = "dbo.usp_kpiscorecard_managerfeedback_update_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                cmd.Parameters.AddWithValue("@Month",month.Value.Date);
                cmd.Parameters.AddWithValue("@ReportingManager", reportingmanager.Text);
                cmd.Parameters.AddWithValue("@EmpName",empname.Text);
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@Urgent_Escalations", isnumeric_urgent_escalations.Value);
                cmd.Parameters.AddWithValue("@Quality_Errors",isnumeric_quality_errors.Value);
                cmd.Parameters.AddWithValue("@Compliance_Trainings",isnumeric_compliance_training.Value);
                cmd.Parameters.AddWithValue("@DataPrivacy", isnumeric_dataprivacy.Value);
                cmd.Parameters.AddWithValue("@AcionRequest",isnumeric_action_request.Value);
                cmd.Parameters.AddWithValue("@CPD_Trainings",isnumeric_cpd.Value);
                cmd.Parameters.AddWithValue("@OneToOne",isnumeric_onetoone.Value);
                cmd.Parameters.AddWithValue("@Self_Assessment",isnumeric_self_assessment.Value);
                cmd.Parameters.AddWithValue("@Leaves_Management",isnumeric_leaves_manegement.Value);
                cmd.Parameters.AddWithValue("@Internal_Process",isnumeric_internal_process.Value);
                cmd.Parameters.AddWithValue("@Followups",isnumeric_followups.Value);
                cmd.Parameters.AddWithValue("@IND_Event",isnumeric_ind_events.Value);
                cmd.Parameters.AddWithValue("@Team_Huddle",isnumeric_team_huddle.Value);
                cmd.Parameters.AddWithValue("@Team_Meetings",isnumeric_team_meetings.Value);
                cmd.Parameters.AddWithValue("@Team_Building",isnumeric_team_building.Value);

                ///if conditions
                if (month.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Month");
                }
                else if (string.IsNullOrEmpty(reportingmanager.Text))
                {
                    MessageBox.Show("Please update Reporting Manager");
                }
                else if (string.IsNullOrEmpty(empname.Text))
                {
                    MessageBox.Show("Please update EmpName");
                }
                else if (isnumeric_urgent_escalations.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Urgent Escalations");
                }
                else if (isnumeric_quality_errors.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Quality Error");
                }
                else if (isnumeric_compliance_training.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Compliance Training");
                }
                else if (isnumeric_dataprivacy.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Data Privacy");
                }
                else if (isnumeric_action_request.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Action Request");
                }
                else if (isnumeric_cpd.Value == 0)
                {
                    MessageBox.Show("Please select a rating for CPD Training");
                }
                else if (isnumeric_onetoone.Value == 0)
                {
                    MessageBox.Show("Please select a rating for One to One");
                }
                else if (isnumeric_self_assessment.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Self Assessment");
                }
                else if (isnumeric_leaves_manegement.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Leaves Management");
                }
                else if (isnumeric_internal_process.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Internal Process");
                }
                else if (isnumeric_followups.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Followups");
                }
                else if (isnumeric_ind_events.Value == 0)
                {
                    MessageBox.Show("Please select a rating for IND events");
                }
                else if (isnumeric_team_huddle.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Huddle");
                }
                else if (isnumeric_team_meetings.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Meetings");
                }
                else if (isnumeric_team_building.Value == 0)
                {
                    MessageBox.Show("Please select a rating for Team Building");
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

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
            this.Hide();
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
                    month.Text = row.Cells["txtMonth"].Value.ToString();
                    month.CustomFormat = "MMM-yyyy";
                    reportingmanager.Text = row.Cells["txtReportingManager"].Value.ToString();
                    empname.Text = row.Cells["txtEmpName"].Value.ToString();
                    //isnumeric_team_building.Value = Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString());
                    if (Convert.ToInt32(row.Cells["txtUrgent_Escalations_KPI_Client"].Value.ToString()) == 1)
                    {
                        urgent_escalations1.Checked = true;
                        urgent_escalations2.Checked = false;
                        urgent_escalations3.Checked = false;
                        urgent_escalations4.Checked = false;
                        urgent_escalations5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtUrgent_Escalations_KPI_Client"].Value.ToString()) == 2)
                    {
                        urgent_escalations1.Checked = false;
                        urgent_escalations2.Checked = true;
                        urgent_escalations3.Checked = false;
                        urgent_escalations4.Checked = false;
                        urgent_escalations5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtUrgent_Escalations_KPI_Client"].Value.ToString()) == 3)
                    {
                        urgent_escalations1.Checked = false;
                        urgent_escalations2.Checked = false;
                        urgent_escalations3.Checked = true;
                        urgent_escalations4.Checked = false;
                        urgent_escalations5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtUrgent_Escalations_KPI_Client"].Value.ToString()) == 4)
                    {
                        urgent_escalations1.Checked = false;
                        urgent_escalations2.Checked = false;
                        urgent_escalations3.Checked = false;
                        urgent_escalations4.Checked = true;
                        urgent_escalations5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtUrgent_Escalations_KPI_Client"].Value.ToString()) == 5)
                    {
                        urgent_escalations1.Checked = false;
                        urgent_escalations2.Checked = false;
                        urgent_escalations3.Checked = false;
                        urgent_escalations4.Checked = false;
                        urgent_escalations5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtQualityErrors_Action_KPI_Client"].Value.ToString()) == 1)
                    {
                        quality_errors1.Checked = true;
                        quality_errors2.Checked = false;
                        quality_errors3.Checked = false;
                        quality_errors4.Checked = false;
                        quality_errors5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtQualityErrors_Action_KPI_Client"].Value.ToString()) == 2)
                    {
                        quality_errors1.Checked = false;
                        quality_errors2.Checked = true;
                        quality_errors3.Checked = false;
                        quality_errors4.Checked = false;
                        quality_errors5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtQualityErrors_Action_KPI_Client"].Value.ToString()) == 3)
                    {
                        quality_errors1.Checked = false;
                        quality_errors2.Checked = false;
                        quality_errors3.Checked = true;
                        quality_errors4.Checked = false;
                        quality_errors5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtQualityErrors_Action_KPI_Client"].Value.ToString()) == 4)
                    {
                        quality_errors1.Checked = false;
                        quality_errors2.Checked = false;
                        quality_errors3.Checked = false;
                        quality_errors4.Checked = true;
                        quality_errors5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtQualityErrors_Action_KPI_Client"].Value.ToString()) == 5)
                    {
                        quality_errors1.Checked = false;
                        quality_errors2.Checked = false;
                        quality_errors3.Checked = false;
                        quality_errors4.Checked = false;
                        quality_errors5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtCompliance_Trainings_KPI_Client"].Value.ToString()) == 1)
                    {
                        compliance_training1.Checked = true;
                        compliance_training2.Checked = false;
                        compliance_training3.Checked = false;
                        compliance_training4.Checked = false;
                        compliance_training5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCompliance_Trainings_KPI_Client"].Value.ToString()) == 2)
                    {
                        compliance_training1.Checked = false;
                        compliance_training2.Checked = true;
                        compliance_training3.Checked = false;
                        compliance_training4.Checked = false;
                        compliance_training5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCompliance_Trainings_KPI_Client"].Value.ToString()) == 3)
                    {
                        compliance_training1.Checked = false;
                        compliance_training2.Checked = false;
                        compliance_training3.Checked = true;
                        compliance_training4.Checked = false;
                        compliance_training5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCompliance_Trainings_KPI_Client"].Value.ToString()) == 4)
                    {
                        compliance_training1.Checked = false;
                        compliance_training2.Checked = false;
                        compliance_training3.Checked = false;
                        compliance_training4.Checked = true;
                        compliance_training5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCompliance_Trainings_KPI_Client"].Value.ToString()) == 5)
                    {
                        compliance_training1.Checked = false;
                        compliance_training2.Checked = false;
                        compliance_training3.Checked = false;
                        compliance_training4.Checked = false;
                        compliance_training5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtDataPrivacy_InformationSecurityPolicy_KPI_Client"].Value.ToString()) == 1)
                    {
                        dataprivacy_1.Checked = true;
                        dataprivacy_2.Checked = false;
                        dataprivacy_3.Checked = false;
                        dataprivacy_4.Checked = false;
                        dataprivacy_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtDataPrivacy_InformationSecurityPolicy_KPI_Client"].Value.ToString()) == 2)
                    {
                        dataprivacy_1.Checked = false;
                        dataprivacy_2.Checked = true;
                        dataprivacy_3.Checked = false;
                        dataprivacy_4.Checked = false;
                        dataprivacy_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtDataPrivacy_InformationSecurityPolicy_KPI_Client"].Value.ToString()) == 3)
                    {
                        dataprivacy_1.Checked = false;
                        dataprivacy_2.Checked = false;
                        dataprivacy_3.Checked = true;
                        dataprivacy_4.Checked = false;
                        dataprivacy_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtDataPrivacy_InformationSecurityPolicy_KPI_Client"].Value.ToString()) == 4)
                    {
                        dataprivacy_1.Checked = false;
                        dataprivacy_2.Checked = false;
                        dataprivacy_3.Checked = false;
                        dataprivacy_4.Checked = true;
                        dataprivacy_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtDataPrivacy_InformationSecurityPolicy_KPI_Client"].Value.ToString()) == 5)
                    {
                        dataprivacy_1.Checked = false;
                        dataprivacy_2.Checked = false;
                        dataprivacy_3.Checked = false;
                        dataprivacy_4.Checked = false;
                        dataprivacy_5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtActionRequest_KPI_Client"].Value.ToString()) == 1)
                    {
                        action_request1.Checked = true;
                        action_request2.Checked = false;
                        action_request3.Checked = false;
                        action_request4.Checked = false;
                        action_request5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtActionRequest_KPI_Client"].Value.ToString()) == 2)
                    {
                        action_request1.Checked = false;
                        action_request2.Checked = true;
                        action_request3.Checked = false;
                        action_request4.Checked = false;
                        action_request5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtActionRequest_KPI_Client"].Value.ToString()) == 3)
                    {
                        action_request1.Checked = false;
                        action_request2.Checked = false;
                        action_request3.Checked = true;
                        action_request4.Checked = false;
                        action_request5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtActionRequest_KPI_Client"].Value.ToString()) == 4)
                    {
                        action_request1.Checked = false;
                        action_request2.Checked = false;
                        action_request3.Checked = false;
                        action_request4.Checked = true;
                        action_request5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtActionRequest_KPI_Client"].Value.ToString()) == 5)
                    {
                        action_request1.Checked = false;
                        action_request2.Checked = false;
                        action_request3.Checked = false;
                        action_request4.Checked = false;
                        action_request5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtCPDTrainings_KPI_People"].Value.ToString()) == 1)
                    {
                        cpd_trainings1.Checked = true;
                        cpd_trainings2.Checked = false;
                        cpd_trainings3.Checked = false;
                        cpd_trainings4.Checked = false;
                        cpd_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCPDTrainings_KPI_People"].Value.ToString()) == 2)
                    {
                        cpd_trainings1.Checked = false;
                        cpd_trainings2.Checked = true;
                        cpd_trainings3.Checked = false;
                        cpd_trainings4.Checked = false;
                        cpd_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCPDTrainings_KPI_People"].Value.ToString()) == 3)
                    {
                        cpd_trainings1.Checked = false;
                        cpd_trainings2.Checked = false;
                        cpd_trainings3.Checked = true;
                        cpd_trainings4.Checked = false;
                        cpd_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCPDTrainings_KPI_People"].Value.ToString()) == 4)
                    {
                        cpd_trainings1.Checked = false;
                        cpd_trainings2.Checked = false;
                        cpd_trainings3.Checked = false;
                        cpd_trainings4.Checked = true;
                        cpd_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtCPDTrainings_KPI_People"].Value.ToString()) == 5)
                    {
                        cpd_trainings1.Checked = false;
                        cpd_trainings2.Checked = false;
                        cpd_trainings3.Checked = false;
                        cpd_trainings4.Checked = false;
                        cpd_trainings5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtOneToOne_Involvement_KPI_People"].Value.ToString()) == 1)
                    {
                        onetoone_1.Checked = true;
                        onetoone_2.Checked = false;
                        onetoone_3.Checked = false;
                        onetoone_4.Checked = false;
                        onetoone_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtOneToOne_Involvement_KPI_People"].Value.ToString()) == 2)
                    {
                        onetoone_1.Checked = false;
                        onetoone_2.Checked = true;
                        onetoone_3.Checked = false;
                        onetoone_4.Checked = false;
                        onetoone_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtOneToOne_Involvement_KPI_People"].Value.ToString()) == 3)
                    {
                        onetoone_1.Checked = false;
                        onetoone_2.Checked = false;
                        onetoone_3.Checked = true;
                        onetoone_4.Checked = false;
                        onetoone_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtOneToOne_Involvement_KPI_People"].Value.ToString()) == 4)
                    {
                        onetoone_1.Checked = false;
                        onetoone_2.Checked = false;
                        onetoone_3.Checked = false;
                        onetoone_4.Checked = true;
                        onetoone_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtOneToOne_Involvement_KPI_People"].Value.ToString()) == 5)
                    {
                        onetoone_1.Checked = false;
                        onetoone_2.Checked = false;
                        onetoone_3.Checked = false;
                        onetoone_4.Checked = false;
                        onetoone_5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtSelfAssessment_KPI_People"].Value.ToString()) == 1)
                    {
                        self_assessment1.Checked = true;
                        self_assessment2.Checked = false;
                        self_assessment3.Checked = false;
                        self_assessment4.Checked = false;
                        self_assessment5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtSelfAssessment_KPI_People"].Value.ToString()) == 2)
                    {
                        self_assessment1.Checked = false;
                        self_assessment2.Checked = true;
                        self_assessment3.Checked = false;
                        self_assessment4.Checked = false;
                        self_assessment5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtSelfAssessment_KPI_People"].Value.ToString()) == 3)
                    {
                        self_assessment1.Checked = false;
                        self_assessment2.Checked = false;
                        self_assessment3.Checked = true;
                        self_assessment4.Checked = false;
                        self_assessment5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtSelfAssessment_KPI_People"].Value.ToString()) == 4)
                    {
                        self_assessment1.Checked = false;
                        self_assessment2.Checked = false;
                        self_assessment3.Checked = false;
                        self_assessment4.Checked = true;
                        self_assessment5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtSelfAssessment_KPI_People"].Value.ToString()) == 5)
                    {
                        self_assessment1.Checked = false;
                        self_assessment2.Checked = false;
                        self_assessment3.Checked = false;
                        self_assessment4.Checked = false;
                        self_assessment5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtLeaves_Management_KPI_People"].Value.ToString()) == 1)
                    {
                        leaves_management1.Checked = true;
                        leaves_management2.Checked = false;
                        leaves_management3.Checked = false;
                        leaves_management4.Checked = false;
                        leaves_management5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtLeaves_Management_KPI_People"].Value.ToString()) == 2)
                    {
                        leaves_management1.Checked = false;
                        leaves_management2.Checked = true;
                        leaves_management3.Checked = false;
                        leaves_management4.Checked = false;
                        leaves_management5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtLeaves_Management_KPI_People"].Value.ToString()) == 3)
                    {
                        leaves_management1.Checked = false;
                        leaves_management2.Checked = false;
                        leaves_management3.Checked = true;
                        leaves_management4.Checked = false;
                        leaves_management5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtLeaves_Management_KPI_People"].Value.ToString()) == 4)
                    {
                        leaves_management1.Checked = false;
                        leaves_management2.Checked = false;
                        leaves_management3.Checked = false;
                        leaves_management4.Checked = true;
                        leaves_management5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtLeaves_Management_KPI_People"].Value.ToString()) == 5)
                    {
                        leaves_management1.Checked = false;
                        leaves_management2.Checked = false;
                        leaves_management3.Checked = false;
                        leaves_management4.Checked = false;
                        leaves_management5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtInternal_Process_Trainings_KPI_People"].Value.ToString()) == 1)
                    {
                        internal_process_trainings1.Checked = true;
                        internal_process_trainings2.Checked = false;
                        internal_process_trainings3.Checked = false;
                        internal_process_trainings4.Checked = false;
                        internal_process_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtInternal_Process_Trainings_KPI_People"].Value.ToString()) == 2)
                    {
                        internal_process_trainings1.Checked = false;
                        internal_process_trainings2.Checked = true;
                        internal_process_trainings3.Checked = false;
                        internal_process_trainings4.Checked = false;
                        internal_process_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtInternal_Process_Trainings_KPI_People"].Value.ToString()) == 3)
                    {
                        internal_process_trainings1.Checked = false;
                        internal_process_trainings2.Checked = false;
                        internal_process_trainings3.Checked = true;
                        internal_process_trainings4.Checked = false;
                        internal_process_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtInternal_Process_Trainings_KPI_People"].Value.ToString()) == 4)
                    {
                        internal_process_trainings1.Checked = false;
                        internal_process_trainings2.Checked = false;
                        internal_process_trainings3.Checked = false;
                        internal_process_trainings4.Checked = true;
                        internal_process_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtInternal_Process_Trainings_KPI_People"].Value.ToString()) == 5)
                    {
                        internal_process_trainings1.Checked = false;
                        internal_process_trainings2.Checked = false;
                        internal_process_trainings3.Checked = false;
                        internal_process_trainings4.Checked = false;
                        internal_process_trainings5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtFollowups_KPI_People"].Value.ToString()) == 1)
                    {
                        followups_1.Checked = true;
                        followups_2.Checked = false;
                        followups_3.Checked = false;
                        followups_4.Checked = false;
                        followups_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtFollowups_KPI_People"].Value.ToString()) == 2)
                    {
                        followups_1.Checked = false;
                        followups_2.Checked = true;
                        followups_3.Checked = false;
                        followups_4.Checked = false;
                        followups_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtFollowups_KPI_People"].Value.ToString()) == 3)
                    {
                        followups_1.Checked = false;
                        followups_2.Checked = false;
                        followups_3.Checked = true;
                        followups_4.Checked = false;
                        followups_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtFollowups_KPI_People"].Value.ToString()) == 4)
                    {
                        followups_1.Checked = false;
                        followups_2.Checked = false;
                        followups_3.Checked = false;
                        followups_4.Checked = true;
                        followups_5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtFollowups_KPI_People"].Value.ToString()) == 5)
                    {
                        followups_1.Checked = false;
                        followups_2.Checked = false;
                        followups_3.Checked = false;
                        followups_4.Checked = false;
                        followups_5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtIND_Event_KPI_People"].Value.ToString()) == 1)
                    {
                        ind_events_trainings1.Checked = true;
                        ind_events_trainings2.Checked = false;
                        ind_events_trainings3.Checked = false;
                        ind_events_trainings4.Checked = false;
                        ind_events_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtIND_Event_KPI_People"].Value.ToString()) == 2)
                    {
                        ind_events_trainings1.Checked = false;
                        ind_events_trainings2.Checked = true;
                        ind_events_trainings3.Checked = false;
                        ind_events_trainings4.Checked = false;
                        ind_events_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtIND_Event_KPI_People"].Value.ToString()) == 3)
                    {
                        ind_events_trainings1.Checked = false;
                        ind_events_trainings2.Checked = false;
                        ind_events_trainings3.Checked = true;
                        ind_events_trainings4.Checked = false;
                        ind_events_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtIND_Event_KPI_People"].Value.ToString()) == 4)
                    {
                        ind_events_trainings1.Checked = false;
                        ind_events_trainings2.Checked = false;
                        ind_events_trainings3.Checked = false;
                        ind_events_trainings4.Checked = true;
                        ind_events_trainings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtIND_Event_KPI_People"].Value.ToString()) == 5)
                    {
                        ind_events_trainings1.Checked = false;
                        ind_events_trainings2.Checked = false;
                        ind_events_trainings3.Checked = false;
                        ind_events_trainings4.Checked = false;
                        ind_events_trainings5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtTeam_Huddle_KPI_Opex"].Value.ToString()) == 1)
                    {
                        team_huddle1.Checked = true;
                        team_huddle2.Checked = false;
                        team_huddle3.Checked = false;
                        team_huddle4.Checked = false;
                        team_huddle5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Huddle_KPI_Opex"].Value.ToString()) == 2)
                    {
                        team_huddle1.Checked = false;
                        team_huddle2.Checked = true;
                        team_huddle3.Checked = false;
                        team_huddle4.Checked = false;
                        team_huddle5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Huddle_KPI_Opex"].Value.ToString()) == 3)
                    {
                        team_huddle1.Checked = false;
                        team_huddle2.Checked = false;
                        team_huddle3.Checked = true;
                        team_huddle4.Checked = false;
                        team_huddle5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Huddle_KPI_Opex"].Value.ToString()) == 4)
                    {
                        team_huddle1.Checked = false;
                        team_huddle2.Checked = false;
                        team_huddle3.Checked = false;
                        team_huddle4.Checked = true;
                        team_huddle5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Huddle_KPI_Opex"].Value.ToString()) == 5)
                    {
                        team_huddle1.Checked = false;
                        team_huddle2.Checked = false;
                        team_huddle3.Checked = false;
                        team_huddle4.Checked = false;
                        team_huddle5.Checked = true;
                    }

                    if (Convert.ToInt32(row.Cells["txtTeam_Meetings_KPI_Opex"].Value.ToString()) == 1)
                    {
                        team_meetings1.Checked = true;
                        team_meetings2.Checked = false;
                        team_meetings3.Checked = false;
                        team_meetings4.Checked = false;
                        team_meetings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Meetings_KPI_Opex"].Value.ToString()) == 2)
                    {
                        team_meetings1.Checked = false;
                        team_meetings2.Checked = true;
                        team_meetings3.Checked = false;
                        team_meetings4.Checked = false;
                        team_meetings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Meetings_KPI_Opex"].Value.ToString()) == 3)
                    {
                        team_meetings1.Checked = false;
                        team_meetings2.Checked = false;
                        team_meetings3.Checked = true;
                        team_meetings4.Checked = false;
                        team_meetings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Meetings_KPI_Opex"].Value.ToString()) == 4)
                    {
                        team_meetings1.Checked = false;
                        team_meetings2.Checked = false;
                        team_meetings3.Checked = false;
                        team_meetings4.Checked = true;
                        team_meetings5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Meetings_KPI_Opex"].Value.ToString()) == 5)
                    {
                        team_meetings1.Checked = false;
                        team_meetings2.Checked = false;
                        team_meetings3.Checked = false;
                        team_meetings4.Checked = false;
                        team_meetings5.Checked = true;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString()) == 1)
                    {
                        team_building1.Checked = true;
                        team_building2.Checked = false;
                        team_building3.Checked = false;
                        team_building4.Checked = false;
                        team_building5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString()) == 2)
                    {
                        team_building1.Checked = false;
                        team_building2.Checked = true;
                        team_building3.Checked = false;
                        team_building4.Checked = false;
                        team_building5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString()) == 3)
                    {
                        team_building1.Checked = false;
                        team_building2.Checked = false;
                        team_building3.Checked = true;
                        team_building4.Checked = false;
                        team_building5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString()) == 4)
                    {
                        team_building1.Checked = false;
                        team_building2.Checked = false;
                        team_building3.Checked = false;
                        team_building4.Checked = true;
                        team_building5.Checked = false;
                    }
                    else if (Convert.ToInt32(row.Cells["txtTeam_Building_KPI_People"].Value.ToString()) == 5)
                    {
                        team_building1.Checked = false;
                        team_building2.Checked = false;
                        team_building3.Checked = false;
                        team_building4.Checked = false;
                        team_building5.Checked = true;
                    }


                }
                update.Enabled = true;
            }
            else
            {
                requestid.Focus();
                update.Enabled = false;
                insert.Enabled = true;
            }
        }

        

        private void searchby_month_ValueChanged(object sender, EventArgs e)
        {
            searchby_month.CustomFormat = "MMM-yyyy";
            datagridview_display_overall();
        }

        private void searchby_month_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                searchby_month.CustomFormat = " ";
            }
        }

        private void searchby_empname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                searchby_empname.SelectedIndex = -1;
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

                if (string.IsNullOrEmpty(searchby_empname.Text) && searchby_month.Text.Trim() == string.Empty)
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,Year,Month,ReportingManager,EmpID,EmpName,Comments,Urgent_Escalations_KPI_Client,QualityErrors_Action_KPI_Client,Compliance_Trainings_KPI_Client,DataPrivacy_InformationSecurityPolicy_KPI_Client,ActionRequest_KPI_Client,CPDTrainings_KPI_People,OneToOne_Involvement_KPI_People,SelfAssessment_KPI_People,Leaves_Management_KPI_People,Internal_Process_Trainings_KPI_People,Followups_KPI_People,IND_Event_KPI_People,Team_Huddle_KPI_Opex,Team_Meetings_KPI_Opex,Team_Building_KPI_People from dbo.tbl_kpiscorecard_managerfeedback_dotnet with(nolock) where IsDeleted = 0 order by lastupdateddatetime desc";
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_kpiscorecard_managerfeedback_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchby_empname.Text))
                    {
                        cmd.Parameters.AddWithValue("@EmpName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EmpName", searchby_empname.Text);
                    }
                    if (searchby_month.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Month", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Month",searchby_month.Value.Date);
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

        private void searchby_empname_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_KPIScoreCard_ManagerFeedback_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void isnumeric_team_meetings_ValueChanged(object sender, EventArgs e)
        {

        }
        
    }
}
