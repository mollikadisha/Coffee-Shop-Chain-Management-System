using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopChain.UI
{
    // Coffee theme colors and fonts
    public static class ThemeHelper
    {
        public static readonly Color WarmCream = ColorTranslator.FromHtml("#F8F3EE");
        public static readonly Color DarkEspresso = ColorTranslator.FromHtml("#4B2E2B");
        public static readonly Color Caramel = ColorTranslator.FromHtml("#C68B59");
        public static readonly Color CardBackground = Color.White;
        public static readonly Color TextDark = ColorTranslator.FromHtml("#2B1B17");
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#6F5B53");
        public static readonly Color ErrorRed = ColorTranslator.FromHtml("#C0392B");
        public static readonly Color BorderLight = ColorTranslator.FromHtml("#DECFC2");

        public static readonly Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font LabelFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font ErrorFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static void ApplyFormTheme(Form form, string windowTitle, int width, int height)
        {
            form.Text = windowTitle;
            form.ClientSize = new Size(width, height);
            form.BackColor = WarmCream;
            form.ForeColor = TextDark;
            form.Font = InputFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Panel CreateHeaderPanel(string titleText, string subtitleText, int height = 85)
        {
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = height;
            headerPanel.BackColor = DarkEspresso;
            headerPanel.Padding = new Padding(24, 14, 24, 14);

            Label lblTitle = new Label();
            lblTitle.Text = titleText;
            lblTitle.Font = TitleFont;
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 14);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = subtitleText;
            lblSubtitle.Font = SubtitleFont;
            lblSubtitle.ForeColor = WarmCream;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(26, 48);

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            return headerPanel;
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = DarkEspresso;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Caramel;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleAccentButton(Button button)
        {
            button.BackColor = Caramel;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = DarkEspresso;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Color.White;
            button.ForeColor = DarkEspresso;
            button.Font = ButtonFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = DarkEspresso;
            button.FlatAppearance.BorderSize = 1;
            button.Cursor = Cursors.Hand;
        }

        public static Label CreateErrorLabel(int x, int y, int width)
        {
            Label lbl = new Label();
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(width, 38);
            lbl.Font = ErrorFont;
            lbl.ForeColor = ErrorRed;
            lbl.BackColor = Color.Transparent;
            lbl.Text = "";
            lbl.Visible = false;
            return lbl;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BorderLight;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = DarkEspresso;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = LabelFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = DarkEspresso;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = InputFont;
            grid.DefaultCellStyle.SelectionBackColor = Caramel;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = WarmCream;

            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 30;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
