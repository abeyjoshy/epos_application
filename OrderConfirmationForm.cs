/*
 * -------------Galway Clothing EPOS Application-----------------
 * --------------------------------------------------------------
 * ----------------Order Confirmation Form-----------------------
 * --------------------------------------------------------------
 */
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EPOS_Appilication
{
    public partial class OrderConfirmationForm : Form
    {
        public OrderConfirmationForm()
        {
            InitializeComponent();
        }

        //declaration of global constants
        const int FORM_PAYMENT_WIDTH = 605;
        const int FORM_CASH_WIDTH = 820;
        const int FORM_PAYMENT_HEIGHT = 295;
        const int EXPAND_INCREMENT = 20;
        const decimal ZeroAmount = 0m;
        bool FormExpanded = false;
        bool CardPayment = false;
        
        // Declaration of gloal string constants
        const string NOT_AVAILABLE_STRING = "N/A";
        const string TRANSACTION_END_STRING = "==========================================;";
        const string ERROR_VALID_NUMBER = "Please Enter Valid Number";
        const string ERROR_GREATER_NUMBER = "Please Enter Amount Greater than Total Amount";

        //Declaration of public get privat set variables
        public static bool IsOrderComplete { get; private set; } = false;
        public static bool IsOrderCancel { get; private set; } = false;


        /* 
         * Handles the Form Load event which sets order
         * confirmation page to initial stage
         */
        private void OrderConfirmationForm_Load(object sender, EventArgs e)
        {

            // Change the form size
            this.Size = new Size(FORM_PAYMENT_WIDTH, FORM_PAYMENT_HEIGHT);

            IsOrderComplete = false;
            IsOrderCancel = false;
            FormExpanded = false;
            CardPayment = false;

            CashPaymentGroupBox.Visible = false;
            ErrorLabel.Visible = false;

            // Dispalys the Price details from the main form
            TotalAmountValueLabel.Text = MainForm.TotalCartPrice.ToString("C2");
            DateValueLabel.Text = MainForm.CurrentDate.ToString();
            TimeValueLabel.Text = MainForm.CurrentTime.ToString();
            TransactionNumberValueLabel.Text = MainForm.TransactionNumber.ToString();
            // Change focus
            CustomerNameTextBox.Focus();
        }

        /* 
         * Handles the Form Load event which sets order
         * confirmation page to initial stage
         */
        private void CancelButton_Click(object sender, EventArgs e)
        {
            // promt user for confirmation
            string InfoMessage = "Are you sure you want to cancel the Order? \n\n All the order data will be lost!";
            if (MessageBox.Show(InfoMessage, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                IsOrderCancel = true;
                // close the form
                this.Close();
            }
        }

        /* 
         * Handles the Back button event which hides the form
         */
        private void BackButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
            {
                CustomerNameTextBox.Focus();
            }
            else if(String.IsNullOrWhiteSpace(CustomerContactTextBox.Text))
            {
                CustomerContactTextBox.Focus();
            }
            else
            {
                OrderCompleteButton.Focus();
            }
                // hide the form
                this.Hide();
        }

        /* 
         * Handles the Clear button event which clears the form
         */
        private void ClearButton_Click(object sender, EventArgs e)
        {
            CustomerNameTextBox.Text = string.Empty;
            CustomerContactTextBox.Text = string.Empty;
            CustomerNameTextBox.Focus();
        }

        /* 
         * Handles the Compete button event which Completes the order successfully
         */
        private void CompleteButton_Click(object sender, EventArgs e)
        {
            //Field variables
            string CustomerName, CustomerContact, InfoMessage;
            //Extract custumer name details if availabel
            if(!String.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
            {
                CustomerName = CustomerNameTextBox.Text;
            }
            else
            {
                CustomerName = NOT_AVAILABLE_STRING;
            }
            //Extract custumer number details if availabel
            if (!String.IsNullOrWhiteSpace(CustomerContactTextBox.Text))
            {
                CustomerContact = CustomerContactTextBox.Text;
            }
            else
            {
                CustomerContact = NOT_AVAILABLE_STRING;
            }

            //Promt user for confirmation

            if (CardPayment)
            {
                InfoMessage = "Is the card payment successfull?\n";
            }
            else
            {
                InfoMessage = "Are you sure you want to complete this order?";
            }

            if (MessageBox.Show(InfoMessage, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //Write the order data into the transaction file
                try
                {
                    StreamWriter FileWriter;
                    string FileName = MainForm.TRANSACTION_FILE;

                    //open file
                    FileWriter = File.AppendText(FileName);

                    // write data into the file
                    FileWriter.WriteLine(MainForm.TransactionNumber);
                    FileWriter.WriteLine(MainForm.CurrentDate);
                    FileWriter.WriteLine(MainForm.CurrentTime);
                    FileWriter.WriteLine(MainForm.TotalCartPrice);
                    FileWriter.WriteLine(MainForm.TotalCartItems);
                    FileWriter.WriteLine(CustomerName);
                    FileWriter.WriteLine(CustomerContact);
                    // Loopt through the cart list and write in the file
                    foreach (string Entry in MainForm.CartList)
                    {
                        FileWriter.WriteLine(Entry);
                    }

                    FileWriter.WriteLine(TRANSACTION_END_STRING);

                    // close the file
                    FileWriter.Close();
                    // set flag
                    IsOrderComplete = true;
                    // promt user on success
                    MessageBox.Show("Order Completed Successfully!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    //promt user on error occured
                    MessageBox.Show("Error writing transaction data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }

        }

        /* 
         * Handles the Cash button click event which expands form
         * to accept cash payment
         */
        private void CashButton_Click(object sender, EventArgs e)
        {
            CashPaymentGroupBox.Visible = true;
            ReceivedCashTextBox.Focus();
            OrderCompleteButton.Enabled = false;
            CardPayment = false;

            if (!FormExpanded)
            {
                //Expand form 
                IncreaseFormWidth();
            }
            BalanceAmountValueLabel.Text = ZeroAmount.ToString("C2");
            ReceivedCashTextBox.Text = "";
        }

        /* 
         * Function to calculate the balance amount to be give to the customer
         */
        private void CalculateBalance()
        {
            //Field variables
            decimal ReceivedAmount, BalanceAmount;
            decimal TotalAmount = MainForm.TotalCartPrice;

            //Extract the inputed customer amount
            if (decimal.TryParse(ReceivedCashTextBox.Text, out ReceivedAmount))
            {
                if(ReceivedAmount >= TotalAmount)
                {
                    //Calcualte the balance amount and diplay it
                    ErrorLabel.Visible = false;
                    OrderCompleteButton.Enabled = true;
                    BalanceAmount = ReceivedAmount - TotalAmount;
                    BalanceAmountValueLabel.Text = BalanceAmount.ToString("C2");
                }
                else
                {
                    //Make error message visable
                    ErrorLabel.Text = ERROR_GREATER_NUMBER;
                    ErrorLabel.Visible = true;
                    OrderCompleteButton.Enabled = false;
                    BalanceAmountValueLabel.Text = ZeroAmount.ToString("C2");
                }
            }
            else
            {
                ErrorLabel.Text = ERROR_VALID_NUMBER;
                ErrorLabel.Visible = true;
                OrderCompleteButton.Enabled = false;
                BalanceAmountValueLabel.Text = ZeroAmount.ToString("C2");

                // Change Focus to Received Cash text box to edit the invalid Quantity
                ReceivedCashTextBox.Focus();
                ReceivedCashTextBox.SelectAll();
            }
        }
        /* 
         * Handles the Card button click event which will allow the user to accept card payment
         */
        private void CardButton_Click(object sender, EventArgs e)
        {
            CardPayment = true;
            CashPaymentGroupBox.Visible = false;

            if (FormExpanded)
            {
                DecreaseFormWidth();
            }

            // Reset te system to login window screen
            CompleteButton_Click(sender, e);
        }

        /* 
        * Function to increase form width
        */
        private void IncreaseFormWidth()
        {
            for (int i = FORM_PAYMENT_WIDTH; i < FORM_CASH_WIDTH; i += EXPAND_INCREMENT)
            {
                this.Size = new Size(i, FORM_PAYMENT_HEIGHT);
                this.Update();
                System.Threading.Thread.Sleep(1);
            }
            FormExpanded = true;
        }
        /* 
        * Function decrease form width
        */
        private void DecreaseFormWidth()
        {
            for (int i = FORM_CASH_WIDTH; i > FORM_PAYMENT_WIDTH; i -= EXPAND_INCREMENT)
            {
                this.Size = new Size(i, FORM_PAYMENT_HEIGHT);
                this.Update();
                System.Threading.Thread.Sleep(1);
            }
            FormExpanded = false;
        }

        /* 
        * Check chang eevent to change the balance amount based on entered amount
        */
        private void ReceivedCashTextBox_TextChanged(object sender, EventArgs e)
        {
            CalculateBalance();
        }
    }
}
