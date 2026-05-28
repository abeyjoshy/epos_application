namespace EPOS_Appilication
{
    partial class SearchForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchForm));
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.SearchGroupBox = new System.Windows.Forms.GroupBox();
            this.CompanyLogoPictureBox = new System.Windows.Forms.PictureBox();
            this.CloseButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.SearchButton = new System.Windows.Forms.Button();
            this.EnterDateLabel = new System.Windows.Forms.Label();
            this.EnterTransactionLabel = new System.Windows.Forms.Label();
            this.SearchByDateRadioButton = new System.Windows.Forms.RadioButton();
            this.SearchByTransactionNumberRadioButton = new System.Windows.Forms.RadioButton();
            this.SearchTextBox = new System.Windows.Forms.TextBox();
            this.SearchResultListBox = new System.Windows.Forms.ListBox();
            this.TransactionNumbersResultLabel = new System.Windows.Forms.Label();
            this.SearchResultGroupBox = new System.Windows.Forms.GroupBox();
            this.CodeLabel = new System.Windows.Forms.Label();
            this.UnitPriceLabel = new System.Windows.Forms.Label();
            this.TotalPriceLabel = new System.Windows.Forms.Label();
            this.ItemQuantityLabel = new System.Windows.Forms.Label();
            this.ItemSizeLabel = new System.Windows.Forms.Label();
            this.ItemLabel = new System.Windows.Forms.Label();
            this.NumberOfItemsLabel = new System.Windows.Forms.Label();
            this.NumberOfItemsValueLabel = new System.Windows.Forms.Label();
            this.TotalAmountLabel = new System.Windows.Forms.Label();
            this.TotalAmountValueLabel = new System.Windows.Forms.Label();
            this.CustomerContactValueLabel = new System.Windows.Forms.Label();
            this.CustomerContactLabel = new System.Windows.Forms.Label();
            this.CustomerNameValueLabel = new System.Windows.Forms.Label();
            this.CustomerNameLabel = new System.Windows.Forms.Label();
            this.CartDataListBox = new System.Windows.Forms.ListBox();
            this.TimeValueLabel = new System.Windows.Forms.Label();
            this.TimeLabel = new System.Windows.Forms.Label();
            this.DateValueLabel = new System.Windows.Forms.Label();
            this.TransactionNumberValueLabel = new System.Windows.Forms.Label();
            this.TransactionNumberLabel = new System.Windows.Forms.Label();
            this.DateLabel = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SearchGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CompanyLogoPictureBox)).BeginInit();
            this.SearchResultGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // SearchGroupBox
            // 
            this.SearchGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.SearchGroupBox.Controls.Add(this.CompanyLogoPictureBox);
            this.SearchGroupBox.Controls.Add(this.CloseButton);
            this.SearchGroupBox.Controls.Add(this.ClearButton);
            this.SearchGroupBox.Controls.Add(this.SearchButton);
            this.SearchGroupBox.Controls.Add(this.EnterDateLabel);
            this.SearchGroupBox.Controls.Add(this.EnterTransactionLabel);
            this.SearchGroupBox.Controls.Add(this.SearchByDateRadioButton);
            this.SearchGroupBox.Controls.Add(this.SearchByTransactionNumberRadioButton);
            this.SearchGroupBox.Controls.Add(this.SearchTextBox);
            this.SearchGroupBox.Controls.Add(this.SearchResultListBox);
            this.SearchGroupBox.Controls.Add(this.TransactionNumbersResultLabel);
            this.SearchGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchGroupBox.Location = new System.Drawing.Point(12, 12);
            this.SearchGroupBox.Name = "SearchGroupBox";
            this.SearchGroupBox.Size = new System.Drawing.Size(1045, 176);
            this.SearchGroupBox.TabIndex = 155;
            this.SearchGroupBox.TabStop = false;
            this.SearchGroupBox.Text = "Search";
            // 
            // CompanyLogoPictureBox
            // 
            this.CompanyLogoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("CompanyLogoPictureBox.Image")));
            this.CompanyLogoPictureBox.Location = new System.Drawing.Point(653, 33);
            this.CompanyLogoPictureBox.Name = "CompanyLogoPictureBox";
            this.CompanyLogoPictureBox.Size = new System.Drawing.Size(296, 107);
            this.CompanyLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CompanyLogoPictureBox.TabIndex = 111;
            this.CompanyLogoPictureBox.TabStop = false;
            // 
            // CloseButton
            // 
            this.CloseButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.CloseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CloseButton.ForeColor = System.Drawing.SystemColors.Control;
            this.CloseButton.Location = new System.Drawing.Point(329, 130);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(106, 33);
            this.CloseButton.TabIndex = 170;
            this.CloseButton.Text = "&Close";
            this.toolTip1.SetToolTip(this.CloseButton, "Close the search form");
            this.CloseButton.UseVisualStyleBackColor = false;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ClearButton.Location = new System.Drawing.Point(179, 130);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(106, 33);
            this.ClearButton.TabIndex = 122;
            this.ClearButton.Text = "Clea&r";
            this.toolTip1.SetToolTip(this.ClearButton, "Clear the search content fro new entry");
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.SearchButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.ForeColor = System.Drawing.SystemColors.Control;
            this.SearchButton.Location = new System.Drawing.Point(28, 130);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(106, 33);
            this.SearchButton.TabIndex = 121;
            this.SearchButton.Text = "&Search";
            this.toolTip1.SetToolTip(this.SearchButton, "Start Search Content in the Transaction File");
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // EnterDateLabel
            // 
            this.EnterDateLabel.AutoSize = true;
            this.EnterDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnterDateLabel.Location = new System.Drawing.Point(25, 33);
            this.EnterDateLabel.Name = "EnterDateLabel";
            this.EnterDateLabel.Size = new System.Drawing.Size(211, 20);
            this.EnterDateLabel.TabIndex = 116;
            this.EnterDateLabel.Text = "Enter Date (DD/MM/YYYY)";
            // 
            // EnterTransactionLabel
            // 
            this.EnterTransactionLabel.AutoSize = true;
            this.EnterTransactionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnterTransactionLabel.Location = new System.Drawing.Point(25, 33);
            this.EnterTransactionLabel.Name = "EnterTransactionLabel";
            this.EnterTransactionLabel.Size = new System.Drawing.Size(206, 20);
            this.EnterTransactionLabel.TabIndex = 117;
            this.EnterTransactionLabel.Text = "Enter Transcation Number";
            // 
            // SearchByDateRadioButton
            // 
            this.SearchByDateRadioButton.AutoSize = true;
            this.SearchByDateRadioButton.BackColor = System.Drawing.Color.Gainsboro;
            this.SearchByDateRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchByDateRadioButton.Location = new System.Drawing.Point(283, 63);
            this.SearchByDateRadioButton.Name = "SearchByDateRadioButton";
            this.SearchByDateRadioButton.Size = new System.Drawing.Size(146, 24);
            this.SearchByDateRadioButton.TabIndex = 120;
            this.SearchByDateRadioButton.TabStop = true;
            this.SearchByDateRadioButton.Text = "Search by Date";
            this.SearchByDateRadioButton.UseVisualStyleBackColor = false;
            this.SearchByDateRadioButton.CheckedChanged += new System.EventHandler(this.SearchByDateRadioButton_CheckedChanged);
            // 
            // SearchByTransactionNumberRadioButton
            // 
            this.SearchByTransactionNumberRadioButton.AutoSize = true;
            this.SearchByTransactionNumberRadioButton.BackColor = System.Drawing.Color.Gainsboro;
            this.SearchByTransactionNumberRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchByTransactionNumberRadioButton.Location = new System.Drawing.Point(283, 33);
            this.SearchByTransactionNumberRadioButton.Name = "SearchByTransactionNumberRadioButton";
            this.SearchByTransactionNumberRadioButton.Size = new System.Drawing.Size(262, 24);
            this.SearchByTransactionNumberRadioButton.TabIndex = 119;
            this.SearchByTransactionNumberRadioButton.TabStop = true;
            this.SearchByTransactionNumberRadioButton.Text = "Search by Transaction Number";
            this.SearchByTransactionNumberRadioButton.UseVisualStyleBackColor = false;
            this.SearchByTransactionNumberRadioButton.CheckedChanged += new System.EventHandler(this.SearchByTransactionNumberRadioButton_CheckedChanged);
            // 
            // SearchTextBox
            // 
            this.SearchTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTextBox.Location = new System.Drawing.Point(28, 56);
            this.SearchTextBox.Name = "SearchTextBox";
            this.SearchTextBox.Size = new System.Drawing.Size(233, 27);
            this.SearchTextBox.TabIndex = 118;
            this.SearchTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // SearchResultListBox
            // 
            this.SearchResultListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchResultListBox.FormattingEnabled = true;
            this.SearchResultListBox.ItemHeight = 20;
            this.SearchResultListBox.Location = new System.Drawing.Point(640, 59);
            this.SearchResultListBox.Name = "SearchResultListBox";
            this.SearchResultListBox.Size = new System.Drawing.Size(263, 104);
            this.SearchResultListBox.TabIndex = 125;
            this.SearchResultListBox.SelectedIndexChanged += new System.EventHandler(this.SearchResultListBox_SelectedIndexChanged);
            // 
            // TransactionNumbersResultLabel
            // 
            this.TransactionNumbersResultLabel.AutoSize = true;
            this.TransactionNumbersResultLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionNumbersResultLabel.Location = new System.Drawing.Point(636, 33);
            this.TransactionNumbersResultLabel.Name = "TransactionNumbersResultLabel";
            this.TransactionNumbersResultLabel.Size = new System.Drawing.Size(223, 20);
            this.TransactionNumbersResultLabel.TabIndex = 124;
            this.TransactionNumbersResultLabel.Text = "Transaction Numbers Result";
            // 
            // SearchResultGroupBox
            // 
            this.SearchResultGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.SearchResultGroupBox.Controls.Add(this.CodeLabel);
            this.SearchResultGroupBox.Controls.Add(this.UnitPriceLabel);
            this.SearchResultGroupBox.Controls.Add(this.TotalPriceLabel);
            this.SearchResultGroupBox.Controls.Add(this.ItemQuantityLabel);
            this.SearchResultGroupBox.Controls.Add(this.ItemSizeLabel);
            this.SearchResultGroupBox.Controls.Add(this.ItemLabel);
            this.SearchResultGroupBox.Controls.Add(this.NumberOfItemsLabel);
            this.SearchResultGroupBox.Controls.Add(this.NumberOfItemsValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.TotalAmountLabel);
            this.SearchResultGroupBox.Controls.Add(this.TotalAmountValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.CustomerContactValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.CustomerContactLabel);
            this.SearchResultGroupBox.Controls.Add(this.CustomerNameValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.CustomerNameLabel);
            this.SearchResultGroupBox.Controls.Add(this.CartDataListBox);
            this.SearchResultGroupBox.Controls.Add(this.TimeValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.TimeLabel);
            this.SearchResultGroupBox.Controls.Add(this.DateValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.TransactionNumberValueLabel);
            this.SearchResultGroupBox.Controls.Add(this.TransactionNumberLabel);
            this.SearchResultGroupBox.Controls.Add(this.DateLabel);
            this.SearchResultGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchResultGroupBox.Location = new System.Drawing.Point(12, 194);
            this.SearchResultGroupBox.Name = "SearchResultGroupBox";
            this.SearchResultGroupBox.Size = new System.Drawing.Size(1045, 313);
            this.SearchResultGroupBox.TabIndex = 156;
            this.SearchResultGroupBox.TabStop = false;
            this.SearchResultGroupBox.Text = "Search Result";
            // 
            // CodeLabel
            // 
            this.CodeLabel.AutoSize = true;
            this.CodeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CodeLabel.Location = new System.Drawing.Point(518, 23);
            this.CodeLabel.Name = "CodeLabel";
            this.CodeLabel.Size = new System.Drawing.Size(48, 20);
            this.CodeLabel.TabIndex = 238;
            this.CodeLabel.Text = "Code";
            // 
            // UnitPriceLabel
            // 
            this.UnitPriceLabel.AutoSize = true;
            this.UnitPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UnitPriceLabel.Location = new System.Drawing.Point(698, 23);
            this.UnitPriceLabel.Name = "UnitPriceLabel";
            this.UnitPriceLabel.Size = new System.Drawing.Size(83, 20);
            this.UnitPriceLabel.TabIndex = 237;
            this.UnitPriceLabel.Text = "Unit Price";
            // 
            // TotalPriceLabel
            // 
            this.TotalPriceLabel.AutoSize = true;
            this.TotalPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalPriceLabel.Location = new System.Drawing.Point(921, 23);
            this.TotalPriceLabel.Name = "TotalPriceLabel";
            this.TotalPriceLabel.Size = new System.Drawing.Size(90, 20);
            this.TotalPriceLabel.TabIndex = 236;
            this.TotalPriceLabel.Text = "Total Price";
            // 
            // ItemQuantityLabel
            // 
            this.ItemQuantityLabel.AutoSize = true;
            this.ItemQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemQuantityLabel.Location = new System.Drawing.Point(804, 23);
            this.ItemQuantityLabel.Name = "ItemQuantityLabel";
            this.ItemQuantityLabel.Size = new System.Drawing.Size(71, 20);
            this.ItemQuantityLabel.TabIndex = 235;
            this.ItemQuantityLabel.Text = "Quantity";
            // 
            // ItemSizeLabel
            // 
            this.ItemSizeLabel.AutoSize = true;
            this.ItemSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemSizeLabel.Location = new System.Drawing.Point(611, 23);
            this.ItemSizeLabel.Name = "ItemSizeLabel";
            this.ItemSizeLabel.Size = new System.Drawing.Size(42, 20);
            this.ItemSizeLabel.TabIndex = 234;
            this.ItemSizeLabel.Text = "Size";
            // 
            // ItemLabel
            // 
            this.ItemLabel.AutoSize = true;
            this.ItemLabel.Location = new System.Drawing.Point(411, 23);
            this.ItemLabel.Name = "ItemLabel";
            this.ItemLabel.Size = new System.Drawing.Size(41, 20);
            this.ItemLabel.TabIndex = 233;
            this.ItemLabel.Text = "Item";
            // 
            // NumberOfItemsLabel
            // 
            this.NumberOfItemsLabel.AutoSize = true;
            this.NumberOfItemsLabel.BackColor = System.Drawing.Color.Transparent;
            this.NumberOfItemsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumberOfItemsLabel.Location = new System.Drawing.Point(6, 247);
            this.NumberOfItemsLabel.Name = "NumberOfItemsLabel";
            this.NumberOfItemsLabel.Size = new System.Drawing.Size(148, 20);
            this.NumberOfItemsLabel.TabIndex = 232;
            this.NumberOfItemsLabel.Text = "Number of Items";
            // 
            // NumberOfItemsValueLabel
            // 
            this.NumberOfItemsValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.NumberOfItemsValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumberOfItemsValueLabel.Location = new System.Drawing.Point(231, 245);
            this.NumberOfItemsValueLabel.Name = "NumberOfItemsValueLabel";
            this.NumberOfItemsValueLabel.Size = new System.Drawing.Size(149, 25);
            this.NumberOfItemsValueLabel.TabIndex = 231;
            this.NumberOfItemsValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TotalAmountLabel
            // 
            this.TotalAmountLabel.AutoSize = true;
            this.TotalAmountLabel.BackColor = System.Drawing.Color.Transparent;
            this.TotalAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmountLabel.Location = new System.Drawing.Point(468, 247);
            this.TotalAmountLabel.Name = "TotalAmountLabel";
            this.TotalAmountLabel.Size = new System.Drawing.Size(167, 29);
            this.TotalAmountLabel.TabIndex = 230;
            this.TotalAmountLabel.Text = "Total Amount";
            // 
            // TotalAmountValueLabel
            // 
            this.TotalAmountValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TotalAmountValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmountValueLabel.Location = new System.Drawing.Point(667, 232);
            this.TotalAmountValueLabel.Name = "TotalAmountValueLabel";
            this.TotalAmountValueLabel.Size = new System.Drawing.Size(258, 48);
            this.TotalAmountValueLabel.TabIndex = 229;
            this.TotalAmountValueLabel.Text = "323";
            this.TotalAmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CustomerContactValueLabel
            // 
            this.CustomerContactValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CustomerContactValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CustomerContactValueLabel.Location = new System.Drawing.Point(231, 203);
            this.CustomerContactValueLabel.Name = "CustomerContactValueLabel";
            this.CustomerContactValueLabel.Size = new System.Drawing.Size(149, 25);
            this.CustomerContactValueLabel.TabIndex = 228;
            this.CustomerContactValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CustomerContactLabel
            // 
            this.CustomerContactLabel.AutoSize = true;
            this.CustomerContactLabel.BackColor = System.Drawing.Color.Transparent;
            this.CustomerContactLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CustomerContactLabel.Location = new System.Drawing.Point(6, 205);
            this.CustomerContactLabel.Name = "CustomerContactLabel";
            this.CustomerContactLabel.Size = new System.Drawing.Size(161, 20);
            this.CustomerContactLabel.TabIndex = 227;
            this.CustomerContactLabel.Text = "Customer Contact";
            // 
            // CustomerNameValueLabel
            // 
            this.CustomerNameValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CustomerNameValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CustomerNameValueLabel.Location = new System.Drawing.Point(231, 160);
            this.CustomerNameValueLabel.Name = "CustomerNameValueLabel";
            this.CustomerNameValueLabel.Size = new System.Drawing.Size(149, 25);
            this.CustomerNameValueLabel.TabIndex = 226;
            this.CustomerNameValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CustomerNameLabel
            // 
            this.CustomerNameLabel.AutoSize = true;
            this.CustomerNameLabel.BackColor = System.Drawing.Color.Transparent;
            this.CustomerNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CustomerNameLabel.Location = new System.Drawing.Point(6, 162);
            this.CustomerNameLabel.Name = "CustomerNameLabel";
            this.CustomerNameLabel.Size = new System.Drawing.Size(144, 20);
            this.CustomerNameLabel.TabIndex = 225;
            this.CustomerNameLabel.Text = "Customer Name";
            // 
            // CartDataListBox
            // 
            this.CartDataListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CartDataListBox.FormattingEnabled = true;
            this.CartDataListBox.ItemHeight = 20;
            this.CartDataListBox.Location = new System.Drawing.Point(415, 45);
            this.CartDataListBox.Name = "CartDataListBox";
            this.CartDataListBox.Size = new System.Drawing.Size(624, 184);
            this.CartDataListBox.TabIndex = 224;
            // 
            // TimeValueLabel
            // 
            this.TimeValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TimeValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeValueLabel.Location = new System.Drawing.Point(231, 116);
            this.TimeValueLabel.Name = "TimeValueLabel";
            this.TimeValueLabel.Size = new System.Drawing.Size(149, 25);
            this.TimeValueLabel.TabIndex = 223;
            this.TimeValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TimeLabel
            // 
            this.TimeLabel.AutoSize = true;
            this.TimeLabel.BackColor = System.Drawing.Color.Transparent;
            this.TimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeLabel.Location = new System.Drawing.Point(6, 118);
            this.TimeLabel.Name = "TimeLabel";
            this.TimeLabel.Size = new System.Drawing.Size(50, 20);
            this.TimeLabel.TabIndex = 222;
            this.TimeLabel.Text = "Time";
            // 
            // DateValueLabel
            // 
            this.DateValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DateValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateValueLabel.Location = new System.Drawing.Point(231, 75);
            this.DateValueLabel.Name = "DateValueLabel";
            this.DateValueLabel.Size = new System.Drawing.Size(149, 25);
            this.DateValueLabel.TabIndex = 221;
            this.DateValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TransactionNumberValueLabel
            // 
            this.TransactionNumberValueLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TransactionNumberValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionNumberValueLabel.Location = new System.Drawing.Point(231, 34);
            this.TransactionNumberValueLabel.Name = "TransactionNumberValueLabel";
            this.TransactionNumberValueLabel.Size = new System.Drawing.Size(149, 25);
            this.TransactionNumberValueLabel.TabIndex = 219;
            this.TransactionNumberValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TransactionNumberLabel
            // 
            this.TransactionNumberLabel.AutoSize = true;
            this.TransactionNumberLabel.BackColor = System.Drawing.Color.Transparent;
            this.TransactionNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionNumberLabel.Location = new System.Drawing.Point(6, 34);
            this.TransactionNumberLabel.Name = "TransactionNumberLabel";
            this.TransactionNumberLabel.Size = new System.Drawing.Size(179, 20);
            this.TransactionNumberLabel.TabIndex = 218;
            this.TransactionNumberLabel.Text = "Transaction Number";
            // 
            // DateLabel
            // 
            this.DateLabel.AutoSize = true;
            this.DateLabel.BackColor = System.Drawing.Color.Transparent;
            this.DateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateLabel.Location = new System.Drawing.Point(6, 77);
            this.DateLabel.Name = "DateLabel";
            this.DateLabel.Size = new System.Drawing.Size(49, 20);
            this.DateLabel.TabIndex = 220;
            this.DateLabel.Text = "Date";
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // SearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1069, 523);
            this.Controls.Add(this.SearchResultGroupBox);
            this.Controls.Add(this.SearchGroupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SearchForm";
            this.Text = "Search Transaction";
            this.Load += new System.EventHandler(this.SearchForm_Load);
            this.SearchGroupBox.ResumeLayout(false);
            this.SearchGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CompanyLogoPictureBox)).EndInit();
            this.SearchResultGroupBox.ResumeLayout(false);
            this.SearchResultGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox SearchGroupBox;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Label EnterDateLabel;
        private System.Windows.Forms.Label EnterTransactionLabel;
        private System.Windows.Forms.RadioButton SearchByDateRadioButton;
        private System.Windows.Forms.RadioButton SearchByTransactionNumberRadioButton;
        private System.Windows.Forms.TextBox SearchTextBox;
        private System.Windows.Forms.ListBox SearchResultListBox;
        private System.Windows.Forms.Label TransactionNumbersResultLabel;
        private System.Windows.Forms.PictureBox CompanyLogoPictureBox;
        private System.Windows.Forms.GroupBox SearchResultGroupBox;
        private System.Windows.Forms.Label TotalAmountLabel;
        private System.Windows.Forms.Label TotalAmountValueLabel;
        private System.Windows.Forms.Label CustomerContactValueLabel;
        private System.Windows.Forms.Label CustomerContactLabel;
        private System.Windows.Forms.Label CustomerNameValueLabel;
        private System.Windows.Forms.Label CustomerNameLabel;
        private System.Windows.Forms.ListBox CartDataListBox;
        private System.Windows.Forms.Label TimeValueLabel;
        private System.Windows.Forms.Label TimeLabel;
        private System.Windows.Forms.Label DateValueLabel;
        private System.Windows.Forms.Label TransactionNumberValueLabel;
        private System.Windows.Forms.Label TransactionNumberLabel;
        private System.Windows.Forms.Label DateLabel;
        private System.Windows.Forms.Label NumberOfItemsLabel;
        private System.Windows.Forms.Label NumberOfItemsValueLabel;
        private System.Windows.Forms.Label ItemLabel;
        private System.Windows.Forms.Label CodeLabel;
        private System.Windows.Forms.Label UnitPriceLabel;
        private System.Windows.Forms.Label TotalPriceLabel;
        private System.Windows.Forms.Label ItemQuantityLabel;
        private System.Windows.Forms.Label ItemSizeLabel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}