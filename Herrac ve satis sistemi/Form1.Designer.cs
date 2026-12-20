namespace Herrac_ve_satis_sistemi
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            pnlTop = new Panel();
            pnlMainGrid = new Panel();
            pnlDetails = new Panel();
            lblUserTag = new Label();
            cmbUser = new ComboBox();
            lblBalance = new Label();
            btnNewAuction = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            dgvItems = new DataGridView();
            tmrCountdown = new System.Windows.Forms.Timer(components);
            lblHeader = new Label();
            lblProdTitle = new Label();
            lblProdSeller = new Label();
            pnlCurrentPrice = new Panel();
            lblPriceVal = new Label();
            lblMinBidVal = new Label();
            pnlDirectPrice = new Panel();
            lblDirectVal = new Label();
            pnlTimeLeft = new Panel();
            lblTimeVal = new Label();
            lblBidInputTag = new Label();
            numBidAmount = new NumericUpDown();
            btnPlaceBid = new Button();
            btnBuyNow = new Button();
            lblHistTag = new Label();
            lstBids = new ListBox();
            pnlTop.SuspendLayout();
            pnlMainGrid.SuspendLayout();
            pnlDetails.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlCurrentPrice.SuspendLayout();
            pnlDirectPrice.SuspendLayout();
            pnlTimeLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBidAmount).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnNewAuction);
            pnlTop.Controls.Add(lblBalance);
            pnlTop.Controls.Add(cmbUser);
            pnlTop.Controls.Add(lblUserTag);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1080, 70);
            pnlTop.TabIndex = 0;
            // pnlTop.Paint += panel1_Paint;
            // 
            // pnlMainGrid
            // 
            pnlMainGrid.BackColor = Color.White;
            pnlMainGrid.BorderStyle = BorderStyle.FixedSingle;
            pnlMainGrid.Controls.Add(dgvItems);
            pnlMainGrid.Controls.Add(statusStrip1);
            pnlMainGrid.Dock = DockStyle.Fill;
            pnlMainGrid.Location = new Point(0, 70);
            pnlMainGrid.Name = "pnlMainGrid";
            pnlMainGrid.Size = new Size(1080, 534);
            pnlMainGrid.TabIndex = 1;
            // 
            // pnlDetails
            // 
            pnlDetails.BackColor = Color.White;
            pnlDetails.Controls.Add(lstBids);
            pnlDetails.Controls.Add(lblHistTag);
            pnlDetails.Controls.Add(btnBuyNow);
            pnlDetails.Controls.Add(btnPlaceBid);
            pnlDetails.Controls.Add(numBidAmount);
            pnlDetails.Controls.Add(lblBidInputTag);
            pnlDetails.Controls.Add(pnlTimeLeft);
            pnlDetails.Controls.Add(pnlDirectPrice);
            pnlDetails.Controls.Add(pnlCurrentPrice);
            pnlDetails.Controls.Add(lblProdSeller);
            pnlDetails.Controls.Add(lblProdTitle);
            pnlDetails.Controls.Add(lblHeader);
            pnlDetails.Dock = DockStyle.Right;
            pnlDetails.ForeColor = Color.Firebrick;
            pnlDetails.Location = new Point(710, 70);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(370, 534);
            pnlDetails.TabIndex = 2;
            // 
            // lblUserTag
            // 
            lblUserTag.AutoSize = true;
            lblUserTag.Location = new Point(18, 25);
            lblUserTag.Name = "lblUserTag";
            lblUserTag.Size = new Size(130, 25);
            lblUserTag.TabIndex = 0;
            lblUserTag.Text = "Aktiv istifadəçi:";
            // 
            // cmbUser
            // 
            cmbUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUser.FormattingEnabled = true;
            cmbUser.Location = new Point(154, 22);
            cmbUser.Name = "cmbUser";
            cmbUser.Size = new Size(210, 33);
            cmbUser.TabIndex = 1;
            //cmbUser.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBalance.ForeColor = Color.Green;
            lblBalance.Location = new Point(411, 22);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(156, 30);
            lblBalance.TabIndex = 2;
            lblBalance.Text = "Balans: 0 AZN";
          //  lblBalance.Click += label1_Click;
            // 
            // btnNewAuction
            // 
            btnNewAuction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewAuction.BackColor = Color.DodgerBlue;
            btnNewAuction.Cursor = Cursors.Hand;
            btnNewAuction.FlatStyle = FlatStyle.Flat;
            btnNewAuction.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnNewAuction.ForeColor = Color.White;
            btnNewAuction.Location = new Point(794, 22);
            btnNewAuction.Name = "btnNewAuction";
            btnNewAuction.Size = new Size(262, 38);
            btnNewAuction.TabIndex = 3;
            btnNewAuction.Text = "+ Yeni Hərrac Əlavə Et";
            btnNewAuction.UseVisualStyleBackColor = false;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3 });
            statusStrip1.Location = new Point(0, 500);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1078, 32);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(133, 25);
            toolStripStatusLabel1.Text = " Sistem aktivdir";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(125, 25);
            toolStripStatusLabel2.Text = " 3 Aktiv hərrac";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(98, 25);
            toolStripStatusLabel3.Text = "İstifadəçi: -";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Location = new Point(0, 0);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 62;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1078, 500);
            dgvItems.TabIndex = 1;
            // 
            // tmrCountdown
            // 
            tmrCountdown.Interval = 1000;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.ForeColor = Color.Black;
            lblHeader.Location = new Point(11, 3);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(176, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "MƏHSUL DETALLARI";
           // lblHeader.Click += lblHeader_Click;
            // 
            // lblProdTitle
            // 
            lblProdTitle.AutoSize = true;
            lblProdTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblProdTitle.ForeColor = Color.Black;
            lblProdTitle.Location = new Point(11, 28);
            lblProdTitle.Name = "lblProdTitle";
            lblProdTitle.Size = new Size(186, 38);
            lblProdTitle.TabIndex = 1;
            lblProdTitle.Text = "Məhsul seçin";
            // 
            // lblProdSeller
            // 
            lblProdSeller.AutoSize = true;
            lblProdSeller.ForeColor = Color.Black;
            lblProdSeller.Location = new Point(23, 66);
            lblProdSeller.Name = "lblProdSeller";
            lblProdSeller.Size = new Size(69, 25);
            lblProdSeller.TabIndex = 2;
            lblProdSeller.Text = "Satıcı: -";
            // 
            // pnlCurrentPrice
            // 
            pnlCurrentPrice.BackColor = Color.Honeydew;
            pnlCurrentPrice.Controls.Add(lblMinBidVal);
            pnlCurrentPrice.Controls.Add(lblPriceVal);
            pnlCurrentPrice.Location = new Point(4, 94);
            pnlCurrentPrice.Name = "pnlCurrentPrice";
            pnlCurrentPrice.Size = new Size(346, 66);
            pnlCurrentPrice.TabIndex = 3;
            // 
            // lblPriceVal
            // 
            lblPriceVal.AutoSize = true;
            lblPriceVal.BackColor = Color.Transparent;
            lblPriceVal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblPriceVal.ForeColor = Color.ForestGreen;
            lblPriceVal.Location = new Point(3, 11);
            lblPriceVal.Name = "lblPriceVal";
            lblPriceVal.Size = new Size(234, 32);
            lblPriceVal.TabIndex = 0;
            lblPriceVal.Text = "Cari Qiymət: 0 AZN";
           // lblPriceVal.Click += lblPriceVal_Click;
            // 
            // lblMinBidVal
            // 
            lblMinBidVal.AutoSize = true;
            lblMinBidVal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMinBidVal.ForeColor = Color.DimGray;
            lblMinBidVal.Location = new Point(6, 43);
            lblMinBidVal.Name = "lblMinBidVal";
            lblMinBidVal.Size = new Size(214, 25);
            lblMinBidVal.TabIndex = 1;
            lblMinBidVal.Text = "Min. növbəti təklif: 0 AZN";
           // lblMinBidVal.Click += lblMinBidVal_Click;
            // 
            // pnlDirectPrice
            // 
            pnlDirectPrice.BackColor = Color.PapayaWhip;
            pnlDirectPrice.Controls.Add(lblDirectVal);
            pnlDirectPrice.Location = new Point(0, 166);
            pnlDirectPrice.Name = "pnlDirectPrice";
            pnlDirectPrice.Size = new Size(335, 43);
            pnlDirectPrice.TabIndex = 4;
            // 
            // lblDirectVal
            // 
            lblDirectVal.AutoSize = true;
            lblDirectVal.BackColor = Color.Transparent;
            lblDirectVal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDirectVal.ForeColor = Color.Chocolate;
            lblDirectVal.Location = new Point(6, 9);
            lblDirectVal.Name = "lblDirectVal";
            lblDirectVal.Size = new Size(244, 30);
            lblDirectVal.TabIndex = 0;
            lblDirectVal.Text = "İndi Al Qiyməti: 0 AZN";
            // 
            // pnlTimeLeft
            // 
            pnlTimeLeft.BackColor = Color.MistyRose;
            pnlTimeLeft.Controls.Add(lblTimeVal);
            pnlTimeLeft.Location = new Point(0, 215);
            pnlTimeLeft.Name = "pnlTimeLeft";
            pnlTimeLeft.Size = new Size(335, 46);
            pnlTimeLeft.TabIndex = 5;
            // 
            // lblTimeVal
            // 
            lblTimeVal.AutoSize = true;
            lblTimeVal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTimeVal.Location = new Point(3, 10);
            lblTimeVal.Name = "lblTimeVal";
            lblTimeVal.Size = new Size(179, 30);
            lblTimeVal.TabIndex = 0;
            lblTimeVal.Text = "Qalan Vaxt: --:--";
             //lblTimeVal.Click += label1_Click_1;
            // 
            // lblBidInputTag
            // 
            lblBidInputTag.AutoSize = true;
            lblBidInputTag.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBidInputTag.ForeColor = Color.Black;
            lblBidInputTag.Location = new Point(3, 264);
            lblBidInputTag.Name = "lblBidInputTag";
            lblBidInputTag.Size = new Size(196, 25);
            lblBidInputTag.TabIndex = 6;
            lblBidInputTag.Text = "Təklif Məbləği (AZN):";
           // lblBidInputTag.Click += lblBidInputTag_Click;
            // 
            // numBidAmount
            // 
            numBidAmount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 162);
            numBidAmount.Location = new Point(22, 292);
            numBidAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numBidAmount.Name = "numBidAmount";
            numBidAmount.Size = new Size(160, 37);
            numBidAmount.TabIndex = 7;
           // numBidAmount.ValueChanged += numBidAmount_ValueChanged;
            // 
            // btnPlaceBid
            // 
            btnPlaceBid.BackColor = Color.MediumSeaGreen;
            btnPlaceBid.Cursor = Cursors.Hand;
            btnPlaceBid.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnPlaceBid.ForeColor = Color.White;
            btnPlaceBid.Location = new Point(0, 335);
            btnPlaceBid.Name = "btnPlaceBid";
            btnPlaceBid.Size = new Size(160, 36);
            btnPlaceBid.TabIndex = 8;
            btnPlaceBid.Text = "Təklif Ver";
            btnPlaceBid.UseVisualStyleBackColor = false;
            btnPlaceBid.Click += btnPlaceBid_Click;
            // 
            // btnBuyNow
            // 
            btnBuyNow.BackColor = Color.Coral;
            btnBuyNow.Cursor = Cursors.Hand;
            btnBuyNow.FlatStyle = FlatStyle.Flat;
            btnBuyNow.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBuyNow.ForeColor = Color.White;
            btnBuyNow.Location = new Point(166, 336);
            btnBuyNow.Name = "btnBuyNow";
            btnBuyNow.Size = new Size(211, 36);
            btnBuyNow.TabIndex = 9;
            btnBuyNow.Text = "İndi Al (Birbaşa Satış)";
            btnBuyNow.UseVisualStyleBackColor = false;
            // 
            // lblHistTag
            // 
            lblHistTag.AutoSize = true;
            lblHistTag.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHistTag.ForeColor = Color.DimGray;
            lblHistTag.Location = new Point(10, 374);
            lblHistTag.Name = "lblHistTag";
            lblHistTag.Size = new Size(143, 25);
            lblHistTag.TabIndex = 10;
            lblHistTag.Text = "Təklif Tarixçəsi:";
            // 
            // lstBids
            // 
            lstBids.FormattingEnabled = true;
            lstBids.ItemHeight = 25;
            lstBids.Location = new Point(11, 402);
            lstBids.Name = "lstBids";
            lstBids.Size = new Size(335, 79);
            lstBids.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1080, 604);
            Controls.Add(pnlDetails);
            Controls.Add(pnlMainGrid);
            Controls.Add(pnlTop);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hərrac və Satış Sistemi";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlMainGrid.ResumeLayout(false);
            pnlMainGrid.PerformLayout();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlCurrentPrice.ResumeLayout(false);
            pnlCurrentPrice.PerformLayout();
            pnlDirectPrice.ResumeLayout(false);
            pnlDirectPrice.PerformLayout();
            pnlTimeLeft.ResumeLayout(false);
            pnlTimeLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBidAmount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Panel pnlMainGrid;
        private Panel pnlDetails;
        private Label lblUserTag;
        private ComboBox cmbUser;
        private Label lblBalance;
        private Button btnNewAuction;
        private StatusStrip statusStrip1;
        private DataGridView dgvItems;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private Label lblProdTitle;
        private Label lblHeader;
        private System.Windows.Forms.Timer tmrCountdown;
        private Label lblProdSeller;
        private Panel pnlCurrentPrice;
        private Label lblPriceVal;
        private Panel pnlDirectPrice;
        private Label lblMinBidVal;
        private Label lblDirectVal;
        private Panel pnlTimeLeft;
        private Label lblTimeVal;
        private Label lblBidInputTag;
        private Button btnPlaceBid;
        private NumericUpDown numBidAmount;
        private Button btnBuyNow;
        private Label lblHistTag;
        private ListBox lstBids;
    }
}
