using ApplicationCore.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Infrastructure.Data
{
    public partial class BidContext : DbContext
    {
        public BidContext()
            : base("name=BidContext")
        {
        }

        public virtual DbSet<tb_BidProduct> tb_BidProduct { get; set; }
        public virtual DbSet<tb_Buyer> tb_Buyer { get; set; }
        public virtual DbSet<tb_Order> tb_Order { get; set; }
        public virtual DbSet<tb_Product> tb_Product { get; set; }
        public virtual DbSet<tb_SMSBuyerAuthData> tb_SMSBuyerAuthData { get; set; }
        public virtual DbSet<tb_SMSBuyerAuthSendlog> tb_SMSBuyerAuthSendlog { get; set; }
        public virtual DbSet<tb_Store> tb_Store { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tb_BidProduct>()
                .Property(e => e.BuyerId)
                .IsUnicode(false);

            modelBuilder.Entity<tb_BidProduct>()
                .Property(e => e.BiddingPrice)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_BidProduct>()
                .Property(e => e.LastPrice)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_Buyer>()
                .Property(e => e.BuyerId)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Buyer>()
                .Property(e => e.BuyerName)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Buyer>()
                .Property(e => e.BuyerPhone)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Order>()
                .Property(e => e.BuyerId)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Order>()
                .Property(e => e.FinalBidPrice)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_Product>()
                .Property(e => e.ReservePrice)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_Product>()
                .Property(e => e.PurchasePrice)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_SMSBuyerAuthData>()
                .Property(e => e.BuyerId)
                .IsUnicode(false);

            modelBuilder.Entity<tb_SMSBuyerAuthData>()
                .Property(e => e.AuthCode)
                .IsUnicode(false);

            modelBuilder.Entity<tb_SMSBuyerAuthSendlog>()
                .Property(e => e.BuyerId)
                .IsUnicode(false);

            modelBuilder.Entity<tb_SMSBuyerAuthSendlog>()
                .Property(e => e.BuyerPhone)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.MiniBid)
                .HasPrecision(12, 0);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.Notify)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.PaymentMethod)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.PayeeName)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.PayeePhone)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.BankName)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.BankAccount)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.StorePic)
                .IsUnicode(false);

            modelBuilder.Entity<tb_Store>()
                .Property(e => e.OtherMark)
                .IsUnicode(false);
        }
    }
}
