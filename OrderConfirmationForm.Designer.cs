namespace EPOS_Appilication
{
    partial class OrderConfirmationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderConfirmationForm));
            this.OrderConfirmationGroupBox = new System.Windows.Forms.GroupBox();
            this.PaymentLabel = new System.Windows.Forms.Label();
            this.CardButton = new System.Windows.Forms.Button();
            this.CashButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.ToalAmountLabel = new System.Windows.Forms.Label();
            this.TotalAmountValueLabel = new System.Windows.Forms.Label();
            this.CustomerContactTextBox = new System.Windows.Forms.TextBox();
            this.CustomerContactLabel = new System.Windows.Forms.Label();
            this.CustomerNameLabel = new System.Windows.Forms.Label();
            this.TimeLabel = new System.Windows.Forms.Label();
            this.TimeValueLabel = new System.Windows.Forms.Label();
            this.DateValueLabel = new System.Windows.Forms.Label();
            this.DateLabel = new System.Windows.Forms.Label();
            this.TransactionNumberValueLabel = new System.Windows.Forms.Label();
            this.TransactionNumberLabel = new System.Windows.Forms.Label();
            this.CustomerNameTextBox = new System.Windows.Forms.TextBox();
            this.OrderCompleteButton = new System.Windows.Forms.Button();
            this.CashPaymentGroupBox = new System.Windows.Forms.GroupBox();
            this.ErrorLabel = new System.Windows.Forms.Label();
            this.BalanceAmountLabel = new System.Windows.Forms.Label();
            this.BalanceAmountValueLabel = new System.Windows.Forms.Label();
            this.ReceivedCashLabel = new System.Windows.Forms.Label();
            this.ReceivedCashTextBox = new System.Windows.Forms.TextBox();
            this.MainToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.OrderConfirmationGroupBox.SuspendLayout();
            this.CashPaymentGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // OrderConfirmationGroupBox
            // 
            this.OrderConfirmationGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.OrderConfirmationGroupBox.Controls.Add(this.PaymentLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.CardButton);
            this.OrderConfirmationGroupBox.Controls.Add(this.CashButton);
            this.OrderConfirmationGroupBox.Controls.Add(this.ClearButton);
            this.OrderConfirmationGroupBox.Controls.Add(this.BackButton);
            this.OrderConfirmationGroupBox.Controls.Add(this.CancelButton);
            this.OrderConfirmationGroupBox.Controls.Add(this.ToalAmountLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.TotalAmountValueLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.CustomerContactTextBox);
            this.OrderConfirmationGroupBox.Controls.Add(this.CustomerContactLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.CustomerNameLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.TimeLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.TimeValueLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.DateValueLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.DateLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.TransactionNumberValueLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.TransactionNumberLabel);
            this.OrderConfirmationGroupBox.Controls.Add(this.CustomerNameTextBox);
            this.OrderConfirmationGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OrderConfirmationGroupBox.Location = new System.Drawing.Point(12, 12);
            this.OrderConfirmationGroupBox.Name = "OrderConfirmationGroupBox";
            this.OrderConfirmationGroupBox.Size = new System.Drawing.Size(760, 291);
            this.OrderConfirmationGroupBox.TabIndex = 38;
            this.OrderConfirmationGroupBox.TabStop = false;
            this.OrderConfirmationGroupBox.Text = "Order Confirmation";
            // 
            // PaymentLabel
            // 
            this.PaymentLabel.AutoSize = true;
            this.PaymentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentLabel.Location = new System.Drawing.Point(615, 47);
            this.PaymentLabel.Name = "PaymentLabel";
            this.PaymentLabel.Size = new System.Drawing.Size(113, 29);
            this.PaymentLabel.TabIndex = 43;
            this.PaymentLabel.Text = "Payment";
            // 
            // CardButton
            // 
            this.CardButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.CardButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CardButton.ForeColor = System.Drawing.SystemColors.Control;
            this.CardButton.Location = new System.Drawing.Point(620, 152);
            this.CardButton.Name = "CardButton";
            this.CardButton.Size = new System.Drawing.Size(108, 53);
            this.CardButton.TabIndex = 42;
            this.CardButton.Text = "Car&d";
            this.MainToolTip.SetToolTip(this.CardButton, "Proceed with the Card payment");
            this.CardButton.UseVisualStyleBackColor = false;
            this.CardButton.Click += new System.EventHandler(this.CardButton_Click);
            // 
            // CashButton
            // 
            this.CashButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.CashButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashButton.ForeColor = System.Drawing.SystemColors.Control;
            this.CashButton.Location = new System.Drawing.Point(620, 93);
            this.CashButton.Name = "CashButton";
            this.CashButton.Size = new System.Drawing.Size(108, 53);
            this.CashButton.TabIndex = 41;
            this.CashButton.Text = "&Cash";
            this.MainToolTip.SetToolTip(this.CashButton, "Proceed with the cash payment");
            this.CashButton.UseVisualStyleBackColor = false;
            this.CashButton.Click += new System.EventHandler(this.CashButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearButton.ForeColor = System.Drawing.SystemColors.Control;
            this.ClearButton.Location = new System.Drawing.Point(130, 227);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(95, 38);
            this.ClearButton.TabIndex = 40;
            this.ClearButton.Text = "Clea&r";
            this.MainToolTip.SetToolTip(this.ClearButton, "Clear the Customer details enterd");
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // BackButton
            // 
            this.BackButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.BackButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackButton.ForeColor = System.Drawing.SystemColors.Control;
            this.BackButton.Location = new System.Drawing.Point(231, 227);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(92, 38);
            this.BackButton.TabIndex = 39;
            this.BackButton.Text = "&Back";
            this.MainToolTip.SetToolTip(this.BackButton, "Go back to the previous men");
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.CancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelButton.ForeColor = System.Drawing.SystemColors.Control;
            this.CancelButton.Location = new System.Drawing.Point(32, 227);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(92, 38);
            this.CancelButton.TabIndex = 38;
            this.CancelButton.Text = "Cance&l";
            this.MainToolTip.SetToolTip(this.CancelButton, "Cancel the present Order");
            this.CancelButton.UseVisualStyleBackColor = false;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // ToalAmountLabel
            // 
            this.ToalAmountLabel.AutoSize = true;
            this.ToalAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToalAmountLabel.Location = new System.Drawing.Point(337, 175);
            this.ToalAmountLabel.Name = "ToalAmountLabel";
            this.ToalAmountLabel.Size = new System.Drawing.Size(167, 29);
            this.ToalAmountLabel.TabIndex = 36;
            this.ToalAmountLabel.Text = "Total Amount";
            // 
            // TotalAmountValueLabel
            // 
            this.TotalAmountValueLabel.BackColor = System.Drawing.Color.White;
            this.TotalAmountValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmountValueLabel.Location = new System.Drawing.Point(342, 210);
            this.TotalAmountValueLabel.Name = "TotalAmountValueLabel";
            this.TotalAmountValueLabel.Size = new System.Drawing.Size(245, 51);
            this.TotalAmountValueLabel.TabIndex = 35;
            this.TotalAmountValueLabel.Text = "£4747";
            this.TotalAmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CustomerContactTextBox
            // 
            this.CustomerContactTextBox.Location = new System.Drawing.Point(342, 121);
            this.CustomerContactTextBox.Name = "CustomerContactTextBox";
            this.CustomerContactTextBox.Size = new System.Drawing.Size(245, 27);
            this.CustomerContactTextBox.TabIndex = 9;
            // 
            // CustomerContactLabel
            // 
            this.CustomerContactLabel.AutoSize = true;
            this.CustomerContactLabel.Location = new System.Drawing.Point(338, 98);
            this.CustomerContactLabel.Name = "CustomerContactLabel";
            this.CustomerContactLabel.Size = new System.Drawing.Size(145, 20);
            this.CustomerContactLabel.TabIndex = 8;
            this.CustomerContactLabel.Text = "Customer Contact";
            // 
            // CustomerNameLabel
            // 
            this.CustomerNameLabel.AutoSize = true;
            this.CustomerNameLabel.Location = new System.Drawing.Point(338, 39);
            this.CustomerNameLabel.Name = "CustomerNameLabel";
            this.CustomerNameLabel.Size = new System.Drawing.Size(131, 20);
            this.CustomerNameLabel.TabIndex = 7;
            this.CustomerNameLabel.Text = "Customer Name";
            // 
            // TimeLabel
            // 
            this.TimeLabel.AutoSize = true;
            this.TimeLabel.Location = new System.Drawing.Point(28, 155);
            this.TimeLabel.Name = "TimeLabel";
            this.TimeLabel.Size = new System.Drawing.Size(46, 20);
            this.TimeLabel.TabIndex = 6;
            this.TimeLabel.Text = "Time";
            // 
            // TimeValueLabel
            // 
            this.TimeValueLabel.BackColor = System.Drawing.Color.White;
            this.TimeValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeValueLabel.Location = new System.Drawing.Point(36, 179);
            this.TimeValueLabel.Name = "TimeValueLabel";
            this.TimeValueLabel.Size = new System.Drawing.Size(267, 27);
            this.TimeValueLabel.TabIndex = 5;
            this.TimeValueLabel.Text = "12:43 PM";
            this.TimeValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DateValueLabel
            // 
            this.DateValueLabel.BackColor = System.Drawing.Color.White;
            this.DateValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateValueLabel.Location = new System.Drawing.Point(36, 118);
            this.DateValueLabel.Name = "DateValueLabel";
            this.DateValueLabel.Size = new System.Drawing.Size(267, 30);
            this.DateValueLabel.TabIndex = 4;
            this.DateValueLabel.Text = "23/34/2025";
            this.DateValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DateLabel
            // 
            this.DateLabel.AutoSize = true;
            this.DateLabel.Location = new System.Drawing.Point(28, 98);
            this.DateLabel.Name = "DateLabel";
            this.DateLabel.Size = new System.Drawing.Size(45, 20);
            this.DateLabel.TabIndex = 3;
            this.DateLabel.Text = "Date";
            // 
            // TransactionNumberValueLabel
            // 
            this.TransactionNumberValueLabel.BackColor = System.Drawing.Color.White;
            this.TransactionNumberValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionNumberValueLabel.Location = new System.Drawing.Point(36, 62);
            this.TransactionNumberValueLabel.Name = "TransactionNumberValueLabel";
            this.TransactionNumberValueLabel.Size = new System.Drawing.Size(267, 27);
            this.TransactionNumberValueLabel.TabIndex = 2;
            this.TransactionNumberValueLabel.Text = "2344324";
            this.TransactionNumberValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TransactionNumberLabel
            // 
            this.TransactionNumberLabel.AutoSize = true;
            this.TransactionNumberLabel.Location = new System.Drawing.Point(28, 39);
            this.TransactionNumberLabel.Name = "TransactionNumberLabel";
            this.TransactionNumberLabel.Size = new System.Drawing.Size(161, 20);
            this.TransactionNumberLabel.TabIndex = 1;
            this.TransactionNumberLabel.Text = "Transaction Number";
            // 
            // CustomerNameTextBox
            // 
            this.CustomerNameTextBox.Location = new System.Drawing.Point(342, 62);
            this.CustomerNameTextBox.Name = "CustomerNameTextBox";
            this.CustomerNameTextBox.Size = new System.Drawing.Size(245, 27);
            this.CustomerNameTextBox.TabIndex = 0;
            // 
            // OrderCompleteButton
            // 
            this.OrderCompleteButton.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.OrderCompleteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OrderCompleteButton.ForeColor = System.Drawing.SystemColors.Control;
            this.OrderCompleteButton.Location = new System.Drawing.Point(47, 227);
            this.OrderCompleteButton.Name = "OrderCompleteButton";
            this.OrderCompleteButton.Size = new System.Drawing.Size(167, 53);
            this.OrderCompleteButton.TabIndex = 37;
            this.OrderCompleteButton.Text = "&Order Complete";
            this.MainToolTip.SetToolTip(this.OrderCompleteButton, "Complet the Order");
            this.OrderCompleteButton.UseVisualStyleBackColor = false;
            this.OrderCompleteButton.Click += new System.EventHandler(this.CompleteButton_Click);
            // 
            // CashPaymentGroupBox
            // 
            this.CashPaymentGroupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.CashPaymentGroupBox.Controls.Add(this.ErrorLabel);
            this.CashPaymentGroupBox.Controls.Add(this.BalanceAmountLabel);
            this.CashPaymentGroupBox.Controls.Add(this.BalanceAmountValueLabel);
            this.CashPaymentGroupBox.Controls.Add(this.OrderCompleteButton);
            this.CashPaymentGroupBox.Controls.Add(this.ReceivedCashLabel);
            this.CashPaymentGroupBox.Controls.Add(this.ReceivedCashTextBox);
            this.CashPaymentGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashPaymentGroupBox.Location = new System.Drawing.Point(787, 12);
            this.CashPaymentGroupBox.Name = "CashPaymentGroupBox";
            this.CashPaymentGroupBox.Size = new System.Drawing.Size(273, 291);
            this.CashPaymentGroupBox.TabIndex = 39;
            this.CashPaymentGroupBox.TabStop = false;
            this.CashPaymentGroupBox.Text = "Cash Payment";
            // 
            // ErrorLabel
            // 
            this.ErrorLabel.ForeColor = System.Drawing.Color.Red;
            this.ErrorLabel.Location = new System.Drawing.Point(20, 81);
            this.ErrorLabel.Name = "ErrorLabel";
            this.ErrorLabel.Size = new System.Drawing.Size(234, 49);
            this.ErrorLabel.TabIndex = 43;
            this.ErrorLabel.Text = "Please Enter Amount Greater than Total Amount";
            this.ErrorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BalanceAmountLabel
            // 
            this.BalanceAmountLabel.AutoSize = true;
            this.BalanceAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BalanceAmountLabel.Location = new System.Drawing.Point(48, 138);
            this.BalanceAmountLabel.Name = "BalanceAmountLabel";
            this.BalanceAmountLabel.Size = new System.Drawing.Size(170, 25);
            this.BalanceAmountLabel.TabIndex = 42;
            this.BalanceAmountLabel.Text = "Balance Amount";
            // 
            // BalanceAmountValueLabel
            // 
            this.BalanceAmountValueLabel.BackColor = System.Drawing.Color.White;
            this.BalanceAmountValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BalanceAmountValueLabel.Location = new System.Drawing.Point(47, 163);
            this.BalanceAmountValueLabel.Name = "BalanceAmountValueLabel";
            this.BalanceAmountValueLabel.Size = new System.Drawing.Size(169, 49);
            this.BalanceAmountValueLabel.TabIndex = 41;
            this.BalanceAmountValueLabel.Text = "£4747";
            this.BalanceAmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ReceivedCashLabel
            // 
            this.ReceivedCashLabel.AutoSize = true;
            this.ReceivedCashLabel.Location = new System.Drawing.Point(51, 28);
            this.ReceivedCashLabel.Name = "ReceivedCashLabel";
            this.ReceivedCashLabel.Size = new System.Drawing.Size(167, 20);
            this.ReceivedCashLabel.TabIndex = 8;
            this.ReceivedCashLabel.Text = "Enter Received Cash";
            // 
            // ReceivedCashTextBox
            // 
            this.ReceivedCashTextBox.Location = new System.Drawing.Point(47, 51);
            this.ReceivedCashTextBox.Name = "ReceivedCashTextBox";
            this.ReceivedCashTextBox.Size = new System.Drawing.Size(163, 27);
            this.ReceivedCashTextBox.TabIndex = 1;
            this.ReceivedCashTextBox.TextChanged += new System.EventHandler(this.ReceivedCashTextBox_TextChanged);
            // 
            // MainToolTip
            // 
            this.MainToolTip.IsBalloon = true;
            this.MainToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // OrderConfirmationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 319);
            this.Controls.Add(this.CashPaymentGroupBox);
            this.Controls.Add(this.OrderConfirmationGroupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "OrderConfirmationForm";
            this.Text = "Order Confirmation";
            this.Load += new System.EventHandler(this.OrderConfirmationForm_Load);
            this.OrderConfirmationGroupBox.ResumeLayout(false);
            this.OrderConfirmationGroupBox.PerformLayout();
            this.CashPaymentGroupBox.ResumeLayout(false);
            this.CashPaymentGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox OrderConfirmationGroupBox;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.Button OrderCompleteButton;
        private System.Windows.Forms.Label ToalAmountLabel;
        private System.Windows.Forms.Label TotalAmountValueLabel;
        private System.Windows.Forms.TextBox CustomerContactTextBox;
        private System.Windows.Forms.Label CustomerContactLabel;
        private System.Windows.Forms.Label CustomerNameLabel;
        private System.Windows.Forms.Label TimeLabel;
        private System.Windows.Forms.Label TimeValueLabel;
        private System.Windows.Forms.Label DateValueLabel;
        private System.Windows.Forms.Label DateLabel;
        private System.Windows.Forms.Label TransactionNumberValueLabel;
        private System.Windows.Forms.Label TransactionNumberLabel;
        private System.Windows.Forms.TextBox CustomerNameTextBox;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.GroupBox CashPaymentGroupBox;
        private System.Windows.Forms.Label ReceivedCashLabel;
        private System.Windows.Forms.TextBox ReceivedCashTextBox;
        private System.Windows.Forms.Label BalanceAmountLabel;
        private System.Windows.Forms.Label BalanceAmountValueLabel;
        private System.Windows.Forms.Button CashButton;
        private System.Windows.Forms.Label PaymentLabel;
        private System.Windows.Forms.Button CardButton;
        private System.Windows.Forms.Label ErrorLabel;
        private System.Windows.Forms.ToolTip MainToolTip;
    }
}