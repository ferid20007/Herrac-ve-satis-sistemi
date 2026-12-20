using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Herrac_ve_satis_sistemi
{
    public partial class Form1 : Form
    {
        private readonly List<User> _users = new List<User>();
        private readonly List<AuctionItem> _items = new List<AuctionItem>();
        private int _nextItemId = 1;

        public Form1()
        {
            InitializeComponent();
            SeedData();
            BindUsers();
            RefreshGrid();

            // Designer-də Name = tmrCountdown qoymusansa:
            tmrCountdown.Interval = 1000;
            tmrCountdown.Tick += tmrCountdown_Tick;
            tmrCountdown.Start();

            cmbUser.SelectedIndexChanged += (s, e) => { UpdateBalanceLabel(); UpdateDetailsPanel(); };
            dgvItems.SelectionChanged += (s, e) => UpdateDetailsPanel();
            btnPlaceBid.Click += btnPlaceBid_Click;
            btnBuyNow.Click += btnBuyNow_Click;
            btnNewAuction.Click += btnNewAuction_Click;
        }

        private void SeedData()
        {
            _users.Add(new User { Id = 1, FullName = "Əli Məmmədov", Balance = 5000 });
            _users.Add(new User { Id = 2, FullName = "Leyla Həsənova", Balance = 3500 });
            _users.Add(new User { Id = 3, FullName = "Orxan Quliyev", Balance = 8000 });

            var item1 = new AuctionItem
            {
                Id = _nextItemId++,
                Title = "iPhone 15 Pro (256GB)",
                SellerId = 1,
                SellerName = "Əli Məmmədov",
                StartPrice = 1500,
                MinIncrement = 50,
                DirectBuyPrice = 2200,
                EndTime = DateTime.Now.AddMinutes(3)
            };
            item1.Bids.Add(new Bid { BidderId = 2, BidderName = "Leyla Həsənova", Amount = 1750 });
            _items.Add(item1);

            _items.Add(new AuctionItem
            {
                Id = _nextItemId++,
                Title = "PlayStation 5 Slim",
                SellerId = 2,
                SellerName = "Leyla Həsənova",
                StartPrice = 700,
                MinIncrement = 25,
                DirectBuyPrice = 1050,
                EndTime = DateTime.Now.AddMinutes(5)
            });

            _items.Add(new AuctionItem
            {
                Id = _nextItemId++,
                Title = "Mexaniki Saat (Seiko)",
                SellerId = 3,
                SellerName = "Orxan Quliyev",
                StartPrice = 300,
                MinIncrement = 20,
                EndTime = DateTime.Now.AddMinutes(2)
            });
        }

        private User CurrentUser => cmbUser.SelectedItem as User;

        private AuctionItem SelectedItem
        {
            get
            {
                if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.Cells["ID"] == null) return null;
                int id = Convert.ToInt32(dgvItems.CurrentRow.Cells["ID"].Value);
                return _items.FirstOrDefault(x => x.Id == id);
            }
        }

        private void BindUsers()
        {
            cmbUser.DataSource = null;
            cmbUser.DataSource = _users;
            if (_users.Count > 0) cmbUser.SelectedIndex = 0;
            UpdateBalanceLabel();
        }

        private void UpdateBalanceLabel()
        {
            if (CurrentUser == null) return;
            lblBalance.Text = $"Balans: {CurrentUser.Balance:N0} AZN";
         //   lblStatusRight.Text = $"|  İstifadəçi: {CurrentUser.FullName}";
        }

        private void RefreshGrid()
        {
            int? selectedId = SelectedItem?.Id;

            dgvItems.DataSource = _items.Select(i => new
            {
                ID = i.Id,
                MəhsulAdı = i.Title,
                Satıcı = i.SellerName,
                BaşlanğıcQiymət = $"{i.StartPrice:N0} AZN",
                CariTəklif = $"{i.CurrentPrice:N0} AZN",
                İndiAlQiyməti = i.DirectBuyPrice.HasValue ? $"{i.DirectBuyPrice.Value:N0} AZN" : "Mövcud deyil",
                QalanVaxt = i.Status == ItemStatus.Aktiv && i.EndTime > DateTime.Now
                    ? $"{(i.EndTime - DateTime.Now):mm\\:ss}"
                    : "Bitib",
                Status = i.Status.ToString(),
                Qalib = i.WinnerName
            }).ToList();

          //  lblStatusCenter.Text = $"|  {_items.Count(x => x.Status == ItemStatus.Aktiv)} Aktiv hərrac";

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ID"].Value) == selectedId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            UpdateDetailsPanel();
        }

        private void UpdateDetailsPanel()
        {
            var item = SelectedItem;
            if (item == null) return;

            lblProdTitle.Text = item.Title;
            lblProdSeller.Text = $"Satıcı: {item.SellerName}  |  Status: {item.Status}";
            lblPriceVal.Text = $"Cari Qiymət: {item.CurrentPrice:N0} AZN";
            lblMinBidVal.Text = $"Min. növbəti təklif: {item.NextMinBid:N0} AZN";
            lblDirectVal.Text = item.DirectBuyPrice.HasValue
                ? $"İndi Al Qiyməti: {item.DirectBuyPrice.Value:N0} AZN"
                : "İndi Al Qiyməti: Mövcud deyil";

            bool isActive = item.Status == ItemStatus.Aktiv && DateTime.Now < item.EndTime;
            lblTimeVal.Text = isActive
                ? $"Qalan Vaxt: {(item.EndTime - DateTime.Now):mm\\:ss}"
                : $"Bitib (Qalib: {item.WinnerName})";

            numBidAmount.Minimum = 0;
            if (numBidAmount.Value < item.NextMinBid)
                numBidAmount.Value = item.NextMinBid;

            btnPlaceBid.Enabled = isActive;
            btnBuyNow.Enabled = isActive && item.DirectBuyPrice.HasValue;

            var history = item.Bids.OrderByDescending(b => b.CreatedAt).Select(b => b.ToString()).ToList();
            if (history.Count == 0) history.Add($"Başlanğıc qiymət: {item.StartPrice:N0} AZN");
            lstBids.DataSource = history;
        }

        private void tmrCountdown_Tick(object sender, EventArgs e)
        {
            bool settled = false;
            foreach (var item in _items.Where(x => x.Status == ItemStatus.Aktiv && DateTime.Now >= x.EndTime))
            {
                var topBid = item.Bids.OrderByDescending(b => b.Amount).FirstOrDefault();
                var winner = topBid == null ? null : _users.FirstOrDefault(u => u.Id == topBid.BidderId);
                var seller = _users.FirstOrDefault(u => u.Id == item.SellerId);

                if (topBid != null && winner != null && seller != null && winner.Balance >= topBid.Amount)
                {
                    winner.Balance -= topBid.Amount;
                    seller.Balance += topBid.Amount;
                    item.WinnerName = winner.FullName;
                    item.Status = ItemStatus.Satildi;
                }
                else
                {
                    item.Status = ItemStatus.Baglandi;
                }
                settled = true;
            }

            if (settled) { BindUsers(); RefreshGrid(); }
            else UpdateDetailsPanel();
        }

        private void btnPlaceBid_Click(object sender, EventArgs e)
        {
            var item = SelectedItem;
            var user = CurrentUser;
            if (item == null || user == null) return;

            if (user.Id == item.SellerId) { MessageBox.Show("Öz məhsulunuza təklif verə bilməzsiniz."); return; }
            if (numBidAmount.Value < item.NextMinBid) { MessageBox.Show($"Minimum təklif {item.NextMinBid:N0} AZN olmalıdır."); return; }
            if (user.Balance < numBidAmount.Value) { MessageBox.Show("Balans kifayət etmir."); return; }

            item.Bids.Add(new Bid { BidderId = user.Id, BidderName = user.FullName, Amount = numBidAmount.Value });
            RefreshGrid();
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            var item = SelectedItem;
            var buyer = CurrentUser;
            if (item == null || buyer == null || !item.DirectBuyPrice.HasValue) return;
            if (buyer.Id == item.SellerId) { MessageBox.Show("Öz məhsulunuzu ala bilməzsiniz."); return; }

            decimal price = item.DirectBuyPrice.Value;
            if (buyer.Balance < price) { MessageBox.Show("Balans kifayət etmir."); return; }

            var seller = _users.FirstOrDefault(u => u.Id == item.SellerId);
            buyer.Balance -= price;
            if (seller != null) seller.Balance += price;

            item.WinnerName = buyer.FullName;
            item.Status = ItemStatus.Satildi;
            MessageBox.Show($"\"{item.Title}\" {price:N0} AZN-ə alındı!");
            BindUsers();
            RefreshGrid();
        }

        private void btnNewAuction_Click(object sender, EventArgs e)
        {
            if (CurrentUser == null) return;
            using (var dlg = new NewAuctionDialog(CurrentUser))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    dlg.CreatedItem.Id = _nextItemId++;
                    _items.Add(dlg.CreatedItem);
                    RefreshGrid();
                }
            }
        }
    } 

}

