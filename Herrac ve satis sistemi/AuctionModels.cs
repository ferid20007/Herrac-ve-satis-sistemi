using System;
using System.Collections.Generic;
using System.Linq;

namespace Herrac_ve_satis_sistemi
{
    public enum ItemStatus { Aktiv, Satildi, Baglandi }

    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public decimal Balance { get; set; }
        public override string ToString() => FullName;
    }

    public class Bid
    {
        public int BidderId { get; set; }
        public string BidderName { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public override string ToString() => $"{CreatedAt:HH:mm:ss} — {BidderName}: {Amount:N0} AZN";
    }

    public class AuctionItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int SellerId { get; set; }
        public string SellerName { get; set; } = "";
        public decimal StartPrice { get; set; }
        public decimal MinIncrement { get; set; }
        public decimal? DirectBuyPrice { get; set; }
        public DateTime EndTime { get; set; }
        public ItemStatus Status { get; set; } = ItemStatus.Aktiv;
        public string WinnerName { get; set; } = "-";
        public List<Bid> Bids { get; set; } = new List<Bid>();

        public decimal CurrentPrice => Bids.Count > 0 ? Bids.Max(b => b.Amount) : StartPrice;
        public decimal NextMinBid => Bids.Count > 0 ? CurrentPrice + MinIncrement : StartPrice;
    }
}

