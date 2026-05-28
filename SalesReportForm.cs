/*
 * -------------Galway Clothing EPOS Application------------------
 * ---------------------------------------------------------------
 * --------------------Sales Report Form--------------------------
 * ---------------------------------------------------------------
 */
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace EPOS_Appilication
{
    public partial class SalesReportForm : Form
    {
        public SalesReportForm()
        {
            InitializeComponent();
        }
        //Declaration of global constants
        const string LineSeperator = "=================================================";

        /* 
         * Form Load even thandler. Sets the Data, time and the titel of the form 
         */
        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            this.Name = "Sales Report";
            string Date, Time;
            DateTime CurrentTime = DateTime.Now;
            Date = CurrentTime.ToShortDateString();
            Time = CurrentTime.ToLongTimeString();
            

            DateValueLabel.Text = Date;
            TimeValueLabel.Text = Time;
        }

        /* 
         * Close button event handler. This will close the Sales Report form 
         */
        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /* 
         * Public function to diplsay the sales rport. This is triggerd from the main form
         * when the user hits the sales report button
         */
        public void DisplaySalesReport(string[] ProductNameData, string[] ProductCodeData, decimal[,] ProductPrizeData, int[,] ProductStockData, int[,] OpeningProductStockData, string[] ProductSizeCodeData)
        {
            // Field Variables
            string ProductName, ProductCode, SizeName;
            int SoldQty;
            decimal UnitPrice, TotalSale;
            decimal TotalCombinedSale = 0m;
            string TabSpace = "\t";

            // clear List box data
            SalesReportListBox.Items.Clear(); 

            // Loop through each product
            for (int i = 0; i < ProductNameData.Length; i++)
            {
                ProductName = ProductNameData[i];
                ProductCode = ProductCodeData[i];

                // Loop through each size
                for (int j = 0; j < 5; j++)
                {
                    SizeName = ProductSizeCodeData[j];
                    SoldQty = OpeningProductStockData[i, j] - ProductStockData[i, j];
                    UnitPrice = ProductPrizeData[i, j];
                    TotalSale = SoldQty * UnitPrice;
                    TotalCombinedSale += TotalSale;

                    string ListLine = ProductName + TabSpace + ProductCode + TabSpace + SizeName + TabSpace +  SoldQty + TabSpace + UnitPrice.ToString("C2") + TabSpace + TotalSale.ToString("C2");
                    //SalesReportListBox.Items.Add(line);
                    SalesReportListBox.Items.Add(ListLine);
                }

                // Add a separator line between products
                SalesReportListBox.Items.Add(LineSeperator);
            }
            // Find total combined sales amount
            TotalCombinedSaleValueLabel.Text = TotalCombinedSale.ToString("C0");
        }
    }
}
