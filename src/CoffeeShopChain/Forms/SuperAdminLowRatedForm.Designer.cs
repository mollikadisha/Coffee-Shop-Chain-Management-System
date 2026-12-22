namespace CoffeeShopChain.Forms
{
    partial class SuperAdminLowRatedForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.NumericUpDown nudThreshold;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblSummaryCount;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvLowRated;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnSuspendSelected;
        private System.Windows.Forms.Button btnBottomBack;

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
            this.btnHeaderBack = new System.Windows.Forms.Button();
            this.filterCard = new System.Windows.Forms.Panel();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.nudThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblSummaryCount = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvLowRated = new System.Windows.Forms.DataGridView();
            this.lblError = new System.Windows.Forms.Label();
            this.btnSuspendSelected = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.filterCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowRated)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1020, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(370, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Low-Rated Coffee Shop Branches";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(520, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Identify underperforming branches using GROUP BY + HAVING AVG(Rating) < Threshold";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(875, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterCard.Controls.Add(this.lblSummaryCount);
            this.filterCard.Controls.Add(this.btnReset);
            this.filterCard.Controls.Add(this.btnFilter);
            this.filterCard.Controls.Add(this.nudThreshold);
            this.filterCard.Controls.Add(this.lblThreshold);
            this.filterCard.Location = new System.Drawing.Point(22, 100);
            this.filterCard.Name = "filterCard";
            this.filterCard.Size = new System.Drawing.Size(976, 66);
            this.filterCard.TabIndex = 1;

            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThreshold.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblThreshold.Location = new System.Drawing.Point(16, 22);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(175, 17);
            this.lblThreshold.TabIndex = 0;
            this.lblThreshold.Text = "Average Rating Below (<):";

            this.nudThreshold.DecimalPlaces = 1;
            this.nudThreshold.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.nudThreshold.Increment = 0.5M;
            this.nudThreshold.Location = new System.Drawing.Point(205, 18);
            this.nudThreshold.Maximum = 5.0M;
            this.nudThreshold.Minimum = 1.0M;
            this.nudThreshold.Name = "nudThreshold";
            this.nudThreshold.Size = new System.Drawing.Size(90, 25);
            this.nudThreshold.TabIndex = 1;
            this.nudThreshold.Value = 2.5M;

            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(310, 15);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(115, 34);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);

            this.btnReset.BackColor = System.Drawing.Color.White;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.Location = new System.Drawing.Point(435, 15);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(115, 34);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset (2.5)";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

            this.lblSummaryCount.AutoSize = true;
            this.lblSummaryCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryCount.ForeColor = System.Drawing.Color.FromArgb(155, 28, 28);
            this.lblSummaryCount.Location = new System.Drawing.Point(575, 22);
            this.lblSummaryCount.Name = "lblSummaryCount";
            this.lblSummaryCount.Size = new System.Drawing.Size(200, 17);
            this.lblSummaryCount.TabIndex = 4;
            this.lblSummaryCount.Text = "Found 0 low-rated branch(es).";

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvLowRated);
            this.gridCard.Location = new System.Drawing.Point(22, 178);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(976, 336);
            this.gridCard.TabIndex = 2;

            this.dgvLowRated.AllowUserToAddRows = false;
            this.dgvLowRated.AllowUserToDeleteRows = false;
            this.dgvLowRated.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowRated.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowRated.Location = new System.Drawing.Point(14, 14);
            this.dgvLowRated.MultiSelect = false;
            this.dgvLowRated.Name = "dgvLowRated";
            this.dgvLowRated.ReadOnly = true;
            this.dgvLowRated.RowHeadersVisible = false;
            this.dgvLowRated.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowRated.Size = new System.Drawing.Size(946, 306);
            this.dgvLowRated.TabIndex = 0;
            this.dgvLowRated.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvLowRated_DataBindingComplete);

            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblError.Location = new System.Drawing.Point(22, 526);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(560, 40);
            this.lblError.TabIndex = 3;
            this.lblError.Visible = false;

            this.btnSuspendSelected.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSuspendSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuspendSelected.FlatAppearance.BorderSize = 0;
            this.btnSuspendSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspendSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSuspendSelected.ForeColor = System.Drawing.Color.White;
            this.btnSuspendSelected.Location = new System.Drawing.Point(604, 532);
            this.btnSuspendSelected.Name = "btnSuspendSelected";
            this.btnSuspendSelected.Size = new System.Drawing.Size(245, 46);
            this.btnSuspendSelected.TabIndex = 4;
            this.btnSuspendSelected.Text = "Suspend Selected Shop";
            this.btnSuspendSelected.UseVisualStyleBackColor = false;
            this.btnSuspendSelected.Click += new System.EventHandler(this.BtnSuspendSelected_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(863, 532);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(135, 46);
            this.btnBottomBack.TabIndex = 5;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 610);
            this.Controls.Add(this.btnBottomBack);
            this.Controls.Add(this.btnSuspendSelected);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.filterCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminLowRatedForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - Low-Rated Branches Report";
            this.Load += new System.EventHandler(this.SuperAdminLowRatedForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowRated)).EndInit();
            this.ResumeLayout(false);
        }
    }
}