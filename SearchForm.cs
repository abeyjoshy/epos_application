/*
 * -------------Galway Clothing EPOS Application------------------
 * ---------------------------------------------------------------
 * ------------------------Search Form----------------------------
 * ---------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace EPOS_Appilication
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
        }



        //Declaration of Global Constants
        const int FORM_SEARCH_WIDTH = 820;
        const int FORM_SEARCH_HEIGHT = 190;
        const int FORM_RESULT_HEIGHT = 485;
        const int EXPAND_INCREMENT = 20;

        //Fetch transaction file from the main form
        const string TRANSACTION_FILE = MainForm.TRANSACTION_FILE;

        // Global variables
        bool FormExpanded = false;
        bool DateFound = false;

        /* 
        * Search form load event handler
        */
private void SearchForm_Load(object sender, EventArgs e)
        {
            bool ResetSearch = true;
            // clear the UI
            ClearData(ResetSearch);

        }

        /* 
        * Function to increase form height
        */
        private void IncreaseFormHeight()
        {
            for (int i = FORM_SEARCH_HEIGHT; i < FORM_RESULT_HEIGHT; i += EXPAND_INCREMENT)
            {
                this.Size = new Size(FORM_SEARCH_WIDTH, i);
                this.Update();
                System.Threading.Thread.Sleep(1);
            }
            FormExpanded = true;
        }
        /* 
        * Function decrease form height
        */
        private void DecreaseFormHeight()
        {
            for (int i = FORM_RESULT_HEIGHT; i > FORM_SEARCH_HEIGHT; i -= EXPAND_INCREMENT)
            {
                this.Size = new Size(FORM_SEARCH_WIDTH, i);
                this.Update();
                System.Threading.Thread.Sleep(1);
            }
            FormExpanded = false;
        }
        /* 
        * Function that handel transaction number radio button check change event
        */
        private void SearchByTransactionNumberRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // Checks is the search by transaction number is checked
            if (SearchByTransactionNumberRadioButton.Checked == true)
            {
                // Change UI visibility
                EnterTransactionLabel.Visible = true;
                EnterDateLabel.Visible = false;
            }
        }
        
        /* 
         * Function that handel Date radio button check change event
         */
        private void SearchByDateRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // Checks is the search by date is checked
            if (SearchByDateRadioButton.Checked == true)
            {
                // Change UI visibility
                EnterDateLabel.Visible = true;
                EnterTransactionLabel.Visible = false;
            }
        }
        /* 
         * Function that handel search button click event
         */
        private void SearchButton_Click(object sender, EventArgs e)
        {
            //Field variable
            int TransactionNumber;
            // read search content
            string SearchContent = SearchTextBox.Text;

            // check if the content is not blank
            if (!String.IsNullOrWhiteSpace(SearchContent))
            {
                // check if transaction number option is checked
                if (SearchByTransactionNumberRadioButton.Checked)
                {
                    if (int.TryParse(SearchContent, out TransactionNumber))
                    {
                        // Search the Transaction number
                        SearchTransactionNumber(TransactionNumber.ToString());
                    }
                    else
                    {
                        //promt user for valid email
                        MessageBox.Show("Please enter valid transaction number", "Valid Transaction Number Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        SearchTextBox.Focus();
                        SearchTextBox.SelectAll();
                    }
                        
                }
                // check if the email option is checked
                if (SearchByDateRadioButton.Checked)
                {
                    if (SearchContent.Contains("/"))
                    {
                        // search the email
                        SearchDate(SearchContent);
                    }
                    else
                    {
                        //promt user for valid email
                        MessageBox.Show("Please enter valid date format in DD/MM/YYYY", "Valid Date Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        SearchTextBox.Focus();
                        SearchTextBox.SelectAll();
                    }
                }
            }
            else
            {
                string InfoMessage;
                if (SearchByDateRadioButton.Checked)
                {
                    InfoMessage = "Please Enter the Date to Search!";
                }
                else
                {
                    InfoMessage = "Please Enter the Transaction Number to Search!";
                }
                //promt user to enter input
                MessageBox.Show(InfoMessage, "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                SearchTextBox.Focus();
            }
            
        }

        /* 
         * Function that Search the data content in the transaction file
         */
        private void SearchDate(string Date)
        {
            // Field variables
            string CurrentDate, CurrentTransactionNumber, InfoMessage, DataString;
            bool ResetSearch = false;
            DateFound = false;
            int Count = 0;

            //clear the list box
            SearchResultListBox.Items.Clear();

            try
            {
                //open file
                StreamReader InputFile = File.OpenText(TRANSACTION_FILE);

                while (!InputFile.EndOfStream)
                {
                    // read transaction number
                    CurrentTransactionNumber = InputFile.ReadLine();
                    // read date
                    CurrentDate = InputFile.ReadLine();
                    // check if date matchs
                    if (CurrentDate.Equals(Date))
                    {
                        // increment count
                        Count++;
                        // sets the flag
                        DateFound = true;
                        SearchResultListBox.Items.Add(CurrentTransactionNumber);
                        if (Count == 1)
                        {
                            //display the details of 1st transaction number
                            SearchTransactionNumber(CurrentTransactionNumber);
                            SearchResultListBox.SelectedIndex = 0;
                        }
                    }
                    // skip to the next transaction data
                    do
                    {
                        DataString = InputFile.ReadLine();
                        if (DataString.EndsWith("=;"))
                        {
                            break;
                        }
                    } while (true);
                }

                // close the file
                InputFile.Close();

                if(DateFound)
                {
                    //change list box visibility
                    CompanyLogoPictureBox.Visible = false;
                    TransactionNumbersResultLabel.Visible = true;
                    SearchResultListBox.Visible = true;
                }
                else
                {
                    //change list box visibility
                    CompanyLogoPictureBox.Visible = true;
                    TransactionNumbersResultLabel.Visible = false;
                    SearchResultListBox.Visible = false;
                    //promt user if no matching record found
                    InfoMessage = "Transaction Details for the date: " + Date + " not found!";
                    MessageBox.Show(InfoMessage, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //reset teh UI
                    ClearData(ResetSearch);
                    SearchTextBox.SelectAll();
                }
            }
            catch (Exception ex)
            {
                // promt user if any error occured
                MessageBox.Show("Error Accessing Transaction Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ClearData(ResetSearch);
            }
        }

        /* 
         * Function that handel transaction number search event 
         */
        private void SearchTransactionNumber(string TransactionNumber)
        {
            // field variables
            bool TransactionNumberFound = false;
            bool ResetSearch = false;
            string CurrentTransactionNumber;
            decimal TotalAmount;
            string Orderline, InfoMessage;

            try
            {
                // open file
                StreamReader InputFile = File.OpenText(TRANSACTION_FILE);

                while (!InputFile.EndOfStream)
                {
                    // read transaction number
                    CurrentTransactionNumber = InputFile.ReadLine();

                    if (CurrentTransactionNumber.Equals(TransactionNumber))
                    {
                        TransactionNumberFound = true;
                        // Enable/Disable UI controls
                        SearchButton.Enabled = false;
                        SearchTextBox.Enabled = false;
                        SearchByDateRadioButton.Enabled = false;
                        SearchByTransactionNumberRadioButton.Enabled = false;
                        CartDataListBox.Items.Clear();

                        if (DateFound)
                        {
                            // select the transaction number
                            SearchResultListBox.Focus();
                        }
                        else
                        {
                            // clear the UI
                            ClearButton.Focus();
                        }
                        if (!FormExpanded)
                        {
                            // expand the UI
                            IncreaseFormHeight();
                        }

                        SearchResultGroupBox.Visible = true;

                        // Read transaction data and display it in the UI
                        TransactionNumberValueLabel.Text = TransactionNumber;
                        DateValueLabel.Text = InputFile.ReadLine();
                        TimeValueLabel.Text = InputFile.ReadLine();
                        TotalAmount = decimal.Parse(InputFile.ReadLine());
                        TotalAmountValueLabel.Text = TotalAmount.ToString("C0");
                        NumberOfItemsValueLabel.Text = InputFile.ReadLine();
                        CustomerNameValueLabel.Text = InputFile.ReadLine();
                        CustomerContactValueLabel.Text = InputFile.ReadLine();
                        do
                        {
                            Orderline = InputFile.ReadLine();

                            if(Orderline.EndsWith("=;"))
                            {
                                break;
                            }
                            CartDataListBox.Items.Add(Orderline);
                        }
                        while (true);

                    }
                }
                // close the file
                InputFile.Close();

                if (!TransactionNumberFound)
                {
                    //promt user if no record found
                    InfoMessage = "Transaction Number: " + TransactionNumber + " details not found!";
                    MessageBox.Show(InfoMessage, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //reset Ui
                    ClearData(ResetSearch);
                    SearchTextBox.SelectAll();
                }
            }
            catch(Exception ex)
            {
                //promt user if no record found
                MessageBox.Show("Error Accessing Transaction Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ClearData(ResetSearch);
            }

        }

        /* 
        * Function to clear the UI
        */
        private void ClearData(bool ResetSearch)
        {
            //Rest the UI controls and visibility
            SearchTextBox.Focus();
            TransactionNumbersResultLabel.Visible = false;
            SearchResultListBox.Items.Clear();
            SearchResultListBox.Visible = false;
            CompanyLogoPictureBox.Visible = true;
            SearchButton.Enabled = true;
            SearchByDateRadioButton.Enabled = true;
            SearchByTransactionNumberRadioButton.Enabled = true;
            SearchTextBox.Enabled = true;
            if (ResetSearch)
            {
                EnterDateLabel.Visible = false;
                SearchByDateRadioButton.Checked = false;
                EnterTransactionLabel.Visible = true;
                SearchByTransactionNumberRadioButton.Checked = true;
                SearchTextBox.Text = "";
                SearchTextBox.Focus();
            }
            SearchResultGroupBox.Visible = false;

            // Change form size
            if (FormExpanded)
            {
                // Decrease from size
                DecreaseFormHeight();
                FormExpanded = false;
            }
            else
            {
                this.Size = new Size(FORM_SEARCH_WIDTH, FORM_SEARCH_HEIGHT);
            }
        }
        private void ClearButton_Click(object sender, EventArgs e)
        {
            bool ResetSearch = true;
            ClearData(ResetSearch);
        }
        /* 
        * Handles the close button click event
        */
        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /* 
         * Function that change event in the search list box
         */
        private void SearchResultListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string CurrentTransactionNumber;
            if(DateFound)
            {
                CurrentTransactionNumber = SearchResultListBox.SelectedItem.ToString();
                SearchTransactionNumber(CurrentTransactionNumber);
            }
        }
    }
}
