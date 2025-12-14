namespace POSQuote
{
    public partial class frmMain : Form
    {

        private double standAloneCost = 59.00;
        private double networkedDatabaseCost = 149.00;
        private double cloudHostedDatabaseCost = 249.00;
        private double clientHostedDatabaseCost = 399.00;

        private double inventoryOnlyCost = 199.00;
        private double inventoryWithSalesCost = 299.00;
        private double invInstoreOnlineCost = 449.00;
        private double paypalInventoryCost = 699.00;

        private double baseWebCost = 299.00;
        private double dynamicWebsiteCost = 199.00;
        private double websiteAmazonCost = 99.00;
        private double websiteEbayCost = 199.00;

        private double logoDesignCost = 89.00;
        private double websiteDesignCost = 149.00;
        private double baseMarketingCost = 199.00;
        private double recieptDesignCost = 49.00;
        private double marketingDesignCost = 99.00;
        private double baseLeadsCost = 99.00;
        private double baseClientCost = 49.00;
        private double baseSupplierCost = 49.00;
        private double specialInventoryCost = 149.00;
        private double specialTablesCost = 99.00;
        private double specialReportsCost = 399.00;

        private double scannerCost = 99.00;
        private double labelPrinterCost = 129.00;
        private double registerPrinterCost = 109.00;
        private double baseSalesStationCost = 599.00;
        private double NASCost = 499.00;
        private double serverCost = 3999.00;
        private double cardReaderCost = 79.00;
        private double giftCardCost = 149.00;

        private double totalCost = 0.00;
        private string receiptEnd = "Developer retains all rights to software. Licensed on a per location basis.";

        private string reportFilledText = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            reportFilledText = "Point of Sale System Quote Report\n\n";

            Form reportForm = new Report();
            reportForm.Show();

            // Database type selection
            if(rdStandAlone.Checked)
            {
                reportFilledText += "System Type: Stand Alone " + standAloneCost.ToString("F2") + "\n";
                totalCost += standAloneCost;
            }
            else if (rdDBNetworked.Checked)
            {
                reportFilledText += "System Type: Networked Database " + networkedDatabaseCost.ToString("F2") + "\n";
                totalCost += networkedDatabaseCost;
            }
            else if (rdDBCloudHost.Checked)
            {
                reportFilledText += "System Type: Cloud Hosted Database " + cloudHostedDatabaseCost.ToString("F2") + "\n";
                totalCost += cloudHostedDatabaseCost;
            }
            else if (rdDBClientCloud.Checked)
            {
                reportFilledText += "System Type: Client Hosted Database " + clientHostedDatabaseCost.ToString("F2") + "\n";
                totalCost += clientHostedDatabaseCost;
            }

            // Software Package Selection
            if (rdInventoryOnly.Checked)
            {
                reportFilledText += "Software Package: Inventory Only " + inventoryOnlyCost.ToString("F2") + "\n";
                totalCost += inventoryOnlyCost;
            }
            else if (rdPOSwInventory.Checked)
            {
                reportFilledText += "Software Package: Inventory with Sales " + inventoryWithSalesCost.ToString("F2") + "\n";
                totalCost += inventoryWithSalesCost;
            }
            else if (rdInvInstoreOnline.Checked)
            {
                reportFilledText += "Software Package: Inventory with In-Store and Online Sales " + invInstoreOnlineCost.ToString("F2") + "\n";
                totalCost += invInstoreOnlineCost;
            }
            else if (rdPaypalInventory.Checked)
            {
                reportFilledText += "Software Package: Inventory with PayPal Integration " + paypalInventoryCost.ToString("F2") + "\n";
                totalCost += paypalInventoryCost;
            }

            // Website Options
            if (!rdStandAlone.Checked)
            {
                reportFilledText += "Website Options:\n";
                reportFilledText += "- Base Website " + baseWebCost.ToString("F2") + "\n";
                totalCost += baseWebCost;
                if (rdWebDBDynamic.Checked)
                {
                    reportFilledText += "- Dynamic Website " + dynamicWebsiteCost.ToString("F2") + "\n";
                    totalCost += dynamicWebsiteCost;
                }
                else if (rdWebAmazon.Checked)
                {
                    reportFilledText += "- Amazon Integration " + websiteAmazonCost.ToString("F2") + "\n";
                    totalCost += websiteAmazonCost;
                }
                else if (rdWebEbay.Checked)
                {
                    reportFilledText += "- eBay Integration " + websiteEbayCost.ToString("F2") + "\n";
                    totalCost += websiteEbayCost;
                }
            }

            // hardware and design options
            if (chLogo.Checked)
            {
                reportFilledText += "Logo Design " + logoDesignCost.ToString("F2") + "\n";
                totalCost += logoDesignCost;
            }

            if (chWebsite.Checked)
            {
                reportFilledText += "Website Design " + websiteDesignCost.ToString("F2") + "\n";
                totalCost += websiteDesignCost;
            }

            if (chReceipt.Checked)
            {
                reportFilledText += "Receipt Design " + recieptDesignCost.ToString("F2") + "\n";
                totalCost += recieptDesignCost;
            }

            if (chMarketing.Checked)
            {
                reportFilledText += "Marketing Materials Design " + marketingDesignCost.ToString("F2") + "\n";
                totalCost += marketingDesignCost;
            }

            if (chClient.Checked)
            {
                reportFilledText += "Client Management Module " + baseClientCost.ToString("F2") + "\n";
                totalCost += baseClientCost;
            }

            if (chLeads.Checked)
            {
                reportFilledText += "Leads Management Module " + baseLeadsCost.ToString("F2") + "\n";
                totalCost += baseLeadsCost;
            }

            if (chSupplier.Checked)
            {
                reportFilledText += "Supplier Management Module " + baseSupplierCost.ToString("F2") + "\n";
                totalCost += baseSupplierCost;
            }

            if (chSpecialInv.Checked)
            {
                reportFilledText += "Specialized Inventory Module " + specialInventoryCost.ToString("F2") + "\n";
                totalCost += specialInventoryCost;
            }

            if (chSpecialTables.Checked)
            {
                reportFilledText += "Specialized Tables Module " + specialTablesCost.ToString("F2") + "\n";
                totalCost += specialTablesCost;
            }

            if (chSpecialReports.Checked)
            {
                reportFilledText += "Specialized Reports Module " + specialReportsCost.ToString("F2") + "\n";
                totalCost += specialReportsCost;
            }

            if (chScanner.Checked)
            {
                reportFilledText += "Barcode Scanner " + scannerCost.ToString("F2") + "\n";
                totalCost += scannerCost;
            }

            if (chLabelPrinter.Checked)
            {
                reportFilledText += "Label Printer " + labelPrinterCost.ToString("F2") + "\n";
                totalCost += labelPrinterCost;
            }

            if (chReceiptPrinter.Checked)
            {
                reportFilledText += "Receipt Printer " + registerPrinterCost.ToString("F2") + "\n";
                totalCost += registerPrinterCost;
            }

            if (chSalesStation.Checked)
            {
                reportFilledText += "Sales Station " + baseSalesStationCost.ToString("F2") + "\n";
                totalCost += baseSalesStationCost;
            }

            if (chNAS.Checked)
            {
                reportFilledText += "Network Attached Storage (NAS) " + NASCost.ToString("F2") + "\n";
                totalCost += NASCost;
            }

            if (chServer.Checked)
            {
                reportFilledText += "Server " + serverCost.ToString("F2") + "\n";
                totalCost += serverCost;
            }

            if (chCardReader.Checked)
            {
                reportFilledText += "Card Reader " + cardReaderCost.ToString("F2") + "\n";
                totalCost += cardReaderCost;
            }

            if (chGiftCard.Checked)
            {
                reportFilledText += "Gift Card Module " + giftCardCost.ToString("F2") + "\n";
                totalCost += giftCardCost;
            }

            // Final Comments and Total Cost
            rtfComments.Text += "\n\nTotal Cost: $" + totalCost.ToString("F2");
            reportFilledText += "\nComments:\n" + rtfComments.Text + "\n\n" + receiptEnd;
            ((Report)reportForm).SetReportText(reportFilledText);
        }

        private void rdStandAlone_CheckedChanged(object sender, EventArgs e)
        {
            if (rdStandAlone.Checked)
            {
                // shut off controls that aren't needed because a stand alone system won't support them
                gpWebsite.Enabled = false;
                chWebsite.Enabled = false;
                chMarketing.Enabled = false;
                chReceipt.Enabled = false;
                chClient.Enabled = false;
                chSupplier.Enabled = false;
                chLeads.Enabled = false;
                chSalesStation.Enabled = false;
                if (rdPaypalInventory.Checked || rdInvInstoreOnline.Checked)
                {
                    rdPaypalInventory.Checked = false;
                    rdInvInstoreOnline.Checked = false;
                    rdInventoryOnly.Checked = true;
                }
                rdInvInstoreOnline.Enabled = false;
                rdPaypalInventory.Enabled = false;                

            }
            else
            {
                // turn them back on when a different option is chosen
                gpWebsite.Enabled = true;
                chWebsite.Enabled = true;
                chMarketing.Enabled = true;
                chReceipt.Enabled = true;
                chClient.Enabled = true;
                chSupplier.Enabled = true;
                chLeads.Enabled = true;
                chSalesStation.Enabled = true;
                rdInvInstoreOnline.Enabled = true;
                rdPaypalInventory.Enabled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            chLogo.Checked = false;
            chWebsite.Checked = false;
            chReceipt.Checked = false;
            chMarketing.Checked = false;
            chClient.Checked = false;
            chLeads.Checked = false;
            chSupplier.Checked = false;
            chSpecialInv.Checked = false;
            chSpecialTables.Checked = false;
            chSpecialReports.Checked = false;

            chScanner.Checked = false;
            chLabelPrinter.Checked = false;
            chReceiptPrinter.Checked = false;
            chSalesStation.Checked = false;
            chNAS.Checked = false;
            chServer.Checked = false;
            chCardReader.Checked = false;
            chGiftCard.Checked = false;

            rtfComments.Text = String.Empty;

            rdStandAlone.Checked = true;
            rdInventoryOnly.Checked = true;
        }
    }
}
