namespace POSQuote
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gDBType = new GroupBox();
            rdDBClientCloud = new RadioButton();
            rdDBCloudHost = new RadioButton();
            rdDBNetworked = new RadioButton();
            rdStandAlone = new RadioButton();
            gpPOSType = new GroupBox();
            rdPaypalInventory = new RadioButton();
            rdInvInstoreOnline = new RadioButton();
            rdPOSwInventory = new RadioButton();
            rdInventoryOnly = new RadioButton();
            gpWebsite = new GroupBox();
            rdWebEbay = new RadioButton();
            rdWebAmazon = new RadioButton();
            rdWebDBDynamic = new RadioButton();
            rdWebStatic = new RadioButton();
            gpStoreDevices = new GroupBox();
            chGiftCard = new CheckBox();
            chCardReader = new CheckBox();
            chServer = new CheckBox();
            chNAS = new CheckBox();
            chSalesStation = new CheckBox();
            chReceiptPrinter = new CheckBox();
            chLabelPrinter = new CheckBox();
            chScanner = new CheckBox();
            gpCustomize = new GroupBox();
            chSpecialReports = new CheckBox();
            chSpecialTables = new CheckBox();
            chSpecialInv = new CheckBox();
            chSupplier = new CheckBox();
            chLeads = new CheckBox();
            chClient = new CheckBox();
            chMarketing = new CheckBox();
            chReceipt = new CheckBox();
            chWebsite = new CheckBox();
            chLogo = new CheckBox();
            rtfComments = new RichTextBox();
            btnGenerate = new Button();
            btnClear = new Button();
            gDBType.SuspendLayout();
            gpPOSType.SuspendLayout();
            gpWebsite.SuspendLayout();
            gpStoreDevices.SuspendLayout();
            gpCustomize.SuspendLayout();
            SuspendLayout();
            // 
            // gDBType
            // 
            gDBType.Controls.Add(rdDBClientCloud);
            gDBType.Controls.Add(rdDBCloudHost);
            gDBType.Controls.Add(rdDBNetworked);
            gDBType.Controls.Add(rdStandAlone);
            gDBType.Location = new Point(12, 12);
            gDBType.Name = "gDBType";
            gDBType.Size = new Size(200, 168);
            gDBType.TabIndex = 0;
            gDBType.TabStop = false;
            gDBType.Text = "Database Type";
            // 
            // rdDBClientCloud
            // 
            rdDBClientCloud.AutoSize = true;
            rdDBClientCloud.Location = new Point(21, 121);
            rdDBClientCloud.Name = "rdDBClientCloud";
            rdDBClientCloud.Size = new Size(134, 23);
            rdDBClientCloud.TabIndex = 3;
            rdDBClientCloud.TabStop = true;
            rdDBClientCloud.Text = "Client Cloud";
            rdDBClientCloud.UseVisualStyleBackColor = true;
            // 
            // rdDBCloudHost
            // 
            rdDBCloudHost.AutoSize = true;
            rdDBCloudHost.Location = new Point(21, 92);
            rdDBCloudHost.Name = "rdDBCloudHost";
            rdDBCloudHost.Size = new Size(140, 23);
            rdDBCloudHost.TabIndex = 2;
            rdDBCloudHost.TabStop = true;
            rdDBCloudHost.Text = "Cloud Hosted";
            rdDBCloudHost.UseVisualStyleBackColor = true;
            // 
            // rdDBNetworked
            // 
            rdDBNetworked.AutoSize = true;
            rdDBNetworked.Location = new Point(21, 63);
            rdDBNetworked.Name = "rdDBNetworked";
            rdDBNetworked.Size = new Size(122, 23);
            rdDBNetworked.TabIndex = 1;
            rdDBNetworked.TabStop = true;
            rdDBNetworked.Text = "Networked";
            rdDBNetworked.UseVisualStyleBackColor = true;
            // 
            // rdStandAlone
            // 
            rdStandAlone.AutoSize = true;
            rdStandAlone.Location = new Point(21, 34);
            rdStandAlone.Name = "rdStandAlone";
            rdStandAlone.Size = new Size(126, 23);
            rdStandAlone.TabIndex = 0;
            rdStandAlone.TabStop = true;
            rdStandAlone.Text = "Standalone";
            rdStandAlone.UseVisualStyleBackColor = true;
            rdStandAlone.CheckedChanged += rdStandAlone_CheckedChanged;
            // 
            // gpPOSType
            // 
            gpPOSType.Controls.Add(rdPaypalInventory);
            gpPOSType.Controls.Add(rdInvInstoreOnline);
            gpPOSType.Controls.Add(rdPOSwInventory);
            gpPOSType.Controls.Add(rdInventoryOnly);
            gpPOSType.Location = new Point(218, 12);
            gpPOSType.Name = "gpPOSType";
            gpPOSType.Size = new Size(344, 168);
            gpPOSType.TabIndex = 1;
            gpPOSType.TabStop = false;
            gpPOSType.Text = "POS Type";
            // 
            // rdPaypalInventory
            // 
            rdPaypalInventory.AutoSize = true;
            rdPaypalInventory.Location = new Point(6, 121);
            rdPaypalInventory.Name = "rdPaypalInventory";
            rdPaypalInventory.Size = new Size(321, 23);
            rdPaypalInventory.TabIndex = 3;
            rdPaypalInventory.TabStop = true;
            rdPaypalInventory.Text = "Paypal Integration and Inventory";
            rdPaypalInventory.UseVisualStyleBackColor = true;
            // 
            // rdInvInstoreOnline
            // 
            rdInvInstoreOnline.AutoSize = true;
            rdInvInstoreOnline.Location = new Point(6, 92);
            rdInvInstoreOnline.Name = "rdInvInstoreOnline";
            rdInvInstoreOnline.Size = new Size(289, 23);
            rdInvInstoreOnline.TabIndex = 2;
            rdInvInstoreOnline.TabStop = true;
            rdInvInstoreOnline.Text = "Inventory, In Store and Online";
            rdInvInstoreOnline.UseVisualStyleBackColor = true;
            // 
            // rdPOSwInventory
            // 
            rdPOSwInventory.AutoSize = true;
            rdPOSwInventory.Location = new Point(6, 63);
            rdPOSwInventory.Name = "rdPOSwInventory";
            rdPOSwInventory.Size = new Size(252, 23);
            rdPOSwInventory.TabIndex = 1;
            rdPOSwInventory.TabStop = true;
            rdPOSwInventory.Text = "Point of Sale w/ Inventory";
            rdPOSwInventory.UseVisualStyleBackColor = true;
            // 
            // rdInventoryOnly
            // 
            rdInventoryOnly.AutoSize = true;
            rdInventoryOnly.Location = new Point(6, 34);
            rdInventoryOnly.Name = "rdInventoryOnly";
            rdInventoryOnly.Size = new Size(198, 23);
            rdInventoryOnly.TabIndex = 0;
            rdInventoryOnly.TabStop = true;
            rdInventoryOnly.Text = "Inventory Tracking";
            rdInventoryOnly.UseVisualStyleBackColor = true;
            // 
            // gpWebsite
            // 
            gpWebsite.Controls.Add(rdWebEbay);
            gpWebsite.Controls.Add(rdWebAmazon);
            gpWebsite.Controls.Add(rdWebDBDynamic);
            gpWebsite.Controls.Add(rdWebStatic);
            gpWebsite.Location = new Point(568, 12);
            gpWebsite.Name = "gpWebsite";
            gpWebsite.Size = new Size(278, 168);
            gpWebsite.TabIndex = 2;
            gpWebsite.TabStop = false;
            gpWebsite.Text = "Website";
            // 
            // rdWebEbay
            // 
            rdWebEbay.AutoSize = true;
            rdWebEbay.Location = new Point(6, 121);
            rdWebEbay.Name = "rdWebEbay";
            rdWebEbay.Size = new Size(175, 23);
            rdWebEbay.TabIndex = 3;
            rdWebEbay.TabStop = true;
            rdWebEbay.Text = "EBay Integration";
            rdWebEbay.UseVisualStyleBackColor = true;
            // 
            // rdWebAmazon
            // 
            rdWebAmazon.AutoSize = true;
            rdWebAmazon.Location = new Point(6, 92);
            rdWebAmazon.Name = "rdWebAmazon";
            rdWebAmazon.Size = new Size(197, 23);
            rdWebAmazon.TabIndex = 2;
            rdWebAmazon.TabStop = true;
            rdWebAmazon.Text = "Amazon Integration";
            rdWebAmazon.UseVisualStyleBackColor = true;
            // 
            // rdWebDBDynamic
            // 
            rdWebDBDynamic.AutoSize = true;
            rdWebDBDynamic.Location = new Point(6, 63);
            rdWebDBDynamic.Name = "rdWebDBDynamic";
            rdWebDBDynamic.Size = new Size(226, 23);
            rdWebDBDynamic.TabIndex = 1;
            rdWebDBDynamic.TabStop = true;
            rdWebDBDynamic.Text = "Dynamic from Database";
            rdWebDBDynamic.UseVisualStyleBackColor = true;
            // 
            // rdWebStatic
            // 
            rdWebStatic.AutoSize = true;
            rdWebStatic.Location = new Point(6, 34);
            rdWebStatic.Name = "rdWebStatic";
            rdWebStatic.Size = new Size(81, 23);
            rdWebStatic.TabIndex = 0;
            rdWebStatic.TabStop = true;
            rdWebStatic.Text = "Static";
            rdWebStatic.UseVisualStyleBackColor = true;
            // 
            // gpStoreDevices
            // 
            gpStoreDevices.Controls.Add(chGiftCard);
            gpStoreDevices.Controls.Add(chCardReader);
            gpStoreDevices.Controls.Add(chServer);
            gpStoreDevices.Controls.Add(chNAS);
            gpStoreDevices.Controls.Add(chSalesStation);
            gpStoreDevices.Controls.Add(chReceiptPrinter);
            gpStoreDevices.Controls.Add(chLabelPrinter);
            gpStoreDevices.Controls.Add(chScanner);
            gpStoreDevices.Location = new Point(218, 186);
            gpStoreDevices.Name = "gpStoreDevices";
            gpStoreDevices.Size = new Size(344, 280);
            gpStoreDevices.TabIndex = 3;
            gpStoreDevices.TabStop = false;
            gpStoreDevices.Text = "In Store Devices";
            // 
            // chGiftCard
            // 
            chGiftCard.AutoSize = true;
            chGiftCard.Location = new Point(6, 228);
            chGiftCard.Name = "chGiftCard";
            chGiftCard.Size = new Size(171, 23);
            chGiftCard.TabIndex = 7;
            chGiftCard.Text = "Gift Card System";
            chGiftCard.UseVisualStyleBackColor = true;
            // 
            // chCardReader
            // 
            chCardReader.AutoSize = true;
            chCardReader.Location = new Point(6, 199);
            chCardReader.Name = "chCardReader";
            chCardReader.Size = new Size(132, 23);
            chCardReader.TabIndex = 6;
            chCardReader.Text = "Card Reader";
            chCardReader.UseVisualStyleBackColor = true;
            // 
            // chServer
            // 
            chServer.AutoSize = true;
            chServer.Location = new Point(6, 170);
            chServer.Name = "chServer";
            chServer.Size = new Size(87, 23);
            chServer.TabIndex = 5;
            chServer.Text = "Server";
            chServer.UseVisualStyleBackColor = true;
            // 
            // chNAS
            // 
            chNAS.AutoSize = true;
            chNAS.Location = new Point(6, 141);
            chNAS.Name = "chNAS";
            chNAS.Size = new Size(221, 23);
            chNAS.TabIndex = 4;
            chNAS.Text = "Network Area Storage";
            chNAS.UseVisualStyleBackColor = true;
            // 
            // chSalesStation
            // 
            chSalesStation.AutoSize = true;
            chSalesStation.Location = new Point(6, 112);
            chSalesStation.Name = "chSalesStation";
            chSalesStation.Size = new Size(135, 23);
            chSalesStation.TabIndex = 3;
            chSalesStation.Text = "Sale Station";
            chSalesStation.UseVisualStyleBackColor = true;
            // 
            // chReceiptPrinter
            // 
            chReceiptPrinter.AutoSize = true;
            chReceiptPrinter.Location = new Point(6, 83);
            chReceiptPrinter.Name = "chReceiptPrinter";
            chReceiptPrinter.Size = new Size(164, 23);
            chReceiptPrinter.TabIndex = 2;
            chReceiptPrinter.Text = "Reciept Printer";
            chReceiptPrinter.UseVisualStyleBackColor = true;
            // 
            // chLabelPrinter
            // 
            chLabelPrinter.AutoSize = true;
            chLabelPrinter.Location = new Point(6, 54);
            chLabelPrinter.Name = "chLabelPrinter";
            chLabelPrinter.Size = new Size(148, 23);
            chLabelPrinter.TabIndex = 1;
            chLabelPrinter.Text = "Label Printer";
            chLabelPrinter.UseVisualStyleBackColor = true;
            // 
            // chScanner
            // 
            chScanner.AutoSize = true;
            chScanner.Location = new Point(6, 25);
            chScanner.Name = "chScanner";
            chScanner.Size = new Size(98, 23);
            chScanner.TabIndex = 0;
            chScanner.Text = "Scanner";
            chScanner.UseVisualStyleBackColor = true;
            // 
            // gpCustomize
            // 
            gpCustomize.Controls.Add(chSpecialReports);
            gpCustomize.Controls.Add(chSpecialTables);
            gpCustomize.Controls.Add(chSpecialInv);
            gpCustomize.Controls.Add(chSupplier);
            gpCustomize.Controls.Add(chLeads);
            gpCustomize.Controls.Add(chClient);
            gpCustomize.Controls.Add(chMarketing);
            gpCustomize.Controls.Add(chReceipt);
            gpCustomize.Controls.Add(chWebsite);
            gpCustomize.Controls.Add(chLogo);
            gpCustomize.Location = new Point(12, 186);
            gpCustomize.Name = "gpCustomize";
            gpCustomize.Size = new Size(200, 334);
            gpCustomize.TabIndex = 4;
            gpCustomize.TabStop = false;
            gpCustomize.Text = "Customize";
            // 
            // chSpecialReports
            // 
            chSpecialReports.AutoSize = true;
            chSpecialReports.Location = new Point(6, 286);
            chSpecialReports.Name = "chSpecialReports";
            chSpecialReports.Size = new Size(164, 23);
            chSpecialReports.TabIndex = 9;
            chSpecialReports.Text = "Special Reports";
            chSpecialReports.UseVisualStyleBackColor = true;
            // 
            // chSpecialTables
            // 
            chSpecialTables.AutoSize = true;
            chSpecialTables.Location = new Point(6, 257);
            chSpecialTables.Name = "chSpecialTables";
            chSpecialTables.Size = new Size(152, 23);
            chSpecialTables.TabIndex = 8;
            chSpecialTables.Text = "Special Tables";
            chSpecialTables.UseVisualStyleBackColor = true;
            // 
            // chSpecialInv
            // 
            chSpecialInv.AutoSize = true;
            chSpecialInv.Location = new Point(6, 228);
            chSpecialInv.Name = "chSpecialInv";
            chSpecialInv.Size = new Size(182, 23);
            chSpecialInv.TabIndex = 7;
            chSpecialInv.Text = "Special Inventory";
            chSpecialInv.UseVisualStyleBackColor = true;
            // 
            // chSupplier
            // 
            chSupplier.AutoSize = true;
            chSupplier.Location = new Point(6, 199);
            chSupplier.Name = "chSupplier";
            chSupplier.Size = new Size(186, 23);
            chSupplier.TabIndex = 6;
            chSupplier.Text = "Supplier Tracking";
            chSupplier.UseVisualStyleBackColor = true;
            // 
            // chLeads
            // 
            chLeads.AutoSize = true;
            chLeads.Location = new Point(6, 170);
            chLeads.Name = "chLeads";
            chLeads.Size = new Size(75, 23);
            chLeads.TabIndex = 5;
            chLeads.Text = "Leads";
            chLeads.UseVisualStyleBackColor = true;
            // 
            // chClient
            // 
            chClient.AutoSize = true;
            chClient.Location = new Point(6, 141);
            chClient.Name = "chClient";
            chClient.Size = new Size(165, 23);
            chClient.TabIndex = 4;
            chClient.Text = "Client Tracking";
            chClient.UseVisualStyleBackColor = true;
            // 
            // chMarketing
            // 
            chMarketing.AutoSize = true;
            chMarketing.Location = new Point(6, 112);
            chMarketing.Name = "chMarketing";
            chMarketing.Size = new Size(120, 23);
            chMarketing.TabIndex = 3;
            chMarketing.Text = "Marketing";
            chMarketing.UseVisualStyleBackColor = true;
            // 
            // chReceipt
            // 
            chReceipt.AutoSize = true;
            chReceipt.Location = new Point(6, 83);
            chReceipt.Name = "chReceipt";
            chReceipt.Size = new Size(92, 23);
            chReceipt.TabIndex = 2;
            chReceipt.Text = "Receipt";
            chReceipt.UseVisualStyleBackColor = true;
            // 
            // chWebsite
            // 
            chWebsite.AutoSize = true;
            chWebsite.Location = new Point(6, 54);
            chWebsite.Name = "chWebsite";
            chWebsite.Size = new Size(95, 23);
            chWebsite.TabIndex = 1;
            chWebsite.Text = "Website";
            chWebsite.UseVisualStyleBackColor = true;
            // 
            // chLogo
            // 
            chLogo.AutoSize = true;
            chLogo.Location = new Point(6, 25);
            chLogo.Name = "chLogo";
            chLogo.Size = new Size(67, 23);
            chLogo.TabIndex = 0;
            chLogo.Text = "Logo";
            chLogo.UseVisualStyleBackColor = true;
            // 
            // rtfComments
            // 
            rtfComments.BackColor = Color.Gainsboro;
            rtfComments.Location = new Point(568, 186);
            rtfComments.Name = "rtfComments";
            rtfComments.Size = new Size(278, 334);
            rtfComments.TabIndex = 5;
            rtfComments.Text = "";
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.YellowGreen;
            btnGenerate.Location = new Point(401, 488);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(161, 32);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Next";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Firebrick;
            btnClear.Location = new Point(218, 488);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(170, 32);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(852, 532);
            Controls.Add(btnClear);
            Controls.Add(btnGenerate);
            Controls.Add(rtfComments);
            Controls.Add(gpCustomize);
            Controls.Add(gpStoreDevices);
            Controls.Add(gpWebsite);
            Controls.Add(gpPOSType);
            Controls.Add(gDBType);
            Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmMain";
            Text = "Welcome to QuotePro";
            gDBType.ResumeLayout(false);
            gDBType.PerformLayout();
            gpPOSType.ResumeLayout(false);
            gpPOSType.PerformLayout();
            gpWebsite.ResumeLayout(false);
            gpWebsite.PerformLayout();
            gpStoreDevices.ResumeLayout(false);
            gpStoreDevices.PerformLayout();
            gpCustomize.ResumeLayout(false);
            gpCustomize.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gDBType;
        private RadioButton rdStandAlone;
        private RadioButton rdDBClientCloud;
        private RadioButton rdDBCloudHost;
        private RadioButton rdDBNetworked;
        private GroupBox gpPOSType;
        private RadioButton rdPaypalInventory;
        private RadioButton rdInvInstoreOnline;
        private RadioButton rdPOSwInventory;
        private RadioButton rdInventoryOnly;
        private GroupBox gpWebsite;
        private RadioButton rdWebStatic;
        private RadioButton rdWebEbay;
        private RadioButton rdWebAmazon;
        private RadioButton rdWebDBDynamic;
        private GroupBox gpStoreDevices;
        private CheckBox chCardReader;
        private CheckBox chServer;
        private CheckBox chNAS;
        private CheckBox chSalesStation;
        private CheckBox chReceiptPrinter;
        private CheckBox chLabelPrinter;
        private CheckBox chScanner;
        private GroupBox gpCustomize;
        private CheckBox chSpecialInv;
        private CheckBox chSupplier;
        private CheckBox chLeads;
        private CheckBox chClient;
        private CheckBox chMarketing;
        private CheckBox chReceipt;
        private CheckBox chWebsite;
        private CheckBox chLogo;
        private CheckBox chSpecialReports;
        private CheckBox chSpecialTables;
        private RichTextBox rtfComments;
        private Button btnGenerate;
        private Button btnClear;
        private CheckBox chGiftCard;
    }
}
