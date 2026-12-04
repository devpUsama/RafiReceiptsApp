namespace RafiReceiptsApp
{
    partial class HistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoryForm));
            dataGridHistory = new DataGridView();
            panelHistory = new Panel();
            labelHistory = new Label();
            labelHistoryPatient = new Label();
            grpTodaySummary = new GroupBox();
            lblXRaySummary = new Label();
            this.lblCTScanSummary = new Label();
            lblDrAyeshaSummary = new Label();
            lblDrMinahilSummary = new Label();
            lblDrZuhaibSummary = new Label();
            lblDrTehreemSummary = new Label();
            lblDrFizzaSummary = new Label();
            btnPrintDaily = new Button();
            lblOthersSummary = new Label();
            lblDrJawadSummary = new Label();
            lblDrHammadSummary = new Label();
            lblDrZainSummary = new Label();
            lblTodayTotal = new Label();
            lblEcgSummary = new Label();
            lblUsgSummary = new Label();
            lblOpdSummary = new Label();
            grpMonthSummary = new GroupBox();
            lblXRaySummaryMonth = new Label();
            this.lblCTScanSummaryMonth = new Label();
            lblDrAyeshaSummaryMonth = new Label();
            lblDrMinahilSummaryMonth = new Label();
            lblDrZuhaibSummaryMonth = new Label();
            lblDrTehreemSummaryMonth = new Label();
            lblDrFizzaSummaryMonth = new Label();
            lblOthersSummaryMonth = new Label();
            lblDrJawadSummaryMonth = new Label();
            lblDrHammadSummaryMonth = new Label();
            lblDrZainSummaryMonth = new Label();
            lblEcgSummaryMonth = new Label();
            lblUsgSummaryMonth = new Label();
            lblOpdSummaryMonth = new Label();
            btnPrintMonthly = new Button();
            lblMonthTotal = new Label();
            btnCancel = new Button();
            btnReprint = new Button();
            gbIndividualRecords = new GroupBox();
            btnDailyXRay = new Button();
            btnDailyCTScan = new Button();
            btnDailyDrAyesha = new Button();
            btnDailyDrMinahil = new Button();
            btnDailyDrZuhaib = new Button();
            btnDailyDrTehreem = new Button();
            btnDailyOther = new Button();
            btnDailyDrJawad = new Button();
            btnDailyDrHammad = new Button();
            btnDailyDrFizza = new Button();
            btnDailyDrZain = new Button();
            btnDailyUSG = new Button();
            btnDailyECG = new Button();
            btnDailyOPD = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridHistory).BeginInit();
            panelHistory.SuspendLayout();
            grpTodaySummary.SuspendLayout();
            grpMonthSummary.SuspendLayout();
            gbIndividualRecords.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridHistory
            // 
            dataGridHistory.BackgroundColor = SystemColors.Control;
            dataGridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridHistory.Location = new Point(26, 725);
            dataGridHistory.Name = "dataGridHistory";
            dataGridHistory.RowHeadersWidth = 51;
            dataGridHistory.Size = new Size(1203, 203);
            dataGridHistory.TabIndex = 0;
            dataGridHistory.CellDoubleClick += dataGridHistory_CellDoubleClick;
            // 
            // panelHistory
            // 
            panelHistory.BackColor = Color.FromArgb(91, 42, 134);
            panelHistory.Controls.Add(labelHistory);
            panelHistory.Dock = DockStyle.Top;
            panelHistory.Location = new Point(0, 0);
            panelHistory.Name = "panelHistory";
            panelHistory.Size = new Size(1541, 75);
            panelHistory.TabIndex = 1;
            // 
            // labelHistory
            // 
            labelHistory.Anchor = AnchorStyles.Top;
            labelHistory.AutoSize = true;
            labelHistory.Font = new Font("Microsoft Sans Serif", 22.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHistory.ForeColor = SystemColors.ButtonHighlight;
            labelHistory.Location = new Point(672, 9);
            labelHistory.Name = "labelHistory";
            labelHistory.Size = new Size(165, 42);
            labelHistory.TabIndex = 1;
            labelHistory.Text = "Records";
            // 
            // labelHistoryPatient
            // 
            labelHistoryPatient.AutoSize = true;
            labelHistoryPatient.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHistoryPatient.ForeColor = Color.FromArgb(91, 42, 134);
            labelHistoryPatient.Location = new Point(59, 95);
            labelHistoryPatient.Name = "labelHistoryPatient";
            labelHistoryPatient.Size = new Size(176, 20);
            labelHistoryPatient.TabIndex = 6;
            labelHistoryPatient.Text = "Records of Patients";
            // 
            // grpTodaySummary
            // 
            grpTodaySummary.Controls.Add(lblXRaySummary);
            grpTodaySummary.Controls.Add(this.lblCTScanSummary);
            grpTodaySummary.Controls.Add(lblDrAyeshaSummary);
            grpTodaySummary.Controls.Add(lblDrMinahilSummary);
            grpTodaySummary.Controls.Add(lblDrZuhaibSummary);
            grpTodaySummary.Controls.Add(lblDrTehreemSummary);
            grpTodaySummary.Controls.Add(lblDrFizzaSummary);
            grpTodaySummary.Controls.Add(btnPrintDaily);
            grpTodaySummary.Controls.Add(lblOthersSummary);
            grpTodaySummary.Controls.Add(lblDrJawadSummary);
            grpTodaySummary.Controls.Add(lblDrHammadSummary);
            grpTodaySummary.Controls.Add(lblDrZainSummary);
            grpTodaySummary.Controls.Add(lblTodayTotal);
            grpTodaySummary.Controls.Add(lblEcgSummary);
            grpTodaySummary.Controls.Add(lblUsgSummary);
            grpTodaySummary.Controls.Add(lblOpdSummary);
            grpTodaySummary.Location = new Point(59, 127);
            grpTodaySummary.Name = "grpTodaySummary";
            grpTodaySummary.Size = new Size(552, 381);
            grpTodaySummary.TabIndex = 7;
            grpTodaySummary.TabStop = false;
            grpTodaySummary.Text = "Today's Summary";
            // 
            // lblXRaySummary
            // 
            lblXRaySummary.AutoSize = true;
            lblXRaySummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblXRaySummary.Location = new Point(42, 105);
            lblXRaySummary.Name = "lblXRaySummary";
            lblXRaySummary.Size = new Size(124, 18);
            lblXRaySummary.TabIndex = 34;
            lblXRaySummary.Text = "XRay Summary";
            // 
            // lblCTScanSummary
            // 
            this.lblCTScanSummary.AutoSize = true;
            this.lblCTScanSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.lblCTScanSummary.Location = new Point(42, 82);
            this.lblCTScanSummary.Name = "lblCTScanSummary";
            this.lblCTScanSummary.Size = new Size(144, 18);
            this.lblCTScanSummary.TabIndex = 33;
            this.lblCTScanSummary.Text = "CTScan Summary";
            // 
            // lblDrAyeshaSummary
            // 
            lblDrAyeshaSummary.AutoSize = true;
            lblDrAyeshaSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrAyeshaSummary.Location = new Point(41, 274);
            lblDrAyeshaSummary.Name = "lblDrAyeshaSummary";
            lblDrAyeshaSummary.Size = new Size(161, 18);
            lblDrAyeshaSummary.TabIndex = 32;
            lblDrAyeshaSummary.Text = "Dr Ayesha Summary";
            // 
            // lblDrMinahilSummary
            // 
            lblDrMinahilSummary.AutoSize = true;
            lblDrMinahilSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrMinahilSummary.Location = new Point(42, 250);
            lblDrMinahilSummary.Name = "lblDrMinahilSummary";
            lblDrMinahilSummary.Size = new Size(160, 18);
            lblDrMinahilSummary.TabIndex = 31;
            lblDrMinahilSummary.Text = "Dr Minahil Summary";
            // 
            // lblDrZuhaibSummary
            // 
            lblDrZuhaibSummary.AutoSize = true;
            lblDrZuhaibSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrZuhaibSummary.Location = new Point(42, 227);
            lblDrZuhaibSummary.Name = "lblDrZuhaibSummary";
            lblDrZuhaibSummary.Size = new Size(157, 18);
            lblDrZuhaibSummary.TabIndex = 30;
            lblDrZuhaibSummary.Text = "Dr Zuhaib Summary";
            // 
            // lblDrTehreemSummary
            // 
            lblDrTehreemSummary.AutoSize = true;
            lblDrTehreemSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrTehreemSummary.Location = new Point(42, 208);
            lblDrTehreemSummary.Name = "lblDrTehreemSummary";
            lblDrTehreemSummary.Size = new Size(173, 18);
            lblDrTehreemSummary.TabIndex = 29;
            lblDrTehreemSummary.Text = "Dr Tehreem Summary";
            // 
            // lblDrFizzaSummary
            // 
            lblDrFizzaSummary.AutoSize = true;
            lblDrFizzaSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrFizzaSummary.Location = new Point(42, 146);
            lblDrFizzaSummary.Name = "lblDrFizzaSummary";
            lblDrFizzaSummary.Size = new Size(148, 18);
            lblDrFizzaSummary.TabIndex = 28;
            lblDrFizzaSummary.Text = "Dr Fizza Summary";
            // 
            // btnPrintDaily
            // 
            btnPrintDaily.BackColor = Color.WhiteSmoke;
            btnPrintDaily.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnPrintDaily.FlatAppearance.BorderSize = 2;
            btnPrintDaily.FlatStyle = FlatStyle.Flat;
            btnPrintDaily.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintDaily.ForeColor = Color.FromArgb(91, 42, 134);
            btnPrintDaily.Location = new Point(399, 342);
            btnPrintDaily.Name = "btnPrintDaily";
            btnPrintDaily.Size = new Size(149, 36);
            btnPrintDaily.TabIndex = 27;
            btnPrintDaily.Text = "Print Today's";
            btnPrintDaily.UseVisualStyleBackColor = false;
            btnPrintDaily.Click += btnPrintDaily_Click;
            // 
            // lblOthersSummary
            // 
            lblOthersSummary.AutoSize = true;
            lblOthersSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblOthersSummary.Location = new Point(42, 295);
            lblOthersSummary.Name = "lblOthersSummary";
            lblOthersSummary.Size = new Size(116, 18);
            lblOthersSummary.TabIndex = 26;
            lblOthersSummary.Text = "Other Doctors";
            // 
            // lblDrJawadSummary
            // 
            lblDrJawadSummary.AutoSize = true;
            lblDrJawadSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrJawadSummary.Location = new Point(42, 187);
            lblDrJawadSummary.Name = "lblDrJawadSummary";
            lblDrJawadSummary.Size = new Size(155, 18);
            lblDrJawadSummary.TabIndex = 25;
            lblDrJawadSummary.Text = "Dr Jawad Summary";
            // 
            // lblDrHammadSummary
            // 
            lblDrHammadSummary.AutoSize = true;
            lblDrHammadSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrHammadSummary.Location = new Point(42, 166);
            lblDrHammadSummary.Name = "lblDrHammadSummary";
            lblDrHammadSummary.Size = new Size(174, 18);
            lblDrHammadSummary.TabIndex = 24;
            lblDrHammadSummary.Text = "Dr Hammad Summary";
            // 
            // lblDrZainSummary
            // 
            lblDrZainSummary.AutoSize = true;
            lblDrZainSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrZainSummary.Location = new Point(42, 125);
            lblDrZainSummary.Name = "lblDrZainSummary";
            lblDrZainSummary.Size = new Size(139, 18);
            lblDrZainSummary.TabIndex = 23;
            lblDrZainSummary.Text = "Dr Zain Summary";
            // 
            // lblTodayTotal
            // 
            lblTodayTotal.AutoSize = true;
            lblTodayTotal.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblTodayTotal.ForeColor = Color.Red;
            lblTodayTotal.Location = new Point(42, 318);
            lblTodayTotal.Name = "lblTodayTotal";
            lblTodayTotal.Size = new Size(112, 18);
            lblTodayTotal.TabIndex = 22;
            lblTodayTotal.Text = "Overall Today";
            // 
            // lblEcgSummary
            // 
            lblEcgSummary.AutoSize = true;
            lblEcgSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblEcgSummary.Location = new Point(42, 42);
            lblEcgSummary.Name = "lblEcgSummary";
            lblEcgSummary.Size = new Size(120, 18);
            lblEcgSummary.TabIndex = 21;
            lblEcgSummary.Text = "ECG Summary";
            // 
            // lblUsgSummary
            // 
            lblUsgSummary.AutoSize = true;
            lblUsgSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblUsgSummary.Location = new Point(42, 62);
            lblUsgSummary.Name = "lblUsgSummary";
            lblUsgSummary.Size = new Size(120, 18);
            lblUsgSummary.TabIndex = 20;
            lblUsgSummary.Text = "USG Summary";
            // 
            // lblOpdSummary
            // 
            lblOpdSummary.AutoSize = true;
            lblOpdSummary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblOpdSummary.Location = new Point(42, 23);
            lblOpdSummary.Name = "lblOpdSummary";
            lblOpdSummary.Size = new Size(120, 18);
            lblOpdSummary.TabIndex = 19;
            lblOpdSummary.Text = "OPD Summary";
            // 
            // grpMonthSummary
            // 
            grpMonthSummary.Controls.Add(lblXRaySummaryMonth);
            grpMonthSummary.Controls.Add(this.lblCTScanSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrAyeshaSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrMinahilSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrZuhaibSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrTehreemSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrFizzaSummaryMonth);
            grpMonthSummary.Controls.Add(lblOthersSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrJawadSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrHammadSummaryMonth);
            grpMonthSummary.Controls.Add(lblDrZainSummaryMonth);
            grpMonthSummary.Controls.Add(lblEcgSummaryMonth);
            grpMonthSummary.Controls.Add(lblUsgSummaryMonth);
            grpMonthSummary.Controls.Add(lblOpdSummaryMonth);
            grpMonthSummary.Controls.Add(btnPrintMonthly);
            grpMonthSummary.Controls.Add(lblMonthTotal);
            grpMonthSummary.Location = new Point(624, 127);
            grpMonthSummary.Name = "grpMonthSummary";
            grpMonthSummary.Size = new Size(549, 381);
            grpMonthSummary.TabIndex = 8;
            grpMonthSummary.TabStop = false;
            grpMonthSummary.Text = "Monthly Summary";
            // 
            // lblXRaySummaryMonth
            // 
            lblXRaySummaryMonth.AutoSize = true;
            lblXRaySummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblXRaySummaryMonth.Location = new Point(8, 98);
            lblXRaySummaryMonth.Name = "lblXRaySummaryMonth";
            lblXRaySummaryMonth.Size = new Size(124, 18);
            lblXRaySummaryMonth.TabIndex = 44;
            lblXRaySummaryMonth.Text = "XRay Summary";
            // 
            // lblCTScanSummaryMonth
            // 
            this.lblCTScanSummaryMonth.AutoSize = true;
            this.lblCTScanSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.lblCTScanSummaryMonth.Location = new Point(7, 79);
            this.lblCTScanSummaryMonth.Name = "lblCTScanSummaryMonth";
            this.lblCTScanSummaryMonth.Size = new Size(144, 18);
            this.lblCTScanSummaryMonth.TabIndex = 43;
            this.lblCTScanSummaryMonth.Text = "CTScan Summary";
            // 
            // lblDrAyeshaSummaryMonth
            // 
            lblDrAyeshaSummaryMonth.AutoSize = true;
            lblDrAyeshaSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrAyeshaSummaryMonth.Location = new Point(8, 271);
            lblDrAyeshaSummaryMonth.Name = "lblDrAyeshaSummaryMonth";
            lblDrAyeshaSummaryMonth.Size = new Size(161, 18);
            lblDrAyeshaSummaryMonth.TabIndex = 42;
            lblDrAyeshaSummaryMonth.Text = "Dr Ayesha Summary";
            // 
            // lblDrMinahilSummaryMonth
            // 
            lblDrMinahilSummaryMonth.AutoSize = true;
            lblDrMinahilSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrMinahilSummaryMonth.Location = new Point(8, 248);
            lblDrMinahilSummaryMonth.Name = "lblDrMinahilSummaryMonth";
            lblDrMinahilSummaryMonth.Size = new Size(160, 18);
            lblDrMinahilSummaryMonth.TabIndex = 41;
            lblDrMinahilSummaryMonth.Text = "Dr Minahil Summary";
            // 
            // lblDrZuhaibSummaryMonth
            // 
            lblDrZuhaibSummaryMonth.AutoSize = true;
            lblDrZuhaibSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrZuhaibSummaryMonth.Location = new Point(8, 226);
            lblDrZuhaibSummaryMonth.Name = "lblDrZuhaibSummaryMonth";
            lblDrZuhaibSummaryMonth.Size = new Size(157, 18);
            lblDrZuhaibSummaryMonth.TabIndex = 40;
            lblDrZuhaibSummaryMonth.Text = "Dr Zuhaib Summary";
            // 
            // lblDrTehreemSummaryMonth
            // 
            lblDrTehreemSummaryMonth.AutoSize = true;
            lblDrTehreemSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrTehreemSummaryMonth.Location = new Point(8, 203);
            lblDrTehreemSummaryMonth.Name = "lblDrTehreemSummaryMonth";
            lblDrTehreemSummaryMonth.Size = new Size(173, 18);
            lblDrTehreemSummaryMonth.TabIndex = 39;
            lblDrTehreemSummaryMonth.Text = "Dr Tehreem Summary";
            // 
            // lblDrFizzaSummaryMonth
            // 
            lblDrFizzaSummaryMonth.AutoSize = true;
            lblDrFizzaSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrFizzaSummaryMonth.Location = new Point(8, 137);
            lblDrFizzaSummaryMonth.Name = "lblDrFizzaSummaryMonth";
            lblDrFizzaSummaryMonth.Size = new Size(148, 18);
            lblDrFizzaSummaryMonth.TabIndex = 38;
            lblDrFizzaSummaryMonth.Text = "Dr Fizza Summary";
            // 
            // lblOthersSummaryMonth
            // 
            lblOthersSummaryMonth.AutoSize = true;
            lblOthersSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblOthersSummaryMonth.Location = new Point(7, 294);
            lblOthersSummaryMonth.Name = "lblOthersSummaryMonth";
            lblOthersSummaryMonth.Size = new Size(116, 18);
            lblOthersSummaryMonth.TabIndex = 37;
            lblOthersSummaryMonth.Text = "Other Doctors";
            // 
            // lblDrJawadSummaryMonth
            // 
            lblDrJawadSummaryMonth.AutoSize = true;
            lblDrJawadSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrJawadSummaryMonth.Location = new Point(8, 181);
            lblDrJawadSummaryMonth.Name = "lblDrJawadSummaryMonth";
            lblDrJawadSummaryMonth.Size = new Size(155, 18);
            lblDrJawadSummaryMonth.TabIndex = 36;
            lblDrJawadSummaryMonth.Text = "Dr Jawad Summary";
            lblDrJawadSummaryMonth.Click += label5_Click;
            // 
            // lblDrHammadSummaryMonth
            // 
            lblDrHammadSummaryMonth.AutoSize = true;
            lblDrHammadSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrHammadSummaryMonth.Location = new Point(8, 158);
            lblDrHammadSummaryMonth.Name = "lblDrHammadSummaryMonth";
            lblDrHammadSummaryMonth.Size = new Size(174, 18);
            lblDrHammadSummaryMonth.TabIndex = 35;
            lblDrHammadSummaryMonth.Text = "Dr Hammad Summary";
            // 
            // lblDrZainSummaryMonth
            // 
            lblDrZainSummaryMonth.AutoSize = true;
            lblDrZainSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblDrZainSummaryMonth.Location = new Point(8, 117);
            lblDrZainSummaryMonth.Name = "lblDrZainSummaryMonth";
            lblDrZainSummaryMonth.Size = new Size(139, 18);
            lblDrZainSummaryMonth.TabIndex = 34;
            lblDrZainSummaryMonth.Text = "Dr Zain Summary";
            // 
            // lblEcgSummaryMonth
            // 
            lblEcgSummaryMonth.AutoSize = true;
            lblEcgSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblEcgSummaryMonth.Location = new Point(8, 40);
            lblEcgSummaryMonth.Name = "lblEcgSummaryMonth";
            lblEcgSummaryMonth.Size = new Size(120, 18);
            lblEcgSummaryMonth.TabIndex = 33;
            lblEcgSummaryMonth.Text = "ECG Summary";
            // 
            // lblUsgSummaryMonth
            // 
            lblUsgSummaryMonth.AutoSize = true;
            lblUsgSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblUsgSummaryMonth.Location = new Point(8, 59);
            lblUsgSummaryMonth.Name = "lblUsgSummaryMonth";
            lblUsgSummaryMonth.Size = new Size(120, 18);
            lblUsgSummaryMonth.TabIndex = 32;
            lblUsgSummaryMonth.Text = "USG Summary";
            // 
            // lblOpdSummaryMonth
            // 
            lblOpdSummaryMonth.AutoSize = true;
            lblOpdSummaryMonth.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblOpdSummaryMonth.Location = new Point(8, 21);
            lblOpdSummaryMonth.Name = "lblOpdSummaryMonth";
            lblOpdSummaryMonth.Size = new Size(120, 18);
            lblOpdSummaryMonth.TabIndex = 31;
            lblOpdSummaryMonth.Text = "OPD Summary";
            // 
            // btnPrintMonthly
            // 
            btnPrintMonthly.BackColor = Color.WhiteSmoke;
            btnPrintMonthly.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnPrintMonthly.FlatAppearance.BorderSize = 2;
            btnPrintMonthly.FlatStyle = FlatStyle.Flat;
            btnPrintMonthly.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintMonthly.ForeColor = Color.FromArgb(91, 42, 134);
            btnPrintMonthly.Location = new Point(390, 342);
            btnPrintMonthly.Name = "btnPrintMonthly";
            btnPrintMonthly.Size = new Size(154, 38);
            btnPrintMonthly.TabIndex = 24;
            btnPrintMonthly.Text = "Print Monthly";
            btnPrintMonthly.UseVisualStyleBackColor = false;
            btnPrintMonthly.Click += btnPrintMonthly_Click;
            // 
            // lblMonthTotal
            // 
            lblMonthTotal.AutoSize = true;
            lblMonthTotal.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblMonthTotal.ForeColor = Color.Red;
            lblMonthTotal.Location = new Point(7, 316);
            lblMonthTotal.Name = "lblMonthTotal";
            lblMonthTotal.Size = new Size(303, 18);
            lblMonthTotal.TabIndex = 23;
            lblMonthTotal.Text = "This Month’s Total Tokens and Amount";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.WhiteSmoke;
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(91, 42, 134);
            btnCancel.Location = new Point(1078, 949);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 51);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel [Esc]";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnReprint
            // 
            btnReprint.BackColor = Color.FromArgb(91, 42, 134);
            btnReprint.FlatStyle = FlatStyle.Flat;
            btnReprint.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReprint.ForeColor = SystemColors.ButtonHighlight;
            btnReprint.Location = new Point(909, 949);
            btnReprint.Name = "btnReprint";
            btnReprint.Size = new Size(150, 51);
            btnReprint.TabIndex = 10;
            btnReprint.Text = "Re-Print [F4]";
            btnReprint.UseVisualStyleBackColor = false;
            btnReprint.Click += btnReprint_Click;
            // 
            // gbIndividualRecords
            // 
            gbIndividualRecords.Controls.Add(btnDailyXRay);
            gbIndividualRecords.Controls.Add(btnDailyCTScan);
            gbIndividualRecords.Controls.Add(btnDailyDrAyesha);
            gbIndividualRecords.Controls.Add(btnDailyDrMinahil);
            gbIndividualRecords.Controls.Add(btnDailyDrZuhaib);
            gbIndividualRecords.Controls.Add(btnDailyDrTehreem);
            gbIndividualRecords.Controls.Add(btnDailyOther);
            gbIndividualRecords.Controls.Add(btnDailyDrJawad);
            gbIndividualRecords.Controls.Add(btnDailyDrHammad);
            gbIndividualRecords.Controls.Add(btnDailyDrFizza);
            gbIndividualRecords.Controls.Add(btnDailyDrZain);
            gbIndividualRecords.Controls.Add(btnDailyUSG);
            gbIndividualRecords.Controls.Add(btnDailyECG);
            gbIndividualRecords.Controls.Add(btnDailyOPD);
            gbIndividualRecords.Location = new Point(59, 533);
            gbIndividualRecords.Name = "gbIndividualRecords";
            gbIndividualRecords.Size = new Size(1113, 164);
            gbIndividualRecords.TabIndex = 12;
            gbIndividualRecords.TabStop = false;
            gbIndividualRecords.Text = "Individual Records";
            // 
            // btnDailyXRay
            // 
            btnDailyXRay.BackColor = Color.WhiteSmoke;
            btnDailyXRay.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyXRay.FlatAppearance.BorderSize = 2;
            btnDailyXRay.FlatStyle = FlatStyle.Flat;
            btnDailyXRay.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyXRay.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyXRay.Location = new Point(488, 27);
            btnDailyXRay.Name = "btnDailyXRay";
            btnDailyXRay.Size = new Size(109, 51);
            btnDailyXRay.TabIndex = 41;
            btnDailyXRay.Text = "XRay";
            btnDailyXRay.UseVisualStyleBackColor = false;
            btnDailyXRay.Click += btnDailyXRay_Click;
            // 
            // btnDailyCTScan
            // 
            btnDailyCTScan.BackColor = Color.WhiteSmoke;
            btnDailyCTScan.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyCTScan.FlatAppearance.BorderSize = 2;
            btnDailyCTScan.FlatStyle = FlatStyle.Flat;
            btnDailyCTScan.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyCTScan.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyCTScan.Location = new Point(373, 27);
            btnDailyCTScan.Name = "btnDailyCTScan";
            btnDailyCTScan.Size = new Size(109, 51);
            btnDailyCTScan.TabIndex = 40;
            btnDailyCTScan.Text = "CT Scan";
            btnDailyCTScan.UseVisualStyleBackColor = false;
            btnDailyCTScan.Click += btnDailyCTScan_Click;
            // 
            // btnDailyDrAyesha
            // 
            btnDailyDrAyesha.BackColor = Color.WhiteSmoke;
            btnDailyDrAyesha.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrAyesha.FlatAppearance.BorderSize = 2;
            btnDailyDrAyesha.FlatStyle = FlatStyle.Flat;
            btnDailyDrAyesha.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrAyesha.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrAyesha.Location = new Point(761, 91);
            btnDailyDrAyesha.Name = "btnDailyDrAyesha";
            btnDailyDrAyesha.Size = new Size(150, 51);
            btnDailyDrAyesha.TabIndex = 39;
            btnDailyDrAyesha.Text = "Dr Ayesha";
            btnDailyDrAyesha.UseVisualStyleBackColor = false;
            btnDailyDrAyesha.Click += btnDailyDrAyesha_Click;
            // 
            // btnDailyDrMinahil
            // 
            btnDailyDrMinahil.BackColor = Color.WhiteSmoke;
            btnDailyDrMinahil.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrMinahil.FlatAppearance.BorderSize = 2;
            btnDailyDrMinahil.FlatStyle = FlatStyle.Flat;
            btnDailyDrMinahil.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrMinahil.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrMinahil.Location = new Point(582, 91);
            btnDailyDrMinahil.Name = "btnDailyDrMinahil";
            btnDailyDrMinahil.Size = new Size(150, 51);
            btnDailyDrMinahil.TabIndex = 38;
            btnDailyDrMinahil.Text = "Dr Minahil";
            btnDailyDrMinahil.UseVisualStyleBackColor = false;
            btnDailyDrMinahil.Click += btnDailyDrMinahil_Click;
            // 
            // btnDailyDrZuhaib
            // 
            btnDailyDrZuhaib.BackColor = Color.WhiteSmoke;
            btnDailyDrZuhaib.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrZuhaib.FlatAppearance.BorderSize = 2;
            btnDailyDrZuhaib.FlatStyle = FlatStyle.Flat;
            btnDailyDrZuhaib.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrZuhaib.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrZuhaib.Location = new Point(399, 91);
            btnDailyDrZuhaib.Name = "btnDailyDrZuhaib";
            btnDailyDrZuhaib.Size = new Size(150, 51);
            btnDailyDrZuhaib.TabIndex = 37;
            btnDailyDrZuhaib.Text = "Dr Zuhaib";
            btnDailyDrZuhaib.UseVisualStyleBackColor = false;
            btnDailyDrZuhaib.Click += btnDailyDrZuhaib_Click;
            // 
            // btnDailyDrTehreem
            // 
            btnDailyDrTehreem.BackColor = Color.WhiteSmoke;
            btnDailyDrTehreem.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrTehreem.FlatAppearance.BorderSize = 2;
            btnDailyDrTehreem.FlatStyle = FlatStyle.Flat;
            btnDailyDrTehreem.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrTehreem.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrTehreem.Location = new Point(217, 91);
            btnDailyDrTehreem.Name = "btnDailyDrTehreem";
            btnDailyDrTehreem.Size = new Size(150, 51);
            btnDailyDrTehreem.TabIndex = 36;
            btnDailyDrTehreem.Text = "Dr Tehreem";
            btnDailyDrTehreem.UseVisualStyleBackColor = false;
            btnDailyDrTehreem.Click += btnDailyDrTehreem_Click;
            // 
            // btnDailyOther
            // 
            btnDailyOther.BackColor = Color.WhiteSmoke;
            btnDailyOther.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyOther.FlatAppearance.BorderSize = 2;
            btnDailyOther.FlatStyle = FlatStyle.Flat;
            btnDailyOther.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyOther.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyOther.Location = new Point(943, 91);
            btnDailyOther.Name = "btnDailyOther";
            btnDailyOther.Size = new Size(150, 51);
            btnDailyOther.TabIndex = 35;
            btnDailyOther.Text = "Others";
            btnDailyOther.UseVisualStyleBackColor = false;
            btnDailyOther.Click += btnDailyOther_Click;
            // 
            // btnDailyDrJawad
            // 
            btnDailyDrJawad.BackColor = Color.WhiteSmoke;
            btnDailyDrJawad.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrJawad.FlatAppearance.BorderSize = 2;
            btnDailyDrJawad.FlatStyle = FlatStyle.Flat;
            btnDailyDrJawad.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrJawad.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrJawad.Location = new Point(34, 91);
            btnDailyDrJawad.Name = "btnDailyDrJawad";
            btnDailyDrJawad.Size = new Size(150, 51);
            btnDailyDrJawad.TabIndex = 34;
            btnDailyDrJawad.Text = "Dr Jawad";
            btnDailyDrJawad.UseVisualStyleBackColor = false;
            btnDailyDrJawad.Click += btnDailyDrJawad_Click;
            // 
            // btnDailyDrHammad
            // 
            btnDailyDrHammad.BackColor = Color.WhiteSmoke;
            btnDailyDrHammad.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrHammad.FlatAppearance.BorderSize = 2;
            btnDailyDrHammad.FlatStyle = FlatStyle.Flat;
            btnDailyDrHammad.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrHammad.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrHammad.Location = new Point(943, 27);
            btnDailyDrHammad.Name = "btnDailyDrHammad";
            btnDailyDrHammad.Size = new Size(150, 51);
            btnDailyDrHammad.TabIndex = 33;
            btnDailyDrHammad.Text = "Dr Hammad";
            btnDailyDrHammad.UseVisualStyleBackColor = false;
            btnDailyDrHammad.Click += btnDailyDrHammad_Click;
            // 
            // btnDailyDrFizza
            // 
            btnDailyDrFizza.BackColor = Color.WhiteSmoke;
            btnDailyDrFizza.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrFizza.FlatAppearance.BorderSize = 2;
            btnDailyDrFizza.FlatStyle = FlatStyle.Flat;
            btnDailyDrFizza.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrFizza.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrFizza.Location = new Point(787, 27);
            btnDailyDrFizza.Name = "btnDailyDrFizza";
            btnDailyDrFizza.Size = new Size(150, 51);
            btnDailyDrFizza.TabIndex = 32;
            btnDailyDrFizza.Text = "Dr Fizza";
            btnDailyDrFizza.UseVisualStyleBackColor = false;
            btnDailyDrFizza.Click += btnDailyDrFizza_Click;
            // 
            // btnDailyDrZain
            // 
            btnDailyDrZain.BackColor = Color.WhiteSmoke;
            btnDailyDrZain.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyDrZain.FlatAppearance.BorderSize = 2;
            btnDailyDrZain.FlatStyle = FlatStyle.Flat;
            btnDailyDrZain.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyDrZain.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyDrZain.Location = new Point(631, 26);
            btnDailyDrZain.Name = "btnDailyDrZain";
            btnDailyDrZain.Size = new Size(150, 51);
            btnDailyDrZain.TabIndex = 31;
            btnDailyDrZain.Text = "Dr Zain";
            btnDailyDrZain.UseVisualStyleBackColor = false;
            btnDailyDrZain.Click += btnDailyDrZain_Click;
            // 
            // btnDailyUSG
            // 
            btnDailyUSG.BackColor = Color.WhiteSmoke;
            btnDailyUSG.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyUSG.FlatAppearance.BorderSize = 2;
            btnDailyUSG.FlatStyle = FlatStyle.Flat;
            btnDailyUSG.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyUSG.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyUSG.Location = new Point(258, 27);
            btnDailyUSG.Name = "btnDailyUSG";
            btnDailyUSG.Size = new Size(109, 51);
            btnDailyUSG.TabIndex = 30;
            btnDailyUSG.Text = "USG";
            btnDailyUSG.UseVisualStyleBackColor = false;
            btnDailyUSG.Click += btnDailyUSG_Click;
            // 
            // btnDailyECG
            // 
            btnDailyECG.BackColor = Color.WhiteSmoke;
            btnDailyECG.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyECG.FlatAppearance.BorderSize = 2;
            btnDailyECG.FlatStyle = FlatStyle.Flat;
            btnDailyECG.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyECG.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyECG.Location = new Point(151, 27);
            btnDailyECG.Name = "btnDailyECG";
            btnDailyECG.Size = new Size(101, 51);
            btnDailyECG.TabIndex = 29;
            btnDailyECG.Text = "ECG";
            btnDailyECG.UseVisualStyleBackColor = false;
            btnDailyECG.Click += btnDailyECG_Click;
            // 
            // btnDailyOPD
            // 
            btnDailyOPD.BackColor = Color.WhiteSmoke;
            btnDailyOPD.FlatAppearance.BorderColor = Color.FromArgb(91, 42, 134);
            btnDailyOPD.FlatAppearance.BorderSize = 2;
            btnDailyOPD.FlatStyle = FlatStyle.Flat;
            btnDailyOPD.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDailyOPD.ForeColor = Color.FromArgb(91, 42, 134);
            btnDailyOPD.Location = new Point(34, 27);
            btnDailyOPD.Name = "btnDailyOPD";
            btnDailyOPD.Size = new Size(111, 51);
            btnDailyOPD.TabIndex = 28;
            btnDailyOPD.Text = "OPD";
            btnDailyOPD.UseVisualStyleBackColor = false;
            btnDailyOPD.Click += btnDailyOPD_Click;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1541, 916);
            Controls.Add(gbIndividualRecords);
            Controls.Add(btnCancel);
            Controls.Add(btnReprint);
            Controls.Add(grpMonthSummary);
            Controls.Add(grpTodaySummary);
            Controls.Add(labelHistoryPatient);
            Controls.Add(panelHistory);
            Controls.Add(dataGridHistory);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MaximumSize = new Size(2192, 1424);
            MinimumSize = new Size(820, 752);
            Name = "HistoryForm";
            Text = "Records";
            Load += HistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridHistory).EndInit();
            panelHistory.ResumeLayout(false);
            panelHistory.PerformLayout();
            grpTodaySummary.ResumeLayout(false);
            grpTodaySummary.PerformLayout();
            grpMonthSummary.ResumeLayout(false);
            grpMonthSummary.PerformLayout();
            gbIndividualRecords.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridHistory;
        private Panel panelHistory;
        private Label labelHistory;
        private Label labelHistoryPatient;
        private GroupBox grpTodaySummary;
        private Label lblTodayTotal;
        private Label lblEcgSummary;
        private Label lblUsgSummary;
        private Label lblOpdSummary;
        private GroupBox grpMonthSummary;
        private Label lblMonthTotal;
        private Label lblOthersSummary;
        private Label lblDrJawadSummary;
        private Label lblDrHammadSummary;
        private Label lblDrZainSummary;
        private Button btnPrintDaily;
        private Button btnPrintMonthly;
        private Label lblDrFizzaSummary;
        private Button btnCancel;
        private Button btnReprint;
        private GroupBox gbIndividualRecords;
        private Button btnDailyOther;
        private Button btnDailyDrJawad;
        private Button btnDailyDrHammad;
        private Button btnDailyDrFizza;
        private Button btnDailyDrZain;
        private Button btnDailyUSG;
        private Button btnDailyECG;
        private Button btnDailyOPD;
        private Label lblDrZuhaibSummary;
        private Label lblDrTehreemSummary;
        private Button btnDailyDrZuhaib;
        private Button btnDailyDrTehreem;
        private Label lblDrZuhaibSummaryMonth;
        private Label lblDrTehreemSummaryMonth;
        private Label lblDrFizzaSummaryMonth;
        private Label lblOthersSummaryMonth;
        private Label lblDrJawadSummaryMonth;
        private Label lblDrHammadSummaryMonth;
        private Label lblDrZainSummaryMonth;
        private Label lblEcgSummaryMonth;
        private Label lblUsgSummaryMonth;
        private Label lblOpdSummaryMonth;
        private Label lblDrMinahilSummary;
        private Label lblDrMinahilSummaryMonth;
        private Button btnDailyDrMinahil;
        private Label lblDrAyeshaSummary;
        private Label lblDrAyeshaSummaryMonth;
        private Button btnDailyDrAyesha;
        private Label label4;
        private Label label3;
        private Label lblXRaySummaryMonth;
        private Label lblCTScanSummaryMonth;
        private Label label1;
        private Button btnDailyXRay;
        private Button btnDailyCTScan;
        private Label lblXRaySummary;
        private Label lblCTScanSummary;
    }
}