namespace CoffeeShopChain.Forms
{
    partial class CustomerCheckoutForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.summaryCard = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnConfirmPay = new System.Windows.Forms.Button();
            this.invoiceCard = new System.Windows.Forms.Panel();
            this.lblInvoiceTitle = new System.Windows.Forms.Label();
            this.txtInvoice = new System.Windows.Forms.TextBox();
            this.btnPrintInvoice = new System.Windows.Forms.Button();
            this.btnSaveReceiptTxt = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.summaryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            this.invoiceCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(1060, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(277, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Checkout & Order Invoice";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(539, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Confirm your payment method to place your order and generate a printable receipt";

            this.btnBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(915, 24);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(115, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.summaryCard.BackColor = System.Drawing.Color.White;
            this.summaryCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.summaryCard.Controls.Add(this.lblSummaryTitle);
            this.summaryCard.Controls.Add(this.dgvSummary);
            this.summaryCard.Controls.Add(this.lblGrandTotal);
            this.summaryCard.Controls.Add(this.lblPayment);
            this.summaryCard.Controls.Add(this.cmbPaymentMethod);
            this.summaryCard.Controls.Add(this.lblError);
            this.summaryCard.Controls.Add(this.btnConfirmPay);
            this.summaryCard.Location = new System.Drawing.Point(22, 102);
            this.summaryCard.Name = "summaryCard";
            this.summaryCard.Size = new System.Drawing.Size(495, 514);
            this.summaryCard.TabIndex = 1;

            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblSummaryTitle.Location = new System.Drawing.Point(18, 14);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(130, 21);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Order Summary";

            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.AllowUserToDeleteRows = false;
            this.dgvSummary.BackgroundColor = System.Drawing.Color.White;
            this.dgvSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSummary.Location = new System.Drawing.Point(18, 46);
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.RowHeadersVisible = false;
            this.dgvSummary.Size = new System.Drawing.Size(458, 255);
            this.dgvSummary.TabIndex = 1;

            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblGrandTotal.Location = new System.Drawing.Point(18, 314);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(214, 27);
            this.lblGrandTotal.TabIndex = 2;
            this.lblGrandTotal.Text = "Grand Total: BDT 0.00";

            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPayment.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPayment.Location = new System.Drawing.Point(18, 358);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(166, 19);
            this.lblPayment.TabIndex = 3;
            this.lblPayment.Text = "Select Payment Method:";

            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "bKash", "Nagad", "Card" });
            this.cmbPaymentMethod.Location = new System.Drawing.Point(208, 354);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(268, 27);
            this.cmbPaymentMethod.TabIndex = 4;

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(18, 392);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(458, 38);
            this.lblError.TabIndex = 5;
            this.lblError.Visible = false;

            this.btnConfirmPay.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnConfirmPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmPay.FlatAppearance.BorderSize = 0;
            this.btnConfirmPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnConfirmPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPay.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnConfirmPay.ForeColor = System.Drawing.Color.White;
            this.btnConfirmPay.Location = new System.Drawing.Point(18, 444);
            this.btnConfirmPay.Name = "btnConfirmPay";
            this.btnConfirmPay.Size = new System.Drawing.Size(458, 46);
            this.btnConfirmPay.TabIndex = 6;
            this.btnConfirmPay.Text = "Confirm & Pay";
            this.btnConfirmPay.UseVisualStyleBackColor = false;
            this.btnConfirmPay.Click += new System.EventHandler(this.BtnConfirmPay_Click);

            this.invoiceCard.BackColor = System.Drawing.Color.White;
            this.invoiceCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.invoiceCard.Controls.Add(this.lblInvoiceTitle);
            this.invoiceCard.Controls.Add(this.txtInvoice);
            this.invoiceCard.Controls.Add(this.btnPrintInvoice);
            this.invoiceCard.Controls.Add(this.btnSaveReceiptTxt);
            this.invoiceCard.Location = new System.Drawing.Point(533, 102);
            this.invoiceCard.Name = "invoiceCard";
            this.invoiceCard.Size = new System.Drawing.Size(505, 514);
            this.invoiceCard.TabIndex = 2;

            this.lblInvoiceTitle.AutoSize = true;
            this.lblInvoiceTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblInvoiceTitle.Location = new System.Drawing.Point(18, 14);
            this.lblInvoiceTitle.Name = "lblInvoiceTitle";
            this.lblInvoiceTitle.Size = new System.Drawing.Size(193, 21);
            this.lblInvoiceTitle.TabIndex = 0;
            this.lblInvoiceTitle.Text = "Formatted Sales Invoice";

            this.txtInvoice.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.txtInvoice.Font = new System.Drawing.Font("Consolas", 9.2F, System.Drawing.FontStyle.Regular);
            this.txtInvoice.Location = new System.Drawing.Point(18, 46);
            this.txtInvoice.Multiline = true;
            this.txtInvoice.Name = "txtInvoice";
            this.txtInvoice.ReadOnly = true;
            this.txtInvoice.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtInvoice.Size = new System.Drawing.Size(468, 382);
            this.txtInvoice.TabIndex = 1;
            this.txtInvoice.Text = "Complete 'Confirm & Pay' on the left to generate your official order invoice.";
            this.txtInvoice.WordWrap = false;

            this.btnPrintInvoice.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnPrintInvoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintInvoice.Enabled = false;
            this.btnPrintInvoice.FlatAppearance.BorderSize = 0;
            this.btnPrintInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnPrintInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintInvoice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
            this.btnPrintInvoice.Location = new System.Drawing.Point(18, 444);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.Size = new System.Drawing.Size(226, 46);
            this.btnPrintInvoice.TabIndex = 2;
            this.btnPrintInvoice.Text = "Print Invoice";
            this.btnPrintInvoice.UseVisualStyleBackColor = false;
            this.btnPrintInvoice.Click += new System.EventHandler(this.BtnPrintInvoice_Click);

            this.btnSaveReceiptTxt.BackColor = System.Drawing.Color.White;
            this.btnSaveReceiptTxt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveReceiptTxt.Enabled = false;
            this.btnSaveReceiptTxt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveReceiptTxt.FlatAppearance.BorderSize = 1;
            this.btnSaveReceiptTxt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReceiptTxt.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveReceiptTxt.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveReceiptTxt.Location = new System.Drawing.Point(260, 444);
            this.btnSaveReceiptTxt.Name = "btnSaveReceiptTxt";
            this.btnSaveReceiptTxt.Size = new System.Drawing.Size(226, 46);
            this.btnSaveReceiptTxt.TabIndex = 3;
            this.btnSaveReceiptTxt.Text = "Save Receipt (.txt)";
            this.btnSaveReceiptTxt.UseVisualStyleBackColor = false;
            this.btnSaveReceiptTxt.Click += new System.EventHandler(this.BtnSaveReceiptTxt_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.summaryCard);
            this.Controls.Add(this.invoiceCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerCheckoutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Checkout, Payment & Printable Invoice";
            this.Load += new System.EventHandler(this.CustomerCheckoutForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.summaryCard.ResumeLayout(false);
            this.summaryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            this.invoiceCard.ResumeLayout(false);
            this.invoiceCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel summaryCard;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.DataGridView dgvSummary;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnConfirmPay;
        private System.Windows.Forms.Panel invoiceCard;
        private System.Windows.Forms.Label lblInvoiceTitle;
        private System.Windows.Forms.TextBox txtInvoice;
        private System.Windows.Forms.Button btnPrintInvoice;
        private System.Windows.Forms.Button btnSaveReceiptTxt;
    }
}
