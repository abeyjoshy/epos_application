namespace EPOS_Appilication
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.LoginGroupBox = new System.Windows.Forms.GroupBox();
            this.LoginExitButton = new System.Windows.Forms.Button();
            this.LoginPasswordLabel = new System.Windows.Forms.Label();
            this.LoginUsernameLabel = new System.Windows.Forms.Label();
            this.CompanyLogoPictureBox = new System.Windows.Forms.PictureBox();
            this.LoginPasswordTextBox = new System.Windows.Forms.TextBox();
            this.LoginUsernameTextBox = new System.Windows.Forms.TextBox();
            this.LoginButton = new System.Windows.Forms.Button();
            this.LoginCompanyLogoPictureBox = new System.Windows.Forms.PictureBox();
            this.ProductNameListBox = new System.Windows.Forms.ListBox();
            this.ProductSizePriceListBox = new System.Windows.Forms.ListBox();
            this.ProductLabel = new System.Windows.Forms.Label();
            this.SizeLabel = new System.Windows.Forms.Label();
            this.PriceLabel = new System.Windows.Forms.Label();
            this.QuantityLabel = new System.Windows.Forms.Label();
            this.CartListBox = new System.Windows.Forms.ListBox();
            this.ProceedButton = new System.Windows.Forms.Button();
            this.RemoveButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.ItemLabel = new System.Windows.Forms.Label();
            this.ItemSizeLabel = new System.Windows.Forms.Label();
            this.ItemQuantityLabel = new System.Windows.Forms.Label();
            this.TotalPriceLabel = new System.Windows.Forms.Label();
            this.UserInputPanel = new System.Windows.Forms.Panel();
            this.QuantityTextBox = new System.Windows.Forms.TextBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.QuantityStatusLabel = new System.Windows.Forms.Label();
            this.FivethSizeQuantityLabel = new System.Windows.Forms.Label();
            this.FirstSizeQuantityLabel = new System.Windows.Forms.Label();
            this.SecondSizeQuantityLabel = new System.Windows.Forms.Label();
            this.FourthSizeQuantityLabel = new System.Windows.Forms.Label();
            this.ThirdSizeQuantityLabel = new System.Windows.Forms.Label();
            this.ProductCodeLabel = new System.Windows.Forms.Label();
            this.SearchProductLabel = new System.Windows.Forms.Label();
            this.SearchProductTextBox = new System.Windows.Forms.TextBox();
            this.CartGroupBox = new System.Windows.Forms.GroupBox();
            this.CodeLabel = new System.Windows.Forms.Label();
            this.UnitPriceLabel = new System.Windows.Forms.Label();
            this.CartListTotalPanel = new System.Windows.Forms.Panel();
            this.CartTotalPriceLabel = new System.Windows.Forms.Label();
            this.CartTotalItemsLabel = new System.Windows.Forms.Label();
            this.SearchButton = new System.Windows.Forms.Button();
            this.SalesReportButton = new System.Windows.Forms.Button();
            this.LogoutBbutton = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            this.ButtonPanel = new System.Windows.Forms.Panel();
            this.StockReportButton = new System.Windows.Forms.Button();
            this.WelcomeNoteLabel = new System.Windows.Forms.Label();
            this.MainToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.LoginGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CompanyLogoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LoginCompanyLogoPictureBox)).BeginInit();
            this.UserInputPanel.SuspendLayout();
            this.CartGroupBox.SuspendLayout();
            this.CartListTotalPanel.SuspendLayout();
            this.ButtonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // LoginGroupBox
            // 
            this.LoginGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.LoginGroupBox.Controls.Add(this.LoginExitButton);
            this.LoginGroupBox.Controls.Add(this.LoginPasswordLabel);
            this.LoginGroupBox.Controls.Add(this.LoginUsernameLabel);
            this.LoginGroupBox.Controls.Add(this.CompanyLogoPictureBox);
            this.LoginGroupBox.Controls.Add(this.LoginPasswordTextBox);
            this.LoginGroupBox.Controls.Add(this.LoginUsernameTextBox);
            this.LoginGroupBox.Controls.Add(this.LoginButton);
            this.LoginGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginGroupBox.Location = new System.Drawing.Point(1091, 12);
            this.LoginGroupBox.Name = "LoginGroupBox";
            this.LoginGroupBox.Size = new System.Drawing.Size(326, 367);
            this.LoginGroupBox.TabIndex = 6;
            this.LoginGroupBox.TabStop = false;
            this.LoginGroupBox.Text = "Login";
            // 
            // LoginExitButton
            // 
            this.LoginExitButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.LoginExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginExitButton.ForeColor = System.Drawing.SystemColors.Control;
            this.LoginExitButton.Location = new System.Drawing.Point(180, 200);
            this.LoginExitButton.Name = "LoginExitButton";
            this.LoginExitButton.Size = new System.Drawing.Size(106, 33);
            this.LoginExitButton.TabIndex = 3;
            this.LoginExitButton.Text = "&Exit";
            this.MainToolTip.SetToolTip(this.LoginExitButton, "Press to Exit from the Appilication");
            this.LoginExitButton.UseVisualStyleBackColor = false;
            this.LoginExitButton.Click += new System.EventHandler(this.LoginExitButton_Click);
            // 
            // LoginPasswordLabel
            // 
            this.LoginPasswordLabel.AutoSize = true;
            this.LoginPasswordLabel.BackColor = System.Drawing.Color.Transparent;
            this.LoginPasswordLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginPasswordLabel.Location = new System.Drawing.Point(73, 133);
            this.LoginPasswordLabel.Name = "LoginPasswordLabel";
            this.LoginPasswordLabel.Size = new System.Drawing.Size(115, 16);
            this.LoginPasswordLabel.TabIndex = 5;
            this.LoginPasswordLabel.Text = "Enter Password";
            // 
            // LoginUsernameLabel
            // 
            this.LoginUsernameLabel.AutoSize = true;
            this.LoginUsernameLabel.BackColor = System.Drawing.Color.Transparent;
            this.LoginUsernameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginUsernameLabel.Location = new System.Drawing.Point(73, 62);
            this.LoginUsernameLabel.Name = "LoginUsernameLabel";
            this.LoginUsernameLabel.Size = new System.Drawing.Size(88, 16);
            this.LoginUsernameLabel.TabIndex = 4;
            this.LoginUsernameLabel.Text = "Enter Name";
            // 
            // CompanyLogoPictureBox
            // 
            this.CompanyLogoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("CompanyLogoPictureBox.Image")));
            this.CompanyLogoPictureBox.Location = new System.Drawing.Point(76, 256);
            this.CompanyLogoPictureBox.Name = "CompanyLogoPictureBox";
            this.CompanyLogoPictureBox.Size = new System.Drawing.Size(190, 66);
            this.CompanyLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CompanyLogoPictureBox.TabIndex = 41;
            this.CompanyLogoPictureBox.TabStop = false;
            // 
            // LoginPasswordTextBox
            // 
            this.LoginPasswordTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginPasswordTextBox.Location = new System.Drawing.Point(76, 152);
            this.LoginPasswordTextBox.Name = "LoginPasswordTextBox";
            this.LoginPasswordTextBox.Size = new System.Drawing.Size(190, 27);
            this.LoginPasswordTextBox.TabIndex = 1;
            this.LoginPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // LoginUsernameTextBox
            // 
            this.LoginUsernameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginUsernameTextBox.Location = new System.Drawing.Point(76, 91);
            this.LoginUsernameTextBox.Name = "LoginUsernameTextBox";
            this.LoginUsernameTextBox.Size = new System.Drawing.Size(190, 27);
            this.LoginUsernameTextBox.TabIndex = 0;
            // 
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.LoginButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton.ForeColor = System.Drawing.SystemColors.Control;
            this.LoginButton.Location = new System.Drawing.Point(55, 200);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(106, 33);
            this.LoginButton.TabIndex = 2;
            this.LoginButton.Text = "&Login";
            this.MainToolTip.SetToolTip(this.LoginButton, "Press to login into the POS appilication");
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // LoginCompanyLogoPictureBox
            // 
            this.LoginCompanyLogoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("LoginCompanyLogoPictureBox.Image")));
            this.LoginCompanyLogoPictureBox.Location = new System.Drawing.Point(807, 142);
            this.LoginCompanyLogoPictureBox.Name = "LoginCompanyLogoPictureBox";
            this.LoginCompanyLogoPictureBox.Size = new System.Drawing.Size(140, 99);
            this.LoginCompanyLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoginCompanyLogoPictureBox.TabIndex = 42;
            this.LoginCompanyLogoPictureBox.TabStop = false;
            // 
            // ProductNameListBox
            // 
            this.ProductNameListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductNameListBox.FormattingEnabled = true;
            this.ProductNameListBox.ItemHeight = 20;
            this.ProductNameListBox.Location = new System.Drawing.Point(19, 41);
            this.ProductNameListBox.Name = "ProductNameListBox";
            this.ProductNameListBox.Size = new System.Drawing.Size(314, 144);
            this.ProductNameListBox.TabIndex = 7;
            this.ProductNameListBox.SelectedIndexChanged += new System.EventHandler(this.ProductNameListBox_SelectedIndexChanged);
            // 
            // ProductSizePriceListBox
            // 
            this.ProductSizePriceListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductSizePriceListBox.FormattingEnabled = true;
            this.ProductSizePriceListBox.ItemHeight = 20;
            this.ProductSizePriceListBox.Location = new System.Drawing.Point(343, 41);
            this.ProductSizePriceListBox.Name = "ProductSizePriceListBox";
            this.ProductSizePriceListBox.Size = new System.Drawing.Size(434, 144);
            this.ProductSizePriceListBox.TabIndex = 8;
            // 
            // ProductLabel
            // 
            this.ProductLabel.AutoSize = true;
            this.ProductLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductLabel.Location = new System.Drawing.Point(15, 18);
            this.ProductLabel.Name = "ProductLabel";
            this.ProductLabel.Size = new System.Drawing.Size(67, 20);
            this.ProductLabel.TabIndex = 10;
            this.ProductLabel.Text = "Product";
            // 
            // SizeLabel
            // 
            this.SizeLabel.AutoSize = true;
            this.SizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SizeLabel.Location = new System.Drawing.Point(356, 18);
            this.SizeLabel.Name = "SizeLabel";
            this.SizeLabel.Size = new System.Drawing.Size(42, 20);
            this.SizeLabel.TabIndex = 11;
            this.SizeLabel.Text = "Size";
            // 
            // PriceLabel
            // 
            this.PriceLabel.AutoSize = true;
            this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PriceLabel.Location = new System.Drawing.Point(525, 18);
            this.PriceLabel.Name = "PriceLabel";
            this.PriceLabel.Size = new System.Drawing.Size(48, 20);
            this.PriceLabel.TabIndex = 12;
            this.PriceLabel.Text = "Price";
            // 
            // QuantityLabel
            // 
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuantityLabel.Location = new System.Drawing.Point(838, 24);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.Size = new System.Drawing.Size(71, 20);
            this.QuantityLabel.TabIndex = 15;
            this.QuantityLabel.Text = "Quantity";
            // 
            // CartListBox
            // 
            this.CartListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CartListBox.FormattingEnabled = true;
            this.CartListBox.ItemHeight = 20;
            this.CartListBox.Location = new System.Drawing.Point(19, 49);
            this.CartListBox.Name = "CartListBox";
            this.CartListBox.Size = new System.Drawing.Size(626, 184);
            this.CartListBox.TabIndex = 17;
            // 
            // ProceedButton
            // 
            this.ProceedButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ProceedButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProceedButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ProceedButton.Location = new System.Drawing.Point(651, 95);
            this.ProceedButton.Name = "ProceedButton";
            this.ProceedButton.Size = new System.Drawing.Size(120, 51);
            this.ProceedButton.TabIndex = 6;
            this.ProceedButton.Text = "&Proceed";
            this.MainToolTip.SetToolTip(this.ProceedButton, "Proceed with the order for payment");
            this.ProceedButton.UseVisualStyleBackColor = false;
            this.ProceedButton.Click += new System.EventHandler(this.ProceedButton_Click);
            // 
            // RemoveButton
            // 
            this.RemoveButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.RemoveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RemoveButton.ForeColor = System.Drawing.SystemColors.Control;
            this.RemoveButton.Location = new System.Drawing.Point(651, 156);
            this.RemoveButton.Name = "RemoveButton";
            this.RemoveButton.Size = new System.Drawing.Size(120, 50);
            this.RemoveButton.TabIndex = 19;
            this.RemoveButton.Text = "&Remove";
            this.MainToolTip.SetToolTip(this.RemoveButton, "Remove an item from the cart");
            this.RemoveButton.UseVisualStyleBackColor = false;
            this.RemoveButton.Click += new System.EventHandler(this.RemoveButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ClearButton.Location = new System.Drawing.Point(24, 210);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(161, 40);
            this.ClearButton.TabIndex = 20;
            this.ClearButton.Text = "&Clear";
            this.MainToolTip.SetToolTip(this.ClearButton, "Clear the user input");
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // ItemLabel
            // 
            this.ItemLabel.AutoSize = true;
            this.ItemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemLabel.Location = new System.Drawing.Point(15, 26);
            this.ItemLabel.Name = "ItemLabel";
            this.ItemLabel.Size = new System.Drawing.Size(41, 20);
            this.ItemLabel.TabIndex = 29;
            this.ItemLabel.Text = "Item";
            // 
            // ItemSizeLabel
            // 
            this.ItemSizeLabel.AutoSize = true;
            this.ItemSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemSizeLabel.Location = new System.Drawing.Point(210, 26);
            this.ItemSizeLabel.Name = "ItemSizeLabel";
            this.ItemSizeLabel.Size = new System.Drawing.Size(42, 20);
            this.ItemSizeLabel.TabIndex = 30;
            this.ItemSizeLabel.Text = "Size";
            // 
            // ItemQuantityLabel
            // 
            this.ItemQuantityLabel.AutoSize = true;
            this.ItemQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemQuantityLabel.Location = new System.Drawing.Point(411, 26);
            this.ItemQuantityLabel.Name = "ItemQuantityLabel";
            this.ItemQuantityLabel.Size = new System.Drawing.Size(71, 20);
            this.ItemQuantityLabel.TabIndex = 31;
            this.ItemQuantityLabel.Text = "Quantity";
            // 
            // TotalPriceLabel
            // 
            this.TotalPriceLabel.AutoSize = true;
            this.TotalPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalPriceLabel.Location = new System.Drawing.Point(542, 26);
            this.TotalPriceLabel.Name = "TotalPriceLabel";
            this.TotalPriceLabel.Size = new System.Drawing.Size(46, 20);
            this.TotalPriceLabel.TabIndex = 32;
            this.TotalPriceLabel.Text = "Total";
            // 
            // UserInputPanel
            // 
            this.UserInputPanel.BackColor = System.Drawing.Color.Gainsboro;
            this.UserInputPanel.Controls.Add(this.QuantityTextBox);
            this.UserInputPanel.Controls.Add(this.AddButton);
            this.UserInputPanel.Controls.Add(this.QuantityStatusLabel);
            this.UserInputPanel.Controls.Add(this.LoginCompanyLogoPictureBox);
            this.UserInputPanel.Controls.Add(this.FivethSizeQuantityLabel);
            this.UserInputPanel.Controls.Add(this.FirstSizeQuantityLabel);
            this.UserInputPanel.Controls.Add(this.SecondSizeQuantityLabel);
            this.UserInputPanel.Controls.Add(this.FourthSizeQuantityLabel);
            this.UserInputPanel.Controls.Add(this.ThirdSizeQuantityLabel);
            this.UserInputPanel.Controls.Add(this.ProductCodeLabel);
            this.UserInputPanel.Controls.Add(this.SearchProductLabel);
            this.UserInputPanel.Controls.Add(this.SearchProductTextBox);
            this.UserInputPanel.Controls.Add(this.QuantityLabel);
            this.UserInputPanel.Controls.Add(this.PriceLabel);
            this.UserInputPanel.Controls.Add(this.SizeLabel);
            this.UserInputPanel.Controls.Add(this.ProductLabel);
            this.UserInputPanel.Controls.Add(this.ProductNameListBox);
            this.UserInputPanel.Controls.Add(this.ProductSizePriceListBox);
            this.UserInputPanel.Location = new System.Drawing.Point(12, 12);
            this.UserInputPanel.Name = "UserInputPanel";
            this.UserInputPanel.Size = new System.Drawing.Size(994, 262);
            this.UserInputPanel.TabIndex = 33;
            // 
            // QuantityTextBox
            // 
            this.QuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuantityTextBox.Location = new System.Drawing.Point(816, 47);
            this.QuantityTextBox.Name = "QuantityTextBox";
            this.QuantityTextBox.Size = new System.Drawing.Size(128, 27);
            this.QuantityTextBox.TabIndex = 89;
            this.QuantityTextBox.Text = "0";
            this.QuantityTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AddButton
            // 
            this.AddButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.AddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.ForeColor = System.Drawing.SystemColors.Control;
            this.AddButton.Location = new System.Drawing.Point(807, 85);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(144, 51);
            this.AddButton.TabIndex = 40;
            this.AddButton.Text = "&Add To Cart";
            this.MainToolTip.SetToolTip(this.AddButton, "Add the selected item to cart");
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // QuantityStatusLabel
            // 
            this.QuantityStatusLabel.AutoSize = true;
            this.QuantityStatusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuantityStatusLabel.Location = new System.Drawing.Point(659, 18);
            this.QuantityStatusLabel.Name = "QuantityStatusLabel";
            this.QuantityStatusLabel.Size = new System.Drawing.Size(71, 20);
            this.QuantityStatusLabel.TabIndex = 88;
            this.QuantityStatusLabel.Text = "Quantity";
            // 
            // FivethSizeQuantityLabel
            // 
            this.FivethSizeQuantityLabel.BackColor = System.Drawing.Color.Red;
            this.FivethSizeQuantityLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.FivethSizeQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FivethSizeQuantityLabel.ForeColor = System.Drawing.Color.White;
            this.FivethSizeQuantityLabel.Location = new System.Drawing.Point(642, 129);
            this.FivethSizeQuantityLabel.Name = "FivethSizeQuantityLabel";
            this.FivethSizeQuantityLabel.Size = new System.Drawing.Size(135, 23);
            this.FivethSizeQuantityLabel.TabIndex = 87;
            this.FivethSizeQuantityLabel.Text = "Out of Stock";
            this.FivethSizeQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FirstSizeQuantityLabel
            // 
            this.FirstSizeQuantityLabel.BackColor = System.Drawing.Color.Red;
            this.FirstSizeQuantityLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.FirstSizeQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FirstSizeQuantityLabel.ForeColor = System.Drawing.Color.White;
            this.FirstSizeQuantityLabel.Location = new System.Drawing.Point(642, 41);
            this.FirstSizeQuantityLabel.Name = "FirstSizeQuantityLabel";
            this.FirstSizeQuantityLabel.Size = new System.Drawing.Size(135, 22);
            this.FirstSizeQuantityLabel.TabIndex = 83;
            this.FirstSizeQuantityLabel.Text = "Out of Stock";
            this.FirstSizeQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SecondSizeQuantityLabel
            // 
            this.SecondSizeQuantityLabel.BackColor = System.Drawing.Color.Red;
            this.SecondSizeQuantityLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SecondSizeQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondSizeQuantityLabel.ForeColor = System.Drawing.Color.White;
            this.SecondSizeQuantityLabel.Location = new System.Drawing.Point(642, 63);
            this.SecondSizeQuantityLabel.Name = "SecondSizeQuantityLabel";
            this.SecondSizeQuantityLabel.Size = new System.Drawing.Size(135, 22);
            this.SecondSizeQuantityLabel.TabIndex = 84;
            this.SecondSizeQuantityLabel.Text = "1 left";
            this.SecondSizeQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FourthSizeQuantityLabel
            // 
            this.FourthSizeQuantityLabel.BackColor = System.Drawing.Color.Red;
            this.FourthSizeQuantityLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.FourthSizeQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FourthSizeQuantityLabel.ForeColor = System.Drawing.Color.White;
            this.FourthSizeQuantityLabel.Location = new System.Drawing.Point(642, 107);
            this.FourthSizeQuantityLabel.Name = "FourthSizeQuantityLabel";
            this.FourthSizeQuantityLabel.Size = new System.Drawing.Size(135, 22);
            this.FourthSizeQuantityLabel.TabIndex = 86;
            this.FourthSizeQuantityLabel.Text = "Out of Stock";
            this.FourthSizeQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ThirdSizeQuantityLabel
            // 
            this.ThirdSizeQuantityLabel.BackColor = System.Drawing.Color.Red;
            this.ThirdSizeQuantityLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ThirdSizeQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThirdSizeQuantityLabel.ForeColor = System.Drawing.Color.White;
            this.ThirdSizeQuantityLabel.Location = new System.Drawing.Point(642, 85);
            this.ThirdSizeQuantityLabel.Name = "ThirdSizeQuantityLabel";
            this.ThirdSizeQuantityLabel.Size = new System.Drawing.Size(135, 22);
            this.ThirdSizeQuantityLabel.TabIndex = 85;
            this.ThirdSizeQuantityLabel.Text = "Out of Stock";
            this.ThirdSizeQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductCodeLabel
            // 
            this.ProductCodeLabel.AutoSize = true;
            this.ProductCodeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductCodeLabel.Location = new System.Drawing.Point(210, 18);
            this.ProductCodeLabel.Name = "ProductCodeLabel";
            this.ProductCodeLabel.Size = new System.Drawing.Size(48, 20);
            this.ProductCodeLabel.TabIndex = 45;
            this.ProductCodeLabel.Text = "Code";
            // 
            // SearchProductLabel
            // 
            this.SearchProductLabel.AutoSize = true;
            this.SearchProductLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchProductLabel.Location = new System.Drawing.Point(15, 187);
            this.SearchProductLabel.Name = "SearchProductLabel";
            this.SearchProductLabel.Size = new System.Drawing.Size(125, 20);
            this.SearchProductLabel.TabIndex = 44;
            this.SearchProductLabel.Text = "Search Product";
            // 
            // SearchProductTextBox
            // 
            this.SearchProductTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchProductTextBox.Location = new System.Drawing.Point(19, 210);
            this.SearchProductTextBox.Name = "SearchProductTextBox";
            this.SearchProductTextBox.Size = new System.Drawing.Size(146, 27);
            this.SearchProductTextBox.TabIndex = 43;
            this.SearchProductTextBox.Tag = "";
            this.SearchProductTextBox.Text = "gg";
            this.SearchProductTextBox.TextChanged += new System.EventHandler(this.SearchProductTextBox_TextChanged);
            // 
            // CartGroupBox
            // 
            this.CartGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.CartGroupBox.Controls.Add(this.CodeLabel);
            this.CartGroupBox.Controls.Add(this.UnitPriceLabel);
            this.CartGroupBox.Controls.Add(this.TotalPriceLabel);
            this.CartGroupBox.Controls.Add(this.ItemQuantityLabel);
            this.CartGroupBox.Controls.Add(this.ItemSizeLabel);
            this.CartGroupBox.Controls.Add(this.ItemLabel);
            this.CartGroupBox.Controls.Add(this.RemoveButton);
            this.CartGroupBox.Controls.Add(this.ProceedButton);
            this.CartGroupBox.Controls.Add(this.CartListBox);
            this.CartGroupBox.Controls.Add(this.CartListTotalPanel);
            this.CartGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CartGroupBox.Location = new System.Drawing.Point(12, 283);
            this.CartGroupBox.Name = "CartGroupBox";
            this.CartGroupBox.Size = new System.Drawing.Size(777, 312);
            this.CartGroupBox.TabIndex = 34;
            this.CartGroupBox.TabStop = false;
            this.CartGroupBox.Text = "Cart";
            // 
            // CodeLabel
            // 
            this.CodeLabel.AutoSize = true;
            this.CodeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CodeLabel.Location = new System.Drawing.Point(117, 26);
            this.CodeLabel.Name = "CodeLabel";
            this.CodeLabel.Size = new System.Drawing.Size(48, 20);
            this.CodeLabel.TabIndex = 37;
            this.CodeLabel.Text = "Code";
            // 
            // UnitPriceLabel
            // 
            this.UnitPriceLabel.AutoSize = true;
            this.UnitPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UnitPriceLabel.Location = new System.Drawing.Point(297, 26);
            this.UnitPriceLabel.Name = "UnitPriceLabel";
            this.UnitPriceLabel.Size = new System.Drawing.Size(83, 20);
            this.UnitPriceLabel.TabIndex = 36;
            this.UnitPriceLabel.Text = "Unit Price";
            // 
            // CartListTotalPanel
            // 
            this.CartListTotalPanel.BackColor = System.Drawing.Color.White;
            this.CartListTotalPanel.Controls.Add(this.CartTotalPriceLabel);
            this.CartListTotalPanel.Controls.Add(this.CartTotalItemsLabel);
            this.CartListTotalPanel.Location = new System.Drawing.Point(19, 229);
            this.CartListTotalPanel.Name = "CartListTotalPanel";
            this.CartListTotalPanel.Size = new System.Drawing.Size(626, 55);
            this.CartListTotalPanel.TabIndex = 35;
            // 
            // CartTotalPriceLabel
            // 
            this.CartTotalPriceLabel.BackColor = System.Drawing.Color.White;
            this.CartTotalPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CartTotalPriceLabel.Location = new System.Drawing.Point(402, 7);
            this.CartTotalPriceLabel.Name = "CartTotalPriceLabel";
            this.CartTotalPriceLabel.Size = new System.Drawing.Size(212, 40);
            this.CartTotalPriceLabel.TabIndex = 34;
            this.CartTotalPriceLabel.Text = "TOTAL:";
            this.CartTotalPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CartTotalItemsLabel
            // 
            this.CartTotalItemsLabel.BackColor = System.Drawing.Color.White;
            this.CartTotalItemsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CartTotalItemsLabel.Location = new System.Drawing.Point(15, 15);
            this.CartTotalItemsLabel.Name = "CartTotalItemsLabel";
            this.CartTotalItemsLabel.Size = new System.Drawing.Size(111, 28);
            this.CartTotalItemsLabel.TabIndex = 33;
            this.CartTotalItemsLabel.Text = "2 Items";
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.SearchButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.ForeColor = System.Drawing.SystemColors.Control;
            this.SearchButton.Location = new System.Drawing.Point(24, 14);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(161, 40);
            this.SearchButton.TabIndex = 35;
            this.SearchButton.Text = "&Search";
            this.MainToolTip.SetToolTip(this.SearchButton, "Search transaction details");
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // SalesReportButton
            // 
            this.SalesReportButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.SalesReportButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SalesReportButton.ForeColor = System.Drawing.SystemColors.Control;
            this.SalesReportButton.Location = new System.Drawing.Point(24, 59);
            this.SalesReportButton.Name = "SalesReportButton";
            this.SalesReportButton.Size = new System.Drawing.Size(161, 40);
            this.SalesReportButton.TabIndex = 36;
            this.SalesReportButton.Text = "&Sales Report";
            this.MainToolTip.SetToolTip(this.SalesReportButton, "View Sales Report into new window");
            this.SalesReportButton.UseVisualStyleBackColor = false;
            this.SalesReportButton.Click += new System.EventHandler(this.SalesReportButton_Click);
            // 
            // LogoutBbutton
            // 
            this.LogoutBbutton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.LogoutBbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogoutBbutton.ForeColor = System.Drawing.SystemColors.Control;
            this.LogoutBbutton.Location = new System.Drawing.Point(24, 159);
            this.LogoutBbutton.Name = "LogoutBbutton";
            this.LogoutBbutton.Size = new System.Drawing.Size(161, 40);
            this.LogoutBbutton.TabIndex = 38;
            this.LogoutBbutton.Text = "&Logout";
            this.MainToolTip.SetToolTip(this.LogoutBbutton, "Logout from the appilication");
            this.LogoutBbutton.UseVisualStyleBackColor = false;
            this.LogoutBbutton.Click += new System.EventHandler(this.LogoutBbutton_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ExitButton.Location = new System.Drawing.Point(24, 256);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(161, 40);
            this.ExitButton.TabIndex = 39;
            this.ExitButton.Text = "&Exit";
            this.MainToolTip.SetToolTip(this.ExitButton, "Exit from the appilicat");
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // ButtonPanel
            // 
            this.ButtonPanel.BackColor = System.Drawing.Color.Gainsboro;
            this.ButtonPanel.Controls.Add(this.StockReportButton);
            this.ButtonPanel.Controls.Add(this.ExitButton);
            this.ButtonPanel.Controls.Add(this.LogoutBbutton);
            this.ButtonPanel.Controls.Add(this.SalesReportButton);
            this.ButtonPanel.Controls.Add(this.ClearButton);
            this.ButtonPanel.Controls.Add(this.SearchButton);
            this.ButtonPanel.Location = new System.Drawing.Point(795, 280);
            this.ButtonPanel.Name = "ButtonPanel";
            this.ButtonPanel.Size = new System.Drawing.Size(211, 312);
            this.ButtonPanel.TabIndex = 40;
            // 
            // StockReportButton
            // 
            this.StockReportButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.StockReportButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockReportButton.ForeColor = System.Drawing.SystemColors.Control;
            this.StockReportButton.Location = new System.Drawing.Point(24, 109);
            this.StockReportButton.Name = "StockReportButton";
            this.StockReportButton.Size = new System.Drawing.Size(161, 40);
            this.StockReportButton.TabIndex = 40;
            this.StockReportButton.Text = "S&tock Report";
            this.MainToolTip.SetToolTip(this.StockReportButton, "Generate Stock Report into the file");
            this.StockReportButton.UseVisualStyleBackColor = false;
            this.StockReportButton.Click += new System.EventHandler(this.StockReportButton_Click);
            // 
            // WelcomeNoteLabel
            // 
            this.WelcomeNoteLabel.AutoSize = true;
            this.WelcomeNoteLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WelcomeNoteLabel.Location = new System.Drawing.Point(1141, 400);
            this.WelcomeNoteLabel.Name = "WelcomeNoteLabel";
            this.WelcomeNoteLabel.Size = new System.Drawing.Size(191, 29);
            this.WelcomeNoteLabel.TabIndex = 77;
            this.WelcomeNoteLabel.Text = "Welcome User!";
            // 
            // MainToolTip
            // 
            this.MainToolTip.IsBalloon = true;
            this.MainToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 607);
            this.Controls.Add(this.WelcomeNoteLabel);
            this.Controls.Add(this.ButtonPanel);
            this.Controls.Add(this.CartGroupBox);
            this.Controls.Add(this.UserInputPanel);
            this.Controls.Add(this.LoginGroupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Tag = "";
            this.Text = "GC EPOS System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.LoginGroupBox.ResumeLayout(false);
            this.LoginGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CompanyLogoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LoginCompanyLogoPictureBox)).EndInit();
            this.UserInputPanel.ResumeLayout(false);
            this.UserInputPanel.PerformLayout();
            this.CartGroupBox.ResumeLayout(false);
            this.CartGroupBox.PerformLayout();
            this.CartListTotalPanel.ResumeLayout(false);
            this.ButtonPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox LoginGroupBox;
        private System.Windows.Forms.Button LoginExitButton;
        private System.Windows.Forms.Label LoginPasswordLabel;
        private System.Windows.Forms.Label LoginUsernameLabel;
        private System.Windows.Forms.TextBox LoginPasswordTextBox;
        private System.Windows.Forms.TextBox LoginUsernameTextBox;
        private System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.ListBox ProductNameListBox;
        private System.Windows.Forms.ListBox ProductSizePriceListBox;
        private System.Windows.Forms.Label ProductLabel;
        private System.Windows.Forms.Label SizeLabel;
        private System.Windows.Forms.Label PriceLabel;
        private System.Windows.Forms.Label QuantityLabel;
        private System.Windows.Forms.ListBox CartListBox;
        private System.Windows.Forms.Button ProceedButton;
        private System.Windows.Forms.Button RemoveButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Label ItemLabel;
        private System.Windows.Forms.Label ItemSizeLabel;
        private System.Windows.Forms.Label ItemQuantityLabel;
        private System.Windows.Forms.Label TotalPriceLabel;
        private System.Windows.Forms.Panel UserInputPanel;
        private System.Windows.Forms.GroupBox CartGroupBox;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button SalesReportButton;
        private System.Windows.Forms.Button LogoutBbutton;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Panel ButtonPanel;
        private System.Windows.Forms.PictureBox CompanyLogoPictureBox;
        private System.Windows.Forms.TextBox SearchProductTextBox;
        private System.Windows.Forms.Label SearchProductLabel;
        private System.Windows.Forms.Label WelcomeNoteLabel;
        private System.Windows.Forms.PictureBox LoginCompanyLogoPictureBox;
        private System.Windows.Forms.Label ProductCodeLabel;
        private System.Windows.Forms.Label FivethSizeQuantityLabel;
        private System.Windows.Forms.Label FirstSizeQuantityLabel;
        private System.Windows.Forms.Label SecondSizeQuantityLabel;
        private System.Windows.Forms.Label FourthSizeQuantityLabel;
        private System.Windows.Forms.Label ThirdSizeQuantityLabel;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button StockReportButton;
        private System.Windows.Forms.Label QuantityStatusLabel;
        private System.Windows.Forms.TextBox QuantityTextBox;
        private System.Windows.Forms.Label CartTotalItemsLabel;
        private System.Windows.Forms.Label CartTotalPriceLabel;
        private System.Windows.Forms.Panel CartListTotalPanel;
        private System.Windows.Forms.Label UnitPriceLabel;
        private System.Windows.Forms.Label CodeLabel;
        private System.Windows.Forms.ToolTip MainToolTip;
    }
}

