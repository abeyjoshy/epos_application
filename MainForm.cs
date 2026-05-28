/*
* Student Details:
* Name: Abey Joshy
* Student ID: 25238482
* Email: a.joshy2@universityofgalway.ie
* Date: 18/12/2025
* Assignment Number: 4
* Assignment: Galway Clothing EPOS Appilication
* 
* ---------------------------------------------------------------
* -------------Galway Clothing EPOS Application------------------
* ---------------------------------------------------------------
* ------------------------Main Form------------------------------
* ---------------------------------------------------------------
* This is a EPOS (Electronic Point of Sale) appilication which is 
* designed for Galway Clothing a retail outlet in Galway, Ireland.
* This appilication helps the store staff to record and maintain the 
* Sale record and it keeps recored of both cash and card payment.
* The appilication also helps to generate stock report, sales report
* and keep track of the realtime stock details and alert the staff if
* the availabel quantity becomes below a threshold (6 nos). The 
* appilication also helps the staff to search and retrive the transaction
* history of past orders.
*/

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace EPOS_Appilication
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Declaration of global constants
        private const string LOGIN_PASSWORD = "ILuvVisualC#";
        private const int QUANTITY_THRESHOLD = 5;
        private const string TOTAL_STRING = "TOTAL  : ";
        private const string FORM_TITLE = "Galway Clothing EPOS System";
        const string LineSeperator = "===========================================================";

        // Declaration of file paths
        private const string PRODUCT_NAME_FILE = "ProductNameData.txt";
        private const string PRODUCT_CODE_FILE = "ProductCodeData.txt";
        private const string PRODUCT_SIZE_NAME_FILE = "ProductSizeData.txt";
        private const string PRODUCT_SIZE_CODE_FILE = "ProductSizeCodeData.txt";
        private const string PRODUCT_PRICE_FILE = "ProductPriceData.txt";
        private const string PRODUCT_QUANTITY_FILE = "ProductStockData.txt";
        public const string TRANSACTION_FILE = "GCTransactionFile.txt";

        // Declaration of global variables
        private int LoginAttempt = 3;
        private string LoginName;
        private bool OrderGeneratedFlag = false;
        private bool StockChanged = false;
        private bool CartEmpty = true;
        private int NumberOfProducts, NumberOfSize;

        //Declaration of Global Arrays
        private string[] ProductNameData;
        private string[] ProductCodeData;
        private string[] ProductSizeNameData;
        private string[] ProductSizeCodeData;
        private decimal[,] ProductPrizeData;
        private int[,] ProductStockData;
        private int[,] OpeningProductStockData;
        private int[,] OrderStartStockData;

        //Declaration of global shared variables
        public static int TotalCartItems { get; private set; }
        public static decimal TotalCartPrice { get; private set; }
        public static string TransactionNumber { get; private set; }
        public static string CurrentDate { get; private set; }
        public static string CurrentTime { get; private set; }

        //Declaration of global Lists
        List<Label> QuantityLeftLabel = new List<Label>();
        List<int> CartQuantity = new List<int>();
        List<decimal> CartPrice = new List<decimal>();
        List<int> CartProductIndex = new List<int>();
        List<int> CartSizeIndex = new List<int>();
        //List<string> CartList = new List<string>();
        
        //Declaration of global shared list
        public static List<string> CartList { get; private set; } = new List<string>();

        /* 
         * Handles the Form Load event which sets the appilication 
         * for initial setup
         */
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Set the UI to login window
            SetToLoginState();

            // Adding the rage of quantity left labels
            QuantityLeftLabel.AddRange(new Label[] { FirstSizeQuantityLabel, SecondSizeQuantityLabel, ThirdSizeQuantityLabel, FourthSizeQuantityLabel, FivethSizeQuantityLabel });
        }

        /* 
         * Function to set the UI to login windows state
         */
        private void SetToLoginState()
        {
            // Change the form size
            this.Size = new Size(550, 450);

            // Sets the form title
            this.Text = FORM_TITLE;

            //Reset variables
            LoginName = "";
            OrderGeneratedFlag = false;
            LoginUsernameTextBox.Text = "";
            LoginPasswordTextBox.Text = "";

            //Change UI visibility
            UserInputPanel.Visible = false;
            CartGroupBox.Visible = false;
            ButtonPanel.Visible = false;
            WelcomeNoteLabel.Visible = false;
            LoginGroupBox.Visible = true;

            // Change UI items locationand focus
            LoginGroupBox.Location = new Point(142, 48);
            LoginUsernameTextBox.Focus();
            
        }

        /* 
         * Handles Exit button click event from the login window which
         * closes the appilication
         */
        private void LoginExitButton_Click(object sender, EventArgs e)
        {
            // Closes the appilication
            this.Close();
        }

        /* 
         * Handles login button click event from the login window which
         * check the username and password and proceed wiht login function
         */
        private void LoginButton_Click(object sender, EventArgs e)
        {
            // Decelaration of field variable
            string LoginPassword;
            bool DataFetchStatus;

            // Read login credentials from the user
            LoginName = LoginUsernameTextBox.Text;
            LoginPassword = LoginPasswordTextBox.Text;

            // Checks if the login name is not blank
            if (!String.IsNullOrWhiteSpace(LoginName))
            {
                // Checks if the login password is blank
                if (!String.IsNullOrWhiteSpace(LoginPassword))
                {
                    // Decrement login attempt
                    LoginAttempt--;

                    // Checks if the password matches
                    if (LoginPassword.Equals(LOGIN_PASSWORD))
                    {
                        // Reset the login attempt counter
                        LoginAttempt = 0;

                        // Get the list box data from the test file
                        DataFetchStatus = GetMainListBoxData();

                        // If the list box data fetched successfully
                        if (DataFetchStatus)
                        {
                            // Set the UI to user input window
                            SetToUserInputState(LoginName);

                            //Copy Quantity array working copy
                            Copy2DArray(ProductStockData, ref OpeningProductStockData);
                        }
                        else
                        {
                            // Set the UI to login state
                            SetToLoginState();
                        }
                    }
                    else
                    {
                        // Check if login attempet is exceeded
                        if (LoginAttempt > 0)
                        {
                            // Promt the user about wrong password and the attempt left
                            MessageBox.Show("You have entered wrong password.\n\n Attempt Left: " + LoginAttempt, "Wrong Password", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            // Change the focus to login password text box
                            LoginPasswordTextBox.Focus();
                            LoginPasswordTextBox.SelectAll();
                        }
                        else
                        {
                            // Promt user that password is wrong and attempte exeeded
                            MessageBox.Show("You have reached maximum login attempt.\n\n The Appilication will close now!", "Wrong Password", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            // Closes the appilication
                            this.Close();
                        }
                    }
                }
                else
                {
                    // Promt user to enter pawwsord if it was empty
                    MessageBox.Show("Please enter password", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    // Change the focus to password textbox
                    LoginPasswordTextBox.Focus();
                }
            }
            else
            {
                // Promt user to enter name if it was empty
                MessageBox.Show("Please enter name", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Change the focus to name textbox
                LoginUsernameTextBox.Focus();
            }
        }

        /* 
        * Function to set the UI to User Input state
        */
        private void SetToUserInputState(string LoginName)
        {
            // Change the form size
            this.Size = new Size(780, 530);

            // Change the form title with username
            this.Text = "GC EPOS User: " + LoginName;

            // Sets the welcom message
            WelcomeNoteLabel.Text = "Welcome " + LoginName + "!";

            // Reset flags
            OrderGeneratedFlag = false;
            CartEmpty = true;

            // Change UI Visibility
            LoginGroupBox.Visible = false;
            WelcomeNoteLabel.Visible = true;
            ButtonPanel.Visible = true;
            UserInputPanel.Visible = true;
            QuantityStatusLabel.Visible = false;
            CartGroupBox.Visible = false;

            //Disbale/Enable Buttons
            if(StockChanged == true)
            {
                SalesReportButton.Enabled = true;
            }
            else
            {
                SalesReportButton.Enabled = false;
            }

            // Reset visibility of quantity left label
            foreach (var label in QuantityLeftLabel)
            {
                label.Visible = false;
            }

            // Populate the profuct and size list box data with default products and sizes
            PopulateListBoxData(ProductNameListBox, ProductNameData, ProductCodeData, NumberOfProducts);
            PopulateSizeListBoxData(ProductSizePriceListBox, ProductSizeNameData, ProductSizeCodeData, NumberOfSize);
            
            // Reset the UI controls to the default
            UserInputPanel.Enabled = true;
            ProductNameListBox.SelectedIndex = -1;
            ProductSizePriceListBox.SelectedIndex = -1;
            QuantityTextBox.Text = "0";
            SearchProductTextBox.Text = "";

            // Change UI items location and focus to default
            WelcomeNoteLabel.Location = new Point(220, 350);
            ProductNameListBox.Focus();
        }

        /* 
        * Function to load a one dimentional array data from file
        */
        private int Load1Ddata(string FileName, ref string[] Array)
        {
            //Declaration of field variable 
            int ArrayLength;
            string[] AllLines;
            try
            {
                //Read all lines from the specified file
                AllLines = File.ReadAllLines(FileName);
                //calculate array length
                ArrayLength = AllLines.Length;
                //set size of the passed array dynamically based on the data from file
                Array = new string[ArrayLength];
                //copy array data
                Array = AllLines;

                //return the array length as the return value
                return ArrayLength;
            }
            catch (Exception ex)
            {
                //handle any exceptions if any issues in accessing data from file
                MessageBox.Show("Error Accessing Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return -1;
            }
        }

        /* 
        * Function to load two dimentional array data price of the products
        */
        private decimal[,] Load2DDecimalData(string FileName, int RowCount, int ColumnCount)
        {
            //decelaration of field variable arrays
            decimal[,] DataArray;
            string[] AllLines, oneRow;
            char Delimiter = ',';
            try
            {
                //Read all lines from the specified file
                AllLines = File.ReadAllLines(FileName);
                //set size of the array
                DataArray = new decimal[RowCount, ColumnCount];
                //read all the values in row and columns and copy it into the 2d array
                for (int i = 0; i < AllLines.Length && i < RowCount; i++)
                {
                    oneRow = AllLines[i].Split(Delimiter);
                    for (int j = 0; j < oneRow.Length && j < ColumnCount; j++)
                    {
                        DataArray[i, j] = decimal.Parse(oneRow[j]);
                    }
                }
                //retun the 2d array
                return DataArray;
            }
            catch (Exception ex)
            {
                //handle any exceptions if any issues in accessing data from file
                MessageBox.Show("Error Accessing Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return null;
            }
        }

      /* 
       * Function to load two dimentional array data for the stock of the products
       */
        private int[,] Load2DIntData(string FileName, int RowCount, int ColumnCount)
        {
            // Declaration of field variable arrays
            string[] AllLines, oneRow;
            int[,] DataArray;
            char Delimiter = ',';
            try
            {
                //Read all lines from the specified file
                AllLines = File.ReadAllLines(FileName);
                //set size of the array
                DataArray = new int[RowCount, ColumnCount];
                //read all the values in row and columns and copy it into the 2d array
                for (int i = 0; i < AllLines.Length && i < RowCount; i++)
                {
                    oneRow = AllLines[i].Split(Delimiter);
                    for (int j = 0; j < oneRow.Length && j < ColumnCount; j++)
                    {
                        DataArray[i, j] = int.Parse(oneRow[j]);
                    }
                }
                //retun the 2d array
                return DataArray;
            }
            catch (Exception ex)
            {   
                //handle any exceptions if any issues in accessing data from file
                MessageBox.Show("Error Accessing Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return null;
            }
        }

        /* 
        * Function to populate product list box data
        */
        private void PopulateListBoxData(ListBox ListBox, string[] ListArray1, string[] ListArray2, int ListLimit)
        {
            // clear the list box
            ListBox.Items.Clear();
            // loop througth all the list data and it to the lsit box
            for (int i = 0; i < ListLimit; i++)
            {
                ListBox.Items.Add(ListArray1[i] + "\t\t" + ListArray2[i]);
            }
        }


        /* 
        * Function to populate product list box data
        */
        private void PopulateSizeListBoxData(ListBox ListBox, string[] ListArray1, string[] ListArray2, int ListLimit)
        {
            string TabSpace;
            // clear the list box
            ListBox.Items.Clear();

            // loop througth all the list data and it to the lsit box
            for (int i = 0; i < ListLimit; i++)
            {
                // Use tab space according to te string length to align in the UI window
               if(ListArray1[i].Length>9)
                {
                    TabSpace = "\t";
                }
               else
                {
                    TabSpace = "\t\t";
                }
                ListBox.Items.Add(ListArray1[i] + TabSpace + ListArray2[i] + " Price");
            }
        }

        /* 
         * Handles exit button click event which closes the appilication
         */
        private void ExitButton_Click(object sender, EventArgs e)
        {
            string InfoMessage;
            // Format messsage to the user befor logout
            if (!CartEmpty)
            {
                InfoMessage = "Are you sure you want to Exit? \n\n All the data of the unsaved order will be lost!\n";
            }
            else
            {
                InfoMessage = "Are you sure you want to Exit?\n";
            }
            // Promt for confirmation for the logout
            if (MessageBox.Show(InfoMessage, "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //WriteStockData(ProductStockData, PRODUCT_QUANTITY_FILE);
                this.Close();
            }
        }

        /* 
         * Handles search button click event which opens a new form for the search
         */
        private void SearchButton_Click(object sender, EventArgs e)
        {
            //Initilize the search form
            SearchForm MySearchForm = new SearchForm();
            //Open the search form 
            MySearchForm.ShowDialog();
        }

        /* 
         * Handles Logout button click event which will 
         * set the UI to login window and signout from the apilicaiton
         */
        private void LogoutBbutton_Click(object sender, EventArgs e)
        {
            //declaration of field variable
            string InfoMessage;

            // Format messsage to the user befor logout
            if (!CartEmpty)
            {
                InfoMessage = "Are you sure you want to logout? \n\n All the data of order will be lost!\n";
            }
            else
            {
                InfoMessage = "Are you sure you want to logout?\n";
            }
            // Promt for confirmation for the logout
            if (MessageBox.Show(InfoMessage, "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Reset te system to login window screen
                SetToLoginState();
            }
        }

        /* 
         * Handles Clear button click event which will clear all the user input
         * data specific to the presernt windows
         */
        private void ClearButton_Click(object sender, EventArgs e)
        {
            //Field variable
            string InfoMessage;

            if (CartGroupBox.Visible == true)
            {
                // Format the message to user
                InfoMessage = "Are you sure you want to clear the Order details? \n\n All the selected data will be lost!";

                // Promt the message to user for cancel confirmation
                if (MessageBox.Show(InfoMessage, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Reset the system to the first state
                    SetToUserInputState(LoginName);
                    
                    //Reset Stock array working copy
                    Copy2DArray(OrderStartStockData, ref ProductStockData);
                }
            }
            else
            {
                // Reset the system to the first state
                SetToUserInputState(LoginName);
            }
            
        }

        /* 
         * Handles Add button click event which will add the selected product to the cart
         * and also updates the quantity details
         */
        private void AddButton_Click(object sender, EventArgs e)
        {
            //field variables
            int SelectedProductNameIndex, SelectedProductSizePriceIndex, ProductQuantity, LeftQuantity;
            string CartItem, MessageInfo;
            decimal TotalPrice, ProductPrice;
            //Check is any items in the cart
            if (CartGroupBox.Visible == false)
            {
                //Copy Quantity array working copy
                Copy2DArray(ProductStockData, ref OrderStartStockData);
            }

            //Find the selected index of the product based on the product name
            string SelectedProduct = ProductNameListBox.SelectedItem.ToString();
            string selectedProductName = SelectedProduct.Split('\t')[0];
            // Find original index of the product
            SelectedProductNameIndex = Array.IndexOf(ProductNameData, selectedProductName);
            SelectedProductSizePriceIndex = ProductSizePriceListBox.SelectedIndex;

            if (SelectedProductNameIndex != -1)
            {
                if (SelectedProductSizePriceIndex != -1)
                {
                    // Read the Quantity entered and check if its greater than zero.
                    if (int.TryParse(QuantityTextBox.Text, out ProductQuantity))
                    {
                        if (ProductQuantity > 0)
                        {
                            //check the quantity left for the item
                            LeftQuantity = ProductStockData[SelectedProductNameIndex, SelectedProductSizePriceIndex];
                            
                            if(ProductQuantity<=LeftQuantity)
                            {
                                //Find the product price
                                ProductPrice = ProductPrizeData[SelectedProductNameIndex, SelectedProductSizePriceIndex];
                                TotalPrice = ProductQuantity * ProductPrice;
                                //Add the item to the cart
                                CartItem = ProductNameData[SelectedProductNameIndex] + "\t" + ProductCodeData[SelectedProductNameIndex] + "\t" + ProductSizeCodeData[SelectedProductSizePriceIndex]  + "\t" + ProductPrice.ToString("C2") + "\tX " + ProductQuantity + "\t: " + TotalPrice.ToString("C2");
                                AddToCart(CartItem, TotalPrice, ProductQuantity, SelectedProductNameIndex, SelectedProductSizePriceIndex);
                                //Update the quantity from the live stock
                                RemoveQuantity(SelectedProductNameIndex, SelectedProductSizePriceIndex, ProductQuantity);
                                ClearUserInput();
                            }
                            else if(LeftQuantity < 1)
                            {
                                MessageInfo = "Sorry! "+ ProductNameData[SelectedProductNameIndex] + " with size: " + ProductSizeNameData[SelectedProductSizePriceIndex] + " is Out of Stock";
                                // Show message to the user for entering a quantity greater than zero
                                MessageBox.Show(MessageInfo, "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ProductSizePriceListBox.Focus();
                                QuantityTextBox.Text = LeftQuantity.ToString();
                            }
                            else
                            {
                                MessageInfo = "Only " + LeftQuantity + " left for the item " + ProductNameData[SelectedProductNameIndex] + " with size: " + ProductSizeNameData[SelectedProductSizePriceIndex];
                                // Show message to the user for entering a quantity greater than zero
                                MessageBox.Show(MessageInfo, "Quantity Low", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                QuantityTextBox.Focus();
                                QuantityTextBox.Text = LeftQuantity.ToString();
                            } 
                        }
                        else
                        {
                            // Show message to the user for entering a quantity greater than zero
                            MessageBox.Show("Please enter a Quantity greater than zero", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            QuantityTextBox.Focus();
                            QuantityTextBox.SelectAll();
                        }
                    }
                    else
                    {
                        // Show message to the user for entering a valid number for Quantity
                        MessageBox.Show("Please enter a valid number for Quantity", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        QuantityTextBox.Focus();
                        QuantityTextBox.SelectAll();
                    }
                }
                else
                {
                    // Show message to the user for selecting an Equipment
                    MessageBox.Show("Please select a size", "Size Needed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    ProductNameListBox.Focus();
                }
            }
            else
            {
                // Show message to the user for selecting an Equipment
                MessageBox.Show("Please select a product", "Product Needed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ProductNameListBox.Focus();
            }

        }

        //Function to remove quantity from live stock data
        private void RemoveQuantity(int RowIndex, int ColIndex, int Quantity)
        {
            ProductStockData[RowIndex, ColIndex] -= Quantity;
        }

        //Function to add stock data to the live data
        private void AddQuantity(int RowIndex, int ColIndex, int Quantity)
        {
            ProductStockData[RowIndex, ColIndex] += Quantity;
        }

        /* 
         * Function to clear user selected input from the main window
         */
        private void ClearUserInput()
        {
            //Field variables
            ProductNameListBox.SelectedIndex = -1;
            ProductSizePriceListBox.SelectedIndex = -1;
            QuantityTextBox.Text = "0";

            //Reset the list box data
            PopulateSizeListBoxData(ProductSizePriceListBox, ProductSizeNameData, ProductSizeCodeData, NumberOfSize);
            //Reset the quantity alert list box
            foreach (var label in QuantityLeftLabel)
            {
                label.Visible = false;
            }
        }

        /* 
         * Function to Add the selected item to the cart and update the quantity data
         */
        private void AddToCart(string CartItem, decimal TotalPrice, int ProductQuantity, int ProductIndex, int SizeIndex)
        {
            // Add data to the initial stage and turn on the visibility
            if(CartEmpty)
            {
                CartEmpty = false;
                CartGroupBox.Visible = true;
                WelcomeNoteLabel.Visible = false;
                CartListBox.Items.Clear();
                TotalCartPrice = 0;
                TotalCartItems = 0;
            }
            
            // Add price and quantity to the cart and calculate total price in th cart
            CartQuantity.Add(ProductQuantity);
            CartPrice.Add(TotalPrice);
            CartProductIndex.Add(ProductIndex);
            CartSizeIndex.Add(SizeIndex);
            TotalCartPrice += TotalPrice;
            TotalCartItems += ProductQuantity;
            CartList.Add(CartItem);
            CartListBox.Items.Add(CartItem);
            CartTotalItemsLabel.Text = TotalCartItems.ToString() + " Items";
            CartTotalPriceLabel.Text = TOTAL_STRING + TotalCartPrice.ToString("C");
        }

        /* 
        * Function to copy 2D array
        */
        private void Copy2DArray(int[,] Array1, ref int[,] Array2)
        {
            int RowSize = Array1.GetLength(0);
            int ColumnSize = Array1.GetLength(1);

            Array2 = new int[RowSize, ColumnSize];

            for(int Row = 0; Row< RowSize; Row++)
            {
                for(int Col = 0; Col< ColumnSize; Col++)
                {
                    Array2[Row,Col] = Array1[Row, Col];
                }
            }
        }

        /* 
         * Handles product list select change event which checks executes 
         * when the selection in the equipment listbox is changed
         */
        private void ProductNameListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ProductNameListBox.SelectedIndex !=-1)
            {
                string SelectedProduct = ProductNameListBox.SelectedItem.ToString();
                string selectedProductName = SelectedProduct.Split('\t')[0];
                // Find original index of the product
                int SelectedProductIndex = Array.IndexOf(ProductNameData, selectedProductName);

                if (SelectedProductIndex!=-1)
                {
                    decimal[] SelectedProductPriceData = GetProductPriceData(SelectedProductIndex);

                    decimal[] SelectedProductStockData = GetProductStockData(SelectedProductIndex);
                    //Update product price
                    UpdateProductPrice(SelectedProductPriceData, SelectedProductStockData);
                }
            }
        }

        /* 
         * Function to update product price in the price list box
         * based on the input from the product list box
         */
        private void UpdateProductPrice(decimal[] PriceData, decimal[] StockData)
        {
            string TabSpace;
            int CurrentIndex = ProductSizePriceListBox.SelectedIndex;
            // clear the list box
            ProductSizePriceListBox.Items.Clear();
            //reset quantity alert label
            foreach (var label in QuantityLeftLabel)
            {
                label.Visible = false;
            }
            //Loop through all the availabel size
            for (int i = 0; i < NumberOfSize; i++)
            {
                if (ProductSizeNameData[i].Length > 9)
                {
                    TabSpace = "\t";
                }
                else
                {
                    TabSpace = "\t\t";
                }
                //Enable alert if the quantity is less than the threshold
                if (StockData[i]< QUANTITY_THRESHOLD)
                {
                    QuantityLeftLabel[i].Visible = true;
                    if(StockData[i]==0)
                    {
                        QuantityLeftLabel[i].Text = "Out of Stock";
                    }
                    else
                    {
                        QuantityLeftLabel[i].Text = StockData[i] + " left";
                    }   
                }
                ProductSizePriceListBox.Items.Add(ProductSizeNameData[i] + TabSpace + PriceData[i].ToString("C2"));
            }
            ProductSizePriceListBox.SelectedIndex = CurrentIndex;
        }

        /* 
         * Function to get price data of selected index product
         */
        private decimal[] GetProductPriceData(int Index)
        {
            if(Index!=-1)
            {
                //field variable
                decimal[] PriceData = new decimal[NumberOfSize];

                //Loop through the row of price data
                for (int i = 0; i < NumberOfSize; i++)
                {
                    //copy the price data
                    PriceData[i] = ProductPrizeData[Index, i];
                }

                return PriceData;
            }
            else
            {
                return null;
            }
        }

        /* 
         * Function to get stock data of selected index product
         */
        private decimal[] GetProductStockData(int Index)
        {
            //field variable
            decimal[] StockData = new decimal[NumberOfSize];

            //Loop through the row of price data
            for (int i = 0; i < NumberOfSize; i++)
            {
                //copy the price data
                StockData[i] = ProductStockData[Index, i];
            }

            return StockData;
        }

        /* 
         * Function to remove data from cart list
         */
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int SelectedIndex, RemoveQuantity, ProductIndex, SizeIndex;
            decimal RemovePrice;
            SelectedIndex = CartListBox.SelectedIndex;
            if (SelectedIndex != -1)
            {
                ProductIndex = CartProductIndex[SelectedIndex];
                SizeIndex = CartSizeIndex[SelectedIndex];
                RemoveQuantity = CartQuantity[SelectedIndex];
                RemovePrice = CartPrice[SelectedIndex];

                CartListBox.Items.RemoveAt(SelectedIndex);
                CartList.RemoveAt(SelectedIndex);
                CartQuantity.RemoveAt(SelectedIndex);
                CartPrice.RemoveAt(SelectedIndex);
                CartProductIndex.RemoveAt(SelectedIndex);
                CartSizeIndex.RemoveAt(SelectedIndex);

                //Reset the reduced quantity to the live data
                AddQuantity(ProductIndex, SizeIndex, RemoveQuantity);

                TotalCartItems -= RemoveQuantity;
                TotalCartPrice -= RemovePrice;

                CartTotalItemsLabel.Text = TotalCartItems.ToString() + " Items";
                CartTotalPriceLabel.Text = TOTAL_STRING + TotalCartPrice.ToString("C");

                //Update the quantity in the size list box
                ProductNameListBox_SelectedIndexChanged(sender, e);

                if (TotalCartItems == 0)
                {
                    SetToUserInputState(LoginName);
                }
            }
            else
            {
                // Show message to the user for selecting an cart item
                MessageBox.Show("Please select a Item to remove", "Item Needed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                CartListBox.Focus();
            }
        }

        /* 
         * Handles proceed button event handler with enable the user 
         * to enter customer details if required and complete the order
         */
        private void ProceedButton_Click(object sender, EventArgs e)
        {
            OrderConfirmationForm MyOrderConfirmationForm = new OrderConfirmationForm();

            if (!OrderGeneratedFlag)
            {
                //MyOrderConfirmationForm = new OrderConfirmationForm();
                // Fetch the current date
                CurrentDate = GetCurrentDate();
                // Fetch the current Time
                CurrentTime = GetCurrentTime();

                // Generate a unique random transaction number
                TransactionNumber = GetTransactionNumber();
            }

            if(TransactionNumber!=null)
            {
                //Opens order confirmation from to proceed with the order
                MyOrderConfirmationForm.ShowDialog();

                OrderGeneratedFlag = true;
                StockChanged = true;
            }
            else
            {
                // Reset the UI
                SetToUserInputState(LoginName);
            }

            // Checks id the order is complete
            if (OrderConfirmationForm.IsOrderComplete)
            {
                // Reset the UI
                SetToUserInputState(LoginName);
            }

            // Checks id the order is canceled
            if (OrderConfirmationForm.IsOrderCancel)
            {
                // Reset the UI
                SetToUserInputState(LoginName);

                //Reset Stock array working copy
                Copy2DArray(OrderStartStockData, ref ProductStockData);
            }
        }

        /* 
        * Function to get new unique transaction number
        */
        private string GetTransactionNumber()
        {
            // Field variable
            string TransactionNumber;

            // Random function
            Random Rand = new Random();

            try
            {
                // Open the transaction data file
                StreamReader InputFile = File.OpenText(TRANSACTION_FILE);
               
                // Loop which generates 8 digit random number
                // and check if it is unique from the transacton file
                do
                {
                    TransactionNumber = Rand.Next(10000000, 99999999).ToString();
                }
                while (!IsUniqueTransactionNumber(TransactionNumber, InputFile));

                // Return the unique new transaction number
                return TransactionNumber;

            }
            catch (Exception ex)
            {
                // Propmt if any file access error occured
                MessageBox.Show("Error Accessing Transaction Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return null;
            }
        }

        /* 
         * Function to check uniqueness of the transaction number
         */
        private bool IsUniqueTransactionNumber(string TransactionNumber, StreamReader InputFile)
        {
            // Field varables
            bool TransactionNumberFound = false;
            string CurrentTransactionNumber, InputLine;
            try
            {
                // Loop till the end of the file
                while (!InputFile.EndOfStream)
                {
                    // Read the Transaction number
                    CurrentTransactionNumber = InputFile.ReadLine();

                    // Checks is the generated Transaction numbe is equal to the current
                    // read transaction number
                    if (CurrentTransactionNumber.Equals(TransactionNumber))
                    {
                        // Set the flag
                        TransactionNumberFound = true;
                        break;
                    }
                    else
                    {
                        // Sets the flag
                        TransactionNumberFound = false;

                        do
                        {
                            InputLine = InputFile.ReadLine();
                            if (InputLine == null) break;

                        }
                        while (InputLine.EndsWith("=;"));
                    }
                }
                // close the file 
                InputFile.Close();
            }
            catch (Exception ex)
            {
                // Propmt if any file access error occured
                MessageBox.Show("Error Accessing Transaction Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Reset the system to user input state
                SetToUserInputState(LoginName);
            }
            return !TransactionNumberFound;
        }

        /* 
        * Function to get current date
        */
        private string GetCurrentDate()
        {
            string Date;
            DateTime CurrentTime = DateTime.Now;
            Date = CurrentTime.ToShortDateString();
            return Date;
        }

        /* 
         * Function to get current date
         */
        private string GetCurrentTime()
        {
            string Time;
            DateTime CurrentTime = DateTime.Now;
            Time = CurrentTime.ToLongTimeString();
            return Time;
        }

        /* 
         * Function to update stock data into file system
         */
        private void WriteStockData(int[,] ProductStockData, string FileName)
        {
            int RowSize, ColumnSize;
            string RowString = "";
            char Delimiter = ',';

            try
            {
                StreamWriter FileWriter;
                //open file
                FileWriter = File.CreateText(FileName);

                RowSize = ProductStockData.GetLength(0);
                ColumnSize = ProductStockData.GetLength(1);

                for(int i = 0; i < RowSize; i++)
                {
                    for(int j = 0; j < ColumnSize; j++)
                    {
                        RowString += ProductStockData[i, j];
                        if (j < ColumnSize - 1)
                        {
                            RowString += Delimiter;
                        }
                            
                    }
                    FileWriter.WriteLine(RowString);
                    RowString = "";
                }

                // close the file
                FileWriter.Close();

            }
            catch (Exception ex)
            {
                //promt user on error occured
                MessageBox.Show("Error writing stock data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetToUserInputState(LoginName);
            }
        }

        /* 
         * Function to generate the current stock report in to the text file.
         * The name of the file is based on teh time and date of generation
         */
        private void StockReportButton_Click(object sender, EventArgs e)
        {
            // Field Variables
            bool LowQuantityFlag = false;
            string ProductName, ProductCode, SizeCode, InfoMessage;
            int AvailabelQuantity;

            //Fetch current date and time
            DateTime CurrentTime = DateTime.Now;
            string Date = CurrentTime.ToString("dd-MM-yyyy");
            string Time = CurrentTime.ToString("HH-mm-ss");
            //File name allocation
            string ReportName = "Stock Report " + Date +" " +Time + ".txt";
            try
            {
                StreamWriter FileWriter;

                //open file
                FileWriter = File.AppendText(ReportName);

                //Write the Header for the stock report
                FileWriter.WriteLine("Date : " + Date + "\tGeneration Time : " + Time);
                FileWriter.WriteLine();
                FileWriter.WriteLine("Available Stocks :");
                FileWriter.WriteLine();
                FileWriter.Write("Products \t Code \t");

                //Loop thorught each sizes to set size header
                for (int i =0; i< ProductSizeCodeData.Length; i++)
                {
                    SizeCode = ProductSizeCodeData[i];
                    FileWriter.Write(SizeCode + "\t");
                }
                FileWriter.WriteLine();
                FileWriter.WriteLine(LineSeperator);

                //Loop thorugh each product
                for (int i = 0; i < ProductNameData.Length; i++)
                {
                    ProductName = ProductNameData[i];
                    ProductCode = ProductCodeData[i];

                    FileWriter.Write(ProductName + "\t\t" + ProductCode + "\t");

                    // Loop through each size
                    for (int j = 0; j < ProductSizeCodeData.Length; j++)
                    {
                        
                        AvailabelQuantity =  ProductStockData[i, j];

                        if(AvailabelQuantity< QUANTITY_THRESHOLD)
                        {
                            LowQuantityFlag = true;
                        }
                        //Write th availabel quantity
                        FileWriter.Write(AvailabelQuantity + "\t");
                    }
                    //Check if low quantity present
                    if(LowQuantityFlag)
                    {

                        FileWriter.Write(" Low Quantity Alert!");
                        //reset flag
                        LowQuantityFlag = false;
                    }
                    FileWriter.WriteLine();
                }

                // close the file
                FileWriter.Close();
                InfoMessage = "Stock Report Generated Successfully! \n\n File Name : " + ReportName;
                MessageBox.Show(InfoMessage, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                //promt user on error occured
                MessageBox.Show("Error writing Stock Report Data!\n\nDetails: " + ex, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetToUserInputState(LoginName);
            }
        }

        /* 
         * Function that handle form closing. This will check if there is any change in stock data
         * from the opening data and update it in the stock file
         */
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(StockChanged)
            {
                //Update stock data into file
                WriteStockData(ProductStockData, PRODUCT_QUANTITY_FILE);
            }
        }

        /* 
         * Function that handele Sales Report event handler. This will open a new form and displays
         * the present sales report from the start of the appilication
         */
        private void SalesReportButton_Click(object sender, EventArgs e)
        {
            //Initilize the sales report form
            SalesReportForm MySalesReportForm = new SalesReportForm();

            MySalesReportForm.DisplaySalesReport(ProductNameData, ProductCodeData, ProductPrizeData, ProductStockData, OpeningProductStockData, ProductSizeCodeData);
            //Open the sales report form 
            MySalesReportForm.ShowDialog();
        }

        /* 
         * Function that handele product search option. This check if teh content matches with
         * product name or the product code and sort the list box data
         */
        private void SearchProductTextBox_TextChanged(object sender, EventArgs e)
        {
            string SearchText = SearchProductTextBox.Text.ToLower();

            // Clear existing items
            ProductNameListBox.Items.Clear();

            // Filter products
            for (int i = 0; i < NumberOfProducts; i++)
            {
                if (ProductNameData[i].ToLower().Contains(SearchText) || ProductCodeData[i].ToLower().Contains(SearchText))
                {
                    ProductNameListBox.Items.Add(
                        ProductNameData[i] + "\t\t" + ProductCodeData[i]
                    );
                }
            }
        }

        /* 
         * Function to update all the list box
         */
        private bool GetMainListBoxData()
        {
            // field varables
            int NumberOfProductCode, NumberOfSizeCode ;


            NumberOfProducts = Load1Ddata(PRODUCT_NAME_FILE, ref ProductNameData);
            NumberOfProductCode = Load1Ddata(PRODUCT_CODE_FILE, ref ProductCodeData);

            NumberOfSize = Load1Ddata(PRODUCT_SIZE_NAME_FILE, ref ProductSizeNameData);
            NumberOfSizeCode = Load1Ddata(PRODUCT_SIZE_CODE_FILE, ref ProductSizeCodeData);
            //check the status and return the status
            if (NumberOfProducts>0 || NumberOfSize>0 || NumberOfProductCode>0 || NumberOfSizeCode>0)
            {
                ProductPrizeData = Load2DDecimalData(PRODUCT_PRICE_FILE, NumberOfProducts, NumberOfSize);
                ProductStockData = Load2DIntData(PRODUCT_QUANTITY_FILE, NumberOfProducts, NumberOfSize);
                if (ProductPrizeData != null && ProductStockData != null)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
