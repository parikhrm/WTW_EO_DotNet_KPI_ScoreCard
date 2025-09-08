namespace Scorecard
{
    partial class ParamtersAddedbyLMs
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmf = new System.Windows.Forms.ComboBox();
            this.reportingmanager = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.requestid = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.reset = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.insert = new System.Windows.Forms.Button();
            this.ideasimplemented = new System.Windows.Forms.TextBox();
            this.aomaccuracy = new System.Windows.Forms.TextBox();
            this.overprocessedcases = new System.Windows.Forms.TextBox();
            this.date = new System.Windows.Forms.DateTimePicker();
            this.associatename = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtReportingManager = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAssociateName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOverProcessedCases = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAOMAccuracy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtIdeasImplemented = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCMF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.searchby_reportingmanager = new System.Windows.Forms.ComboBox();
            this.searchby_associatename = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cmf);
            this.groupBox1.Controls.Add(this.reportingmanager);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.requestid);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.update);
            this.groupBox1.Controls.Add(this.insert);
            this.groupBox1.Controls.Add(this.ideasimplemented);
            this.groupBox1.Controls.Add(this.aomaccuracy);
            this.groupBox1.Controls.Add(this.overprocessedcases);
            this.groupBox1.Controls.Add(this.date);
            this.groupBox1.Controls.Add(this.associatename);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(22, 49);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(612, 679);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 513);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "CMF";
            // 
            // cmf
            // 
            this.cmf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmf.FormattingEnabled = true;
            this.cmf.Items.AddRange(new object[] {
            "0",
            "1",
            "2"});
            this.cmf.Location = new System.Drawing.Point(259, 513);
            this.cmf.Name = "cmf";
            this.cmf.Size = new System.Drawing.Size(121, 28);
            this.cmf.TabIndex = 15;
            this.cmf.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmf_KeyDown);
            // 
            // reportingmanager
            // 
            this.reportingmanager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.reportingmanager.FormattingEnabled = true;
            this.reportingmanager.Location = new System.Drawing.Point(259, 97);
            this.reportingmanager.Name = "reportingmanager";
            this.reportingmanager.Size = new System.Drawing.Size(312, 28);
            this.reportingmanager.TabIndex = 3;
            this.reportingmanager.SelectedIndexChanged += new System.EventHandler(this.reportingmanager_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 97);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 20);
            this.label9.TabIndex = 2;
            this.label9.Text = "Reporting Manager";
            // 
            // requestid
            // 
            this.requestid.Location = new System.Drawing.Point(259, 31);
            this.requestid.Name = "requestid";
            this.requestid.Size = new System.Drawing.Size(142, 26);
            this.requestid.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "ID";
            // 
            // reset
            // 
            this.reset.Location = new System.Drawing.Point(330, 576);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(119, 52);
            this.reset.TabIndex = 18;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // update
            // 
            this.update.Location = new System.Drawing.Point(192, 576);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(119, 52);
            this.update.TabIndex = 17;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // insert
            // 
            this.insert.Location = new System.Drawing.Point(54, 576);
            this.insert.Name = "insert";
            this.insert.Size = new System.Drawing.Size(119, 52);
            this.insert.TabIndex = 16;
            this.insert.Text = "Insert";
            this.insert.UseVisualStyleBackColor = true;
            this.insert.Click += new System.EventHandler(this.insert_Click);
            // 
            // ideasimplemented
            // 
            this.ideasimplemented.Location = new System.Drawing.Point(259, 434);
            this.ideasimplemented.Name = "ideasimplemented";
            this.ideasimplemented.Size = new System.Drawing.Size(127, 26);
            this.ideasimplemented.TabIndex = 13;
            // 
            // aomaccuracy
            // 
            this.aomaccuracy.Location = new System.Drawing.Point(259, 364);
            this.aomaccuracy.Name = "aomaccuracy";
            this.aomaccuracy.Size = new System.Drawing.Size(127, 26);
            this.aomaccuracy.TabIndex = 11;
            // 
            // overprocessedcases
            // 
            this.overprocessedcases.Location = new System.Drawing.Point(259, 290);
            this.overprocessedcases.Name = "overprocessedcases";
            this.overprocessedcases.Size = new System.Drawing.Size(127, 26);
            this.overprocessedcases.TabIndex = 9;
            // 
            // date
            // 
            this.date.CustomFormat = " ";
            this.date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date.Location = new System.Drawing.Point(259, 226);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(224, 26);
            this.date.TabIndex = 7;
            this.date.ValueChanged += new System.EventHandler(this.date_ValueChanged);
            this.date.KeyDown += new System.Windows.Forms.KeyEventHandler(this.date_KeyDown);
            this.date.MouseHover += new System.EventHandler(this.date_MouseHover);
            // 
            // associatename
            // 
            this.associatename.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.associatename.FormattingEnabled = true;
            this.associatename.Location = new System.Drawing.Point(259, 164);
            this.associatename.Name = "associatename";
            this.associatename.Size = new System.Drawing.Size(312, 28);
            this.associatename.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 434);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 40);
            this.label6.TabIndex = 12;
            this.label6.Text = "No. Of Ideas \r\nImplemented";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 367);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(198, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "No. Of AOM Discrepancies";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 40);
            this.label3.TabIndex = 8;
            this.label3.Text = "No. Of Over \r\nProcessed Cases";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Associate Name";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtRequestID,
            this.txtReportingManager,
            this.txtAssociateName,
            this.txtDate,
            this.txtOverProcessedCases,
            this.txtAOMAccuracy,
            this.txtIdeasImplemented,
            this.txtCMF});
            this.dataGridView1.Location = new System.Drawing.Point(669, 168);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1074, 462);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "ID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtReportingManager
            // 
            this.txtReportingManager.DataPropertyName = "ReportingManager";
            this.txtReportingManager.HeaderText = "ReportingManager";
            this.txtReportingManager.Name = "txtReportingManager";
            this.txtReportingManager.ReadOnly = true;
            // 
            // txtAssociateName
            // 
            this.txtAssociateName.DataPropertyName = "AssociateName";
            this.txtAssociateName.HeaderText = "AssociateName";
            this.txtAssociateName.Name = "txtAssociateName";
            this.txtAssociateName.ReadOnly = true;
            // 
            // txtDate
            // 
            this.txtDate.DataPropertyName = "Date";
            this.txtDate.HeaderText = "Date";
            this.txtDate.Name = "txtDate";
            this.txtDate.ReadOnly = true;
            // 
            // txtOverProcessedCases
            // 
            this.txtOverProcessedCases.DataPropertyName = "OverProcessedCases";
            this.txtOverProcessedCases.HeaderText = "OverProcessedCases";
            this.txtOverProcessedCases.Name = "txtOverProcessedCases";
            this.txtOverProcessedCases.ReadOnly = true;
            // 
            // txtAOMAccuracy
            // 
            this.txtAOMAccuracy.DataPropertyName = "AOMAccuracy";
            this.txtAOMAccuracy.HeaderText = "AOMAccuracy";
            this.txtAOMAccuracy.Name = "txtAOMAccuracy";
            this.txtAOMAccuracy.ReadOnly = true;
            // 
            // txtIdeasImplemented
            // 
            this.txtIdeasImplemented.DataPropertyName = "IdeasImplemented";
            this.txtIdeasImplemented.HeaderText = "IdeasImplemented";
            this.txtIdeasImplemented.Name = "txtIdeasImplemented";
            this.txtIdeasImplemented.ReadOnly = true;
            // 
            // txtCMF
            // 
            this.txtCMF.DataPropertyName = "CMF";
            this.txtCMF.HeaderText = "CMF";
            this.txtCMF.Name = "txtCMF";
            this.txtCMF.ReadOnly = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(953, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(200, 20);
            this.label8.TabIndex = 3;
            this.label8.Text = "Search by Associate Name";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(83, 30);
            this.button1.TabIndex = 4;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(688, 98);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(221, 20);
            this.label10.TabIndex = 5;
            this.label10.Text = "Search by Reporting Manager";
            // 
            // searchby_reportingmanager
            // 
            this.searchby_reportingmanager.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.searchby_reportingmanager.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.searchby_reportingmanager.FormattingEnabled = true;
            this.searchby_reportingmanager.Location = new System.Drawing.Point(669, 60);
            this.searchby_reportingmanager.Name = "searchby_reportingmanager";
            this.searchby_reportingmanager.Size = new System.Drawing.Size(249, 28);
            this.searchby_reportingmanager.TabIndex = 6;
            this.searchby_reportingmanager.SelectedIndexChanged += new System.EventHandler(this.searchby_reportingmanager_SelectedIndexChanged);
            // 
            // searchby_associatename
            // 
            this.searchby_associatename.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchby_associatename.FormattingEnabled = true;
            this.searchby_associatename.Location = new System.Drawing.Point(939, 60);
            this.searchby_associatename.Name = "searchby_associatename";
            this.searchby_associatename.Size = new System.Drawing.Size(239, 28);
            this.searchby_associatename.TabIndex = 7;
            this.searchby_associatename.SelectedIndexChanged += new System.EventHandler(this.searchby_associatename_SelectedIndexChanged);
            // 
            // ParamtersAddedbyLMs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1771, 789);
            this.Controls.Add(this.searchby_associatename);
            this.Controls.Add(this.searchby_reportingmanager);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Name = "ParamtersAddedbyLMs";
            this.Text = "ParamtersAddedbyLMs";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ParamtersAddedbyLMs_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox associatename;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ideasimplemented;
        private System.Windows.Forms.TextBox aomaccuracy;
        private System.Windows.Forms.TextBox overprocessedcases;
        private System.Windows.Forms.DateTimePicker date;
        private System.Windows.Forms.Button insert;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.TextBox requestid;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox reportingmanager;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmf;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtReportingManager;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAssociateName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOverProcessedCases;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAOMAccuracy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtIdeasImplemented;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCMF;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox searchby_reportingmanager;
        private System.Windows.Forms.ComboBox searchby_associatename;
    }
}