namespace Scorecard
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.associatename = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.reportingmanagername = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.notmet = new System.Windows.Forms.TextBox();
            this.partiallymet = new System.Windows.Forms.TextBox();
            this.met = new System.Windows.Forms.TextBox();
            this.exceeds = new System.Windows.Forms.TextBox();
            this.farexceeds = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.textBox15 = new System.Windows.Forms.TextBox();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.textBox18 = new System.Windows.Forms.TextBox();
            this.textBox19 = new System.Windows.Forms.TextBox();
            this.textBox20 = new System.Windows.Forms.TextBox();
            this.textBox21 = new System.Windows.Forms.TextBox();
            this.textBox22 = new System.Windows.Forms.TextBox();
            this.textBox23 = new System.Windows.Forms.TextBox();
            this.textBox24 = new System.Windows.Forms.TextBox();
            this.textBox25 = new System.Windows.Forms.TextBox();
            this.textBox26 = new System.Windows.Forms.TextBox();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.textBox28 = new System.Windows.Forms.TextBox();
            this.textBox29 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.year = new System.Windows.Forms.DateTimePicker();
            this.workflowandescalationerrors = new System.Windows.Forms.Button();
            this.accesslevel = new System.Windows.Forms.ComboBox();
            this.updatekpi = new System.Windows.Forms.Button();
            this.audittool = new System.Windows.Forms.Button();
            this.accesslevel_2 = new System.Windows.Forms.ComboBox();
            this.managerfeedback = new System.Windows.Forms.Button();
            this.finalratings = new System.Windows.Forms.Button();
            this.txtMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEmpID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAssociate_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOverall_Utilization = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtProductivity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPKT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBreaches = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQuality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEscalations = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOverProcessed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOpenItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtTimeTracker_Discrepancies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtIdeasImplemented = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtMonth,
            this.txtEmpID,
            this.txtAssociate_Name,
            this.txtOverall_Utilization,
            this.txtProductivity,
            this.txtPKT,
            this.txtBreaches,
            this.txtQuality,
            this.txtEscalations,
            this.txtOverProcessed,
            this.txtOpenItems,
            this.txtTimeTracker_Discrepancies,
            this.txtIdeasImplemented});
            this.dataGridView1.Location = new System.Drawing.Point(24, 358);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1835, 665);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(597, 300);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Associate Name";
            // 
            // associatename
            // 
            this.associatename.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.associatename.FormattingEnabled = true;
            this.associatename.Location = new System.Drawing.Point(759, 300);
            this.associatename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.associatename.Name = "associatename";
            this.associatename.Size = new System.Drawing.Size(282, 28);
            this.associatename.TabIndex = 2;
            this.associatename.SelectedIndexChanged += new System.EventHandler(this.associatename_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Purple;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(773, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(424, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "KPI Monthly Score Card";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 300);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Reporting Manager Name";
            // 
            // reportingmanagername
            // 
            this.reportingmanagername.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.reportingmanagername.FormattingEnabled = true;
            this.reportingmanagername.Location = new System.Drawing.Point(258, 300);
            this.reportingmanagername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reportingmanagername.Name = "reportingmanagername";
            this.reportingmanagername.Size = new System.Drawing.Size(282, 28);
            this.reportingmanagername.TabIndex = 5;
            this.reportingmanagername.SelectedIndexChanged += new System.EventHandler(this.reportingmanagername_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(24, 5);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(742, 260);
            this.tabControl1.TabIndex = 6;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(734, 227);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "KPI Index";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tableLayoutPanel1.Controls.Add(this.textBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox4, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.notmet, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.partiallymet, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.met, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.exceeds, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.farexceeds, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.textBox10, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox11, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox12, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox13, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox14, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox15, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox16, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox17, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox18, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox19, 5, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBox20, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox21, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox22, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox23, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox24, 5, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBox25, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.textBox26, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.textBox27, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.textBox28, 4, 4);
            this.tableLayoutPanel1.Controls.Add(this.textBox29, 5, 4);
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 9);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(710, 198);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(4, 43);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(106, 23);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Utilization";
            // 
            // textBox2
            // 
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(4, 81);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(106, 23);
            this.textBox2.TabIndex = 1;
            this.textBox2.Text = "Productivity";
            // 
            // textBox3
            // 
            this.textBox3.Enabled = false;
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(4, 119);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(106, 23);
            this.textBox3.TabIndex = 2;
            this.textBox3.Text = "Quality";
            // 
            // textBox4
            // 
            this.textBox4.Enabled = false;
            this.textBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(4, 157);
            this.textBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(106, 23);
            this.textBox4.TabIndex = 3;
            this.textBox4.Text = "PKT";
            // 
            // notmet
            // 
            this.notmet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.notmet.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notmet.Location = new System.Drawing.Point(121, 5);
            this.notmet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.notmet.Name = "notmet";
            this.notmet.Size = new System.Drawing.Size(90, 23);
            this.notmet.TabIndex = 4;
            this.notmet.Text = "Not Met";
            this.notmet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // partiallymet
            // 
            this.partiallymet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.partiallymet.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.4F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partiallymet.Location = new System.Drawing.Point(221, 5);
            this.partiallymet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.partiallymet.Name = "partiallymet";
            this.partiallymet.Size = new System.Drawing.Size(115, 22);
            this.partiallymet.TabIndex = 5;
            this.partiallymet.Text = "Partially Met";
            this.partiallymet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // met
            // 
            this.met.BackColor = System.Drawing.Color.ForestGreen;
            this.met.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.met.ForeColor = System.Drawing.Color.White;
            this.met.Location = new System.Drawing.Point(347, 5);
            this.met.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.met.Name = "met";
            this.met.Size = new System.Drawing.Size(110, 23);
            this.met.TabIndex = 6;
            this.met.Text = "Met";
            this.met.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // exceeds
            // 
            this.exceeds.BackColor = System.Drawing.Color.Green;
            this.exceeds.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exceeds.ForeColor = System.Drawing.Color.White;
            this.exceeds.Location = new System.Drawing.Point(469, 5);
            this.exceeds.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.exceeds.Name = "exceeds";
            this.exceeds.Size = new System.Drawing.Size(121, 23);
            this.exceeds.TabIndex = 7;
            this.exceeds.Text = "Exceeds";
            this.exceeds.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // farexceeds
            // 
            this.farexceeds.BackColor = System.Drawing.Color.Green;
            this.farexceeds.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.farexceeds.ForeColor = System.Drawing.Color.White;
            this.farexceeds.Location = new System.Drawing.Point(601, 5);
            this.farexceeds.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.farexceeds.Name = "farexceeds";
            this.farexceeds.Size = new System.Drawing.Size(102, 23);
            this.farexceeds.TabIndex = 8;
            this.farexceeds.Text = "Far Exceeds";
            this.farexceeds.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox10
            // 
            this.textBox10.Enabled = false;
            this.textBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox10.Location = new System.Drawing.Point(121, 43);
            this.textBox10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(90, 23);
            this.textBox10.TabIndex = 9;
            this.textBox10.Text = "<= 85%";
            this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox11
            // 
            this.textBox11.Enabled = false;
            this.textBox11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox11.Location = new System.Drawing.Point(221, 43);
            this.textBox11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(115, 23);
            this.textBox11.TabIndex = 10;
            this.textBox11.Text = "85% - 89.99%";
            this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox12
            // 
            this.textBox12.Enabled = false;
            this.textBox12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox12.Location = new System.Drawing.Point(347, 43);
            this.textBox12.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new System.Drawing.Size(110, 23);
            this.textBox12.TabIndex = 11;
            this.textBox12.Text = "90%";
            this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox13
            // 
            this.textBox13.Enabled = false;
            this.textBox13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox13.Location = new System.Drawing.Point(469, 43);
            this.textBox13.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(121, 23);
            this.textBox13.TabIndex = 12;
            this.textBox13.Text = "NA";
            this.textBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox14
            // 
            this.textBox14.Enabled = false;
            this.textBox14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox14.Location = new System.Drawing.Point(601, 43);
            this.textBox14.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new System.Drawing.Size(102, 23);
            this.textBox14.TabIndex = 13;
            this.textBox14.Text = "NA";
            this.textBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox15
            // 
            this.textBox15.Enabled = false;
            this.textBox15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox15.Location = new System.Drawing.Point(121, 81);
            this.textBox15.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new System.Drawing.Size(90, 23);
            this.textBox15.TabIndex = 14;
            this.textBox15.Text = "< 95%";
            this.textBox15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox16
            // 
            this.textBox16.Enabled = false;
            this.textBox16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox16.Location = new System.Drawing.Point(221, 81);
            this.textBox16.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new System.Drawing.Size(115, 23);
            this.textBox16.TabIndex = 15;
            this.textBox16.Text = "95%-100%";
            this.textBox16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox17
            // 
            this.textBox17.Enabled = false;
            this.textBox17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox17.Location = new System.Drawing.Point(347, 81);
            this.textBox17.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new System.Drawing.Size(110, 23);
            this.textBox17.TabIndex = 16;
            this.textBox17.Text = "100%";
            this.textBox17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox18
            // 
            this.textBox18.Enabled = false;
            this.textBox18.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox18.Location = new System.Drawing.Point(469, 81);
            this.textBox18.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox18.Name = "textBox18";
            this.textBox18.Size = new System.Drawing.Size(121, 21);
            this.textBox18.TabIndex = 17;
            this.textBox18.Text = "100.01%-109.99%";
            this.textBox18.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox19
            // 
            this.textBox19.Enabled = false;
            this.textBox19.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox19.Location = new System.Drawing.Point(601, 81);
            this.textBox19.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new System.Drawing.Size(102, 23);
            this.textBox19.TabIndex = 18;
            this.textBox19.Text = ">= 110%";
            this.textBox19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox20
            // 
            this.textBox20.Enabled = false;
            this.textBox20.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox20.Location = new System.Drawing.Point(121, 119);
            this.textBox20.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox20.Name = "textBox20";
            this.textBox20.Size = new System.Drawing.Size(90, 23);
            this.textBox20.TabIndex = 19;
            this.textBox20.Text = "< 98%";
            this.textBox20.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox21
            // 
            this.textBox21.Enabled = false;
            this.textBox21.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox21.Location = new System.Drawing.Point(221, 119);
            this.textBox21.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox21.Name = "textBox21";
            this.textBox21.Size = new System.Drawing.Size(115, 23);
            this.textBox21.TabIndex = 20;
            this.textBox21.Text = "NA";
            this.textBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox22
            // 
            this.textBox22.Enabled = false;
            this.textBox22.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox22.Location = new System.Drawing.Point(347, 119);
            this.textBox22.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox22.Name = "textBox22";
            this.textBox22.Size = new System.Drawing.Size(110, 23);
            this.textBox22.TabIndex = 21;
            this.textBox22.Text = "98%";
            this.textBox22.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox23
            // 
            this.textBox23.Enabled = false;
            this.textBox23.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox23.Location = new System.Drawing.Point(469, 119);
            this.textBox23.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox23.Name = "textBox23";
            this.textBox23.Size = new System.Drawing.Size(121, 23);
            this.textBox23.TabIndex = 22;
            this.textBox23.Text = "98.1% - 99.9%";
            this.textBox23.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox24
            // 
            this.textBox24.Enabled = false;
            this.textBox24.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox24.Location = new System.Drawing.Point(601, 119);
            this.textBox24.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox24.Name = "textBox24";
            this.textBox24.Size = new System.Drawing.Size(102, 23);
            this.textBox24.TabIndex = 23;
            this.textBox24.Text = "100%";
            this.textBox24.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox25
            // 
            this.textBox25.Enabled = false;
            this.textBox25.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox25.Location = new System.Drawing.Point(121, 157);
            this.textBox25.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox25.Name = "textBox25";
            this.textBox25.Size = new System.Drawing.Size(90, 23);
            this.textBox25.TabIndex = 24;
            this.textBox25.Text = "< 80%";
            this.textBox25.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox26
            // 
            this.textBox26.Enabled = false;
            this.textBox26.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox26.Location = new System.Drawing.Point(221, 157);
            this.textBox26.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox26.Name = "textBox26";
            this.textBox26.Size = new System.Drawing.Size(115, 23);
            this.textBox26.TabIndex = 25;
            this.textBox26.Text = "80% - 84%";
            this.textBox26.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox27
            // 
            this.textBox27.Enabled = false;
            this.textBox27.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox27.Location = new System.Drawing.Point(347, 157);
            this.textBox27.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox27.Name = "textBox27";
            this.textBox27.Size = new System.Drawing.Size(110, 23);
            this.textBox27.TabIndex = 26;
            this.textBox27.Text = "85%";
            this.textBox27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox28
            // 
            this.textBox28.Enabled = false;
            this.textBox28.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox28.Location = new System.Drawing.Point(469, 157);
            this.textBox28.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox28.Name = "textBox28";
            this.textBox28.Size = new System.Drawing.Size(121, 23);
            this.textBox28.TabIndex = 27;
            this.textBox28.Text = "86% - 99%";
            this.textBox28.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox29
            // 
            this.textBox29.Enabled = false;
            this.textBox29.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox29.Location = new System.Drawing.Point(601, 157);
            this.textBox29.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox29.Name = "textBox29";
            this.textBox29.Size = new System.Drawing.Size(102, 23);
            this.textBox29.TabIndex = 28;
            this.textBox29.Text = "100%";
            this.textBox29.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1066, 302);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Select Year";
            // 
            // year
            // 
            this.year.CustomFormat = " ";
            this.year.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.year.Location = new System.Drawing.Point(1190, 302);
            this.year.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.year.Name = "year";
            this.year.Size = new System.Drawing.Size(200, 26);
            this.year.TabIndex = 8;
            this.year.ValueChanged += new System.EventHandler(this.year_ValueChanged);
            this.year.KeyDown += new System.Windows.Forms.KeyEventHandler(this.year_KeyDown);
            // 
            // workflowandescalationerrors
            // 
            this.workflowandescalationerrors.Location = new System.Drawing.Point(773, 12);
            this.workflowandescalationerrors.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.workflowandescalationerrors.Name = "workflowandescalationerrors";
            this.workflowandescalationerrors.Size = new System.Drawing.Size(254, 36);
            this.workflowandescalationerrors.TabIndex = 9;
            this.workflowandescalationerrors.Text = "Workflow and Escalation Errors";
            this.workflowandescalationerrors.UseVisualStyleBackColor = true;
            this.workflowandescalationerrors.Click += new System.EventHandler(this.button1_Click);
            // 
            // accesslevel
            // 
            this.accesslevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.accesslevel.FormattingEnabled = true;
            this.accesslevel.Location = new System.Drawing.Point(1464, 81);
            this.accesslevel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.accesslevel.Name = "accesslevel";
            this.accesslevel.Size = new System.Drawing.Size(178, 28);
            this.accesslevel.TabIndex = 10;
            // 
            // updatekpi
            // 
            this.updatekpi.Location = new System.Drawing.Point(1033, 12);
            this.updatekpi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.updatekpi.Name = "updatekpi";
            this.updatekpi.Size = new System.Drawing.Size(138, 36);
            this.updatekpi.TabIndex = 11;
            this.updatekpi.Text = "Update KPIs";
            this.updatekpi.UseVisualStyleBackColor = true;
            this.updatekpi.Click += new System.EventHandler(this.updatekpi_Click);
            // 
            // audittool
            // 
            this.audittool.Location = new System.Drawing.Point(1177, 12);
            this.audittool.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.audittool.Name = "audittool";
            this.audittool.Size = new System.Drawing.Size(138, 36);
            this.audittool.TabIndex = 12;
            this.audittool.Text = "Audit Tool";
            this.audittool.UseVisualStyleBackColor = true;
            this.audittool.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // accesslevel_2
            // 
            this.accesslevel_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.accesslevel_2.FormattingEnabled = true;
            this.accesslevel_2.Location = new System.Drawing.Point(1464, 116);
            this.accesslevel_2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.accesslevel_2.Name = "accesslevel_2";
            this.accesslevel_2.Size = new System.Drawing.Size(178, 28);
            this.accesslevel_2.TabIndex = 13;
            // 
            // managerfeedback
            // 
            this.managerfeedback.Location = new System.Drawing.Point(1319, 12);
            this.managerfeedback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.managerfeedback.Name = "managerfeedback";
            this.managerfeedback.Size = new System.Drawing.Size(192, 36);
            this.managerfeedback.TabIndex = 14;
            this.managerfeedback.Text = "Manager Feedback";
            this.managerfeedback.UseVisualStyleBackColor = true;
            this.managerfeedback.Click += new System.EventHandler(this.managerfeedback_Click);
            // 
            // finalratings
            // 
            this.finalratings.Location = new System.Drawing.Point(1518, 13);
            this.finalratings.Name = "finalratings";
            this.finalratings.Size = new System.Drawing.Size(124, 35);
            this.finalratings.TabIndex = 15;
            this.finalratings.Text = "Final Ratings";
            this.finalratings.UseVisualStyleBackColor = true;
            this.finalratings.Click += new System.EventHandler(this.finalratings_Click);
            // 
            // txtMonth
            // 
            this.txtMonth.DataPropertyName = "Month";
            this.txtMonth.HeaderText = "Month";
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.ReadOnly = true;
            // 
            // txtEmpID
            // 
            this.txtEmpID.DataPropertyName = "EmpID";
            this.txtEmpID.HeaderText = "EmpID";
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.ReadOnly = true;
            // 
            // txtAssociate_Name
            // 
            this.txtAssociate_Name.DataPropertyName = "Associate Name";
            this.txtAssociate_Name.HeaderText = "Associate Name";
            this.txtAssociate_Name.Name = "txtAssociate_Name";
            this.txtAssociate_Name.ReadOnly = true;
            this.txtAssociate_Name.Width = 120;
            // 
            // txtOverall_Utilization
            // 
            this.txtOverall_Utilization.DataPropertyName = "Utilization%";
            this.txtOverall_Utilization.HeaderText = "Utilization%";
            this.txtOverall_Utilization.Name = "txtOverall_Utilization";
            this.txtOverall_Utilization.ReadOnly = true;
            // 
            // txtProductivity
            // 
            this.txtProductivity.DataPropertyName = "Productivity%";
            this.txtProductivity.HeaderText = "Productivity%";
            this.txtProductivity.Name = "txtProductivity";
            this.txtProductivity.ReadOnly = true;
            // 
            // txtPKT
            // 
            this.txtPKT.DataPropertyName = "PKT%";
            this.txtPKT.HeaderText = "PKT%";
            this.txtPKT.Name = "txtPKT";
            this.txtPKT.ReadOnly = true;
            // 
            // txtBreaches
            // 
            this.txtBreaches.DataPropertyName = "Breaches";
            this.txtBreaches.HeaderText = "Breaches";
            this.txtBreaches.Name = "txtBreaches";
            this.txtBreaches.ReadOnly = true;
            // 
            // txtQuality
            // 
            this.txtQuality.DataPropertyName = "Quality%";
            this.txtQuality.HeaderText = "Quality%";
            this.txtQuality.Name = "txtQuality";
            this.txtQuality.ReadOnly = true;
            // 
            // txtEscalations
            // 
            this.txtEscalations.DataPropertyName = "Escalations";
            this.txtEscalations.HeaderText = "Escalations";
            this.txtEscalations.Name = "txtEscalations";
            this.txtEscalations.ReadOnly = true;
            // 
            // txtOverProcessed
            // 
            this.txtOverProcessed.DataPropertyName = "OverProcessed#";
            this.txtOverProcessed.HeaderText = "OverProcessed#";
            this.txtOverProcessed.Name = "txtOverProcessed";
            this.txtOverProcessed.ReadOnly = true;
            this.txtOverProcessed.ToolTipText = resources.GetString("txtOverProcessed.ToolTipText");
            // 
            // txtOpenItems
            // 
            this.txtOpenItems.DataPropertyName = "OpenItems#";
            this.txtOpenItems.HeaderText = "OpenItems#";
            this.txtOpenItems.Name = "txtOpenItems";
            this.txtOpenItems.ReadOnly = true;
            this.txtOpenItems.ToolTipText = "Adhere to the case closure process (including chaser, termination without excepti" +
    "on for 60 days). Periodic Check Governance Report shared LMs on a weekly basis";
            // 
            // txtTimeTracker_Discrepancies
            // 
            this.txtTimeTracker_Discrepancies.DataPropertyName = "TimeTracker_Discrepancies#";
            this.txtTimeTracker_Discrepancies.HeaderText = "TimeTracker_Discrepancies#";
            this.txtTimeTracker_Discrepancies.Name = "txtTimeTracker_Discrepancies";
            this.txtTimeTracker_Discrepancies.ReadOnly = true;
            this.txtTimeTracker_Discrepancies.ToolTipText = "Accurate and Real Time updation of data on Time sheet (basis AOM AHT report). Fee" +
    "dback shared by the LMs on emails";
            this.txtTimeTracker_Discrepancies.Width = 150;
            // 
            // txtIdeasImplemented
            // 
            this.txtIdeasImplemented.DataPropertyName = "IdeasImplemented#";
            this.txtIdeasImplemented.HeaderText = "IdeasImplemented#";
            this.txtIdeasImplemented.Name = "txtIdeasImplemented";
            this.txtIdeasImplemented.ReadOnly = true;
            this.txtIdeasImplemented.ToolTipText = "Idea for innovation to be submitted and implemented towards process improvement/a" +
    "utomation";
            this.txtIdeasImplemented.Width = 120;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.finalratings);
            this.Controls.Add(this.managerfeedback);
            this.Controls.Add(this.accesslevel_2);
            this.Controls.Add(this.audittool);
            this.Controls.Add(this.updatekpi);
            this.Controls.Add(this.accesslevel);
            this.Controls.Add(this.workflowandescalationerrors);
            this.Controls.Add(this.year);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.reportingmanagername);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.associatename);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "KPI Score Card";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox associatename;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox reportingmanagername;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox notmet;
        private System.Windows.Forms.TextBox partiallymet;
        private System.Windows.Forms.TextBox met;
        private System.Windows.Forms.TextBox exceeds;
        private System.Windows.Forms.TextBox farexceeds;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox textBox11;
        private System.Windows.Forms.TextBox textBox12;
        private System.Windows.Forms.TextBox textBox13;
        private System.Windows.Forms.TextBox textBox14;
        private System.Windows.Forms.TextBox textBox15;
        private System.Windows.Forms.TextBox textBox16;
        private System.Windows.Forms.TextBox textBox17;
        private System.Windows.Forms.TextBox textBox18;
        private System.Windows.Forms.TextBox textBox19;
        private System.Windows.Forms.TextBox textBox20;
        private System.Windows.Forms.TextBox textBox21;
        private System.Windows.Forms.TextBox textBox22;
        private System.Windows.Forms.TextBox textBox23;
        private System.Windows.Forms.TextBox textBox24;
        private System.Windows.Forms.TextBox textBox25;
        private System.Windows.Forms.TextBox textBox26;
        private System.Windows.Forms.TextBox textBox27;
        private System.Windows.Forms.TextBox textBox28;
        private System.Windows.Forms.TextBox textBox29;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker year;
        private System.Windows.Forms.Button workflowandescalationerrors;
        private System.Windows.Forms.ComboBox accesslevel;
        private System.Windows.Forms.Button updatekpi;
        private System.Windows.Forms.Button audittool;
        private System.Windows.Forms.ComboBox accesslevel_2;
        private System.Windows.Forms.Button managerfeedback;
        private System.Windows.Forms.Button finalratings;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtEmpID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAssociate_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOverall_Utilization;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtProductivity;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtPKT;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtBreaches;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQuality;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtEscalations;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOverProcessed;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOpenItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtTimeTracker_Discrepancies;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtIdeasImplemented;
    }
}

