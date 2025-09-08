namespace Scorecard
{
    partial class AuditWorkflow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.exporttoexcel = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.searchby_requestid = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.searchby_auditassignedto = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.id = new System.Windows.Forms.TextBox();
            this.requestid = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.auditstatus = new System.Windows.Forms.ComboBox();
            this.observation = new System.Windows.Forms.TextBox();
            this.update = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.assignedto = new System.Windows.Forms.ComboBox();
            this.accesscheck = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.searchby_auditstatus = new System.Windows.Forms.ComboBox();
            this.txtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPending_Ageing = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAssignedTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOutstandingStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDataSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAuditAssignedTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAuditStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtObservation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAuditStatus_Final = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(31, 18);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(225, 35);
            this.button1.TabIndex = 0;
            this.button1.Text = "Run Randomizer";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.searchby_auditstatus);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.exporttoexcel);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.searchby_requestid);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.searchby_auditassignedto);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(541, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1031, 900);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // exporttoexcel
            // 
            this.exporttoexcel.Location = new System.Drawing.Point(512, 19);
            this.exporttoexcel.Name = "exporttoexcel";
            this.exporttoexcel.Size = new System.Drawing.Size(148, 36);
            this.exporttoexcel.TabIndex = 7;
            this.exporttoexcel.Text = "Export to Excel";
            this.exporttoexcel.UseVisualStyleBackColor = true;
            this.exporttoexcel.Click += new System.EventHandler(this.exporttoexcel_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(271, 18);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(225, 35);
            this.button3.TabIndex = 6;
            this.button3.Text = "Audit Trail Report";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // searchby_requestid
            // 
            this.searchby_requestid.Location = new System.Drawing.Point(389, 70);
            this.searchby_requestid.Name = "searchby_requestid";
            this.searchby_requestid.Size = new System.Drawing.Size(216, 26);
            this.searchby_requestid.TabIndex = 5;
            this.searchby_requestid.TextChanged += new System.EventHandler(this.searchby_requestid_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(421, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Search by Request ID";
            // 
            // searchby_auditassignedto
            // 
            this.searchby_auditassignedto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchby_auditassignedto.FormattingEnabled = true;
            this.searchby_auditassignedto.Location = new System.Drawing.Point(31, 70);
            this.searchby_auditassignedto.Name = "searchby_auditassignedto";
            this.searchby_auditassignedto.Size = new System.Drawing.Size(342, 28);
            this.searchby_auditassignedto.TabIndex = 3;
            this.searchby_auditassignedto.SelectedIndexChanged += new System.EventHandler(this.searchby_auditassignedto_SelectedIndexChanged);
            this.searchby_auditassignedto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchby_auditassignedto_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(83, 107);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(213, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Search by Audit Assigned To";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtID,
            this.txtRequestID,
            this.txtPartyName,
            this.txtRequestDate,
            this.txtPending_Ageing,
            this.txtAssignedTo,
            this.txtOutstandingStatus,
            this.txtRequestStatus,
            this.txtDataSource,
            this.txtAuditAssignedTo,
            this.txtAuditStatus,
            this.txtObservation,
            this.txtAuditStatus_Final});
            this.dataGridView1.Location = new System.Drawing.Point(31, 134);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(970, 734);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "RequestID";
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(149, 70);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(100, 26);
            this.id.TabIndex = 1;
            // 
            // requestid
            // 
            this.requestid.Location = new System.Drawing.Point(149, 105);
            this.requestid.Name = "requestid";
            this.requestid.Size = new System.Drawing.Size(162, 26);
            this.requestid.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Audit Status";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 290);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Observation";
            // 
            // auditstatus
            // 
            this.auditstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.auditstatus.FormattingEnabled = true;
            this.auditstatus.Location = new System.Drawing.Point(149, 173);
            this.auditstatus.Name = "auditstatus";
            this.auditstatus.Size = new System.Drawing.Size(241, 28);
            this.auditstatus.TabIndex = 5;
            // 
            // observation
            // 
            this.observation.Location = new System.Drawing.Point(149, 290);
            this.observation.Multiline = true;
            this.observation.Name = "observation";
            this.observation.Size = new System.Drawing.Size(356, 66);
            this.observation.TabIndex = 9;
            // 
            // update
            // 
            this.update.Location = new System.Drawing.Point(50, 396);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(104, 51);
            this.update.TabIndex = 10;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // reset
            // 
            this.reset.Location = new System.Drawing.Point(208, 396);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(136, 51);
            this.reset.TabIndex = 11;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(12, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(98, 41);
            this.button2.TabIndex = 12;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 232);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "Assigned To";
            // 
            // assignedto
            // 
            this.assignedto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.assignedto.FormattingEnabled = true;
            this.assignedto.Location = new System.Drawing.Point(149, 232);
            this.assignedto.Name = "assignedto";
            this.assignedto.Size = new System.Drawing.Size(305, 28);
            this.assignedto.TabIndex = 7;
            // 
            // accesscheck
            // 
            this.accesscheck.FormattingEnabled = true;
            this.accesscheck.Location = new System.Drawing.Point(1614, 36);
            this.accesscheck.Name = "accesscheck";
            this.accesscheck.Size = new System.Drawing.Size(121, 28);
            this.accesscheck.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(645, 107);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(172, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "Search by Audit Status";
            // 
            // searchby_auditstatus
            // 
            this.searchby_auditstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchby_auditstatus.FormattingEnabled = true;
            this.searchby_auditstatus.Location = new System.Drawing.Point(630, 70);
            this.searchby_auditstatus.Name = "searchby_auditstatus";
            this.searchby_auditstatus.Size = new System.Drawing.Size(200, 28);
            this.searchby_auditstatus.TabIndex = 9;
            this.searchby_auditstatus.SelectedIndexChanged += new System.EventHandler(this.searchby_auditstatus_SelectedIndexChanged);
            this.searchby_auditstatus.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchby_auditstatus_KeyDown);
            // 
            // txtID
            // 
            this.txtID.DataPropertyName = "ID";
            this.txtID.HeaderText = "ID";
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Visible = false;
            this.txtID.Width = 50;
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "RequestID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtPartyName
            // 
            this.txtPartyName.DataPropertyName = "PartyName";
            this.txtPartyName.HeaderText = "PartyName";
            this.txtPartyName.Name = "txtPartyName";
            this.txtPartyName.ReadOnly = true;
            // 
            // txtRequestDate
            // 
            this.txtRequestDate.DataPropertyName = "RequestDate";
            this.txtRequestDate.HeaderText = "RequestDate";
            this.txtRequestDate.Name = "txtRequestDate";
            this.txtRequestDate.ReadOnly = true;
            // 
            // txtPending_Ageing
            // 
            this.txtPending_Ageing.DataPropertyName = "Pending_Ageing";
            this.txtPending_Ageing.HeaderText = "Pending_Ageing_Days";
            this.txtPending_Ageing.Name = "txtPending_Ageing";
            this.txtPending_Ageing.ReadOnly = true;
            // 
            // txtAssignedTo
            // 
            this.txtAssignedTo.DataPropertyName = "AssignedTo";
            this.txtAssignedTo.HeaderText = "AssignedTo";
            this.txtAssignedTo.Name = "txtAssignedTo";
            this.txtAssignedTo.ReadOnly = true;
            // 
            // txtOutstandingStatus
            // 
            this.txtOutstandingStatus.DataPropertyName = "OutstandingStatus";
            this.txtOutstandingStatus.HeaderText = "OutstandingStatus";
            this.txtOutstandingStatus.Name = "txtOutstandingStatus";
            this.txtOutstandingStatus.ReadOnly = true;
            // 
            // txtRequestStatus
            // 
            this.txtRequestStatus.DataPropertyName = "RequestStatus";
            this.txtRequestStatus.HeaderText = "RequestStatus";
            this.txtRequestStatus.Name = "txtRequestStatus";
            this.txtRequestStatus.ReadOnly = true;
            // 
            // txtDataSource
            // 
            this.txtDataSource.DataPropertyName = "DataSource";
            this.txtDataSource.HeaderText = "DataSource";
            this.txtDataSource.Name = "txtDataSource";
            this.txtDataSource.ReadOnly = true;
            // 
            // txtAuditAssignedTo
            // 
            this.txtAuditAssignedTo.DataPropertyName = "AuditAssignedTo";
            this.txtAuditAssignedTo.HeaderText = "AuditAssignedTo";
            this.txtAuditAssignedTo.Name = "txtAuditAssignedTo";
            this.txtAuditAssignedTo.ReadOnly = true;
            // 
            // txtAuditStatus
            // 
            this.txtAuditStatus.DataPropertyName = "AuditStatus";
            this.txtAuditStatus.HeaderText = "AuditStatus";
            this.txtAuditStatus.Name = "txtAuditStatus";
            this.txtAuditStatus.ReadOnly = true;
            // 
            // txtObservation
            // 
            this.txtObservation.DataPropertyName = "Observation";
            this.txtObservation.HeaderText = "Observation";
            this.txtObservation.Name = "txtObservation";
            this.txtObservation.ReadOnly = true;
            // 
            // txtAuditStatus_Final
            // 
            this.txtAuditStatus_Final.DataPropertyName = "AuditStatus_Final";
            this.txtAuditStatus_Final.HeaderText = "AuditStatus_Final";
            this.txtAuditStatus_Final.Name = "txtAuditStatus_Final";
            this.txtAuditStatus_Final.ReadOnly = true;
            this.txtAuditStatus_Final.Visible = false;
            // 
            // AuditWorkflow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1834, 924);
            this.Controls.Add(this.accesscheck);
            this.Controls.Add(this.assignedto);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.reset);
            this.Controls.Add(this.update);
            this.Controls.Add(this.observation);
            this.Controls.Add(this.auditstatus);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.requestid);
            this.Controls.Add(this.id);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "AuditWorkflow";
            this.Text = "AuditWorkflow";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AuditWorkflow_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.TextBox requestid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox auditstatus;
        private System.Windows.Forms.TextBox observation;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox searchby_auditassignedto;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox searchby_requestid;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox assignedto;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button exporttoexcel;
        private System.Windows.Forms.ComboBox accesscheck;
        private System.Windows.Forms.ComboBox searchby_auditstatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtPartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtPending_Ageing;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAssignedTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOutstandingStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDataSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAuditAssignedTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAuditStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtObservation;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAuditStatus_Final;
    }
}