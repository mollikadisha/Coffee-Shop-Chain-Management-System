using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CoffeeShopChain.UI
{
    public static class InvoiceHelper
    {
        private static string textToPrint = "";

        public static string BuildInvoiceText(int orderId, DateTime orderDate, string customerName, string paymentMethod, string status, DataTable itemsTable, decimal totalAmount)
        {
            StringBuilder sb = new StringBuilder();
            string line = new string('=', 74);
            string subLine = new string('-', 74);

            sb.AppendLine(line);
            sb.AppendLine("               BEAN & BREW COFFEE SHOP CHAIN - SALES INVOICE              ");
            sb.AppendLine(line);
            sb.AppendLine("Order ID       : #" + orderId);
            sb.AppendLine("Order Date     : " + orderDate.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Customer Name  : " + customerName);
            sb.AppendLine("Payment Method : " + paymentMethod);
            sb.AppendLine("Order Status   : " + status);
            sb.AppendLine(subLine);
            sb.AppendLine(string.Format("{0,-22} {1,-18} {2,5} {3,12} {4,13}", "Item", "Branch", "Qty", "Unit (BDT)", "Total (BDT)"));
            sb.AppendLine(subLine);

            if (itemsTable != null)
            {
                foreach (DataRow row in itemsTable.Rows)
                {
                    string itemName = "";
                    if (row["ProductName"] != DBNull.Value)
                    {
                        itemName = ShortenText(row["ProductName"].ToString(), 22);
                    }

                    string shopName = "";
                    if (row["ShopName"] != DBNull.Value)
                    {
                        shopName = row["ShopName"].ToString().Replace("Bean & Brew - ", "");
                        shopName = ShortenText(shopName, 18);
                    }

                    int qty = Convert.ToInt32(row["Quantity"]);
                    decimal unitPrice = Convert.ToDecimal(row["UnitPrice"]);
                    decimal subtotal = Convert.ToDecimal(row["Subtotal"]);

                    sb.AppendLine(string.Format("{0,-22} {1,-18} {2,5} {3,12:N2} {4,13:N2}", itemName, shopName, qty, unitPrice, subtotal));
                }
            }

            sb.AppendLine(subLine);
            sb.AppendLine(string.Format("{0,59} : BDT {1,8:N2}", "GRAND TOTAL", totalAmount));
            sb.AppendLine(line);
            sb.AppendLine("         Thank you for ordering from Bean & Brew Coffee Chain!            ");
            sb.AppendLine(line);

            return sb.ToString();
        }

        private static string ShortenText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            if (value.Length <= maxLength)
            {
                return value;
            }
            return value.Substring(0, maxLength - 2) + "..";
        }

        public static void ShowPrintPreview(Form owner, int orderId, string invoiceText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(invoiceText))
                {
                    MessageBox.Show("No invoice content available to print.", "Print Invoice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textToPrint = invoiceText;

                using (PrintDocument printDoc = new PrintDocument())
                {
                    printDoc.DocumentName = "BeanAndBrew_Invoice_" + orderId;
                    printDoc.PrintPage += PrintDoc_PrintPage;

                    using (PrintPreviewDialog previewDialog = new PrintPreviewDialog())
                    {
                        previewDialog.Document = printDoc;
                        previewDialog.Text = "Print Preview - Order #" + orderId + " Invoice";
                        previewDialog.Width = 820;
                        previewDialog.Height = 640;
                        previewDialog.StartPosition = FormStartPosition.CenterParent;
                        previewDialog.ShowDialog(owner);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open Print Preview. You can use Save Receipt (.txt) instead.\n" + ex.Message, "Print Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (Font printFont = new Font("Consolas", 10F, FontStyle.Regular))
            {
                e.Graphics.DrawString(textToPrint, printFont, Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top);
            }
            e.HasMorePages = false;
        }

        public static void SaveInvoiceAsText(Form owner, int orderId, string invoiceText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(invoiceText))
                {
                    MessageBox.Show("No invoice content available to save.", "Save Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Save Invoice Receipt";
                    saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    saveDialog.FileName = "Invoice_Order_" + orderId + ".txt";

                    if (saveDialog.ShowDialog(owner) == DialogResult.OK)
                    {
                        File.WriteAllText(saveDialog.FileName, invoiceText, Encoding.UTF8);
                        MessageBox.Show("Receipt saved to: " + saveDialog.FileName, "Receipt Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save receipt file: " + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
