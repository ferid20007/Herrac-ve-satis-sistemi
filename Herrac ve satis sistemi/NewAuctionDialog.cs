using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Herrac_ve_satis_sistemi
{
    public class NewAuctionDialog : Form
    {
        public AuctionItem CreatedItem { get; private set; }
        private readonly User _seller;
        private readonly TextBox txtTitle = new TextBox { Location = new Point(170, 22), Width = 170 };
        private readonly NumericUpDown numStart = new NumericUpDown { Location = new Point(170, 62), Width = 170, Minimum = 1, Maximum = 1000000, Value = 100 };
        private readonly NumericUpDown numStep = new NumericUpDown { Location = new Point(170, 102), Width = 170, Minimum = 1, Maximum = 100000, Value = 10 };
        private readonly NumericUpDown numDirect = new NumericUpDown { Location = new Point(170, 142), Width = 170, Minimum = 0, Maximum = 1000000, Value = 0 };
        private readonly NumericUpDown numMinutes = new NumericUpDown { Location = new Point(170, 182), Width = 170, Minimum = 1, Maximum = 1440, Value = 5 };

        public NewAuctionDialog(User seller)
        {
            _seller = seller;
            Text = "Yeni Hərrac Əlavə Et";
            Size = new Size(380, 310);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Məhsul:", Location = new Point(25, 25), AutoSize = true }, txtTitle,
                new Label { Text = "Başlanğıc:", Location = new Point(25, 65), AutoSize = true }, numStart,
                new Label { Text = "Artım:", Location = new Point(25, 105), AutoSize = true }, numStep,
                new Label { Text = "İndi al (0=yox):", Location = new Point(25, 145), AutoSize = true }, numDirect,
                new Label { Text = "Müddət (dəq):", Location = new Point(25, 185), AutoSize = true }, numMinutes
            });

            var btn = new Button { Text = "Yarat", Location = new Point(170, 225), Width = 170, Height = 34 };
            btn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Ad yazın."); return; }
                CreatedItem = new AuctionItem
                {
                    Title = txtTitle.Text.Trim(),
                    SellerId = _seller.Id,
                    SellerName = _seller.FullName,
                    StartPrice = numStart.Value,
                    MinIncrement = numStep.Value,
                    DirectBuyPrice = numDirect.Value > 0 ? numDirect.Value : (decimal?)null,
                    EndTime = DateTime.Now.AddMinutes((double)numMinutes.Value)
                };
                DialogResult = DialogResult.OK;
            };
            Controls.Add(btn);
        }
    }
}

