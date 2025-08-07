namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.Store]")]
    public partial class tb_Store : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ShopId { get; set; }
        [StringLength(50)]
        public string ShopName { get; set; }
        public decimal MiniBid { get; set; }

        public int BidLimit { get; set; }

        [StringLength(100)]
        public string Notify { get; set; }

        [StringLength(100)]
        public string PaymentMethod { get; set; }

        public bool NoticeWinningBid { get; set; }

        public bool OverNoticeBid { get; set; }

        public int PaymentSettings { get; set; }

        [StringLength(50)]
        public string PayeeName { get; set; }

        [StringLength(50)]
        public string PayeePhone { get; set; }

        [StringLength(50)]
        public string BankName { get; set; }

        [StringLength(50)]
        public string BankAccount { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public string StorePic { get; set; }

        public string OtherMark { get; set; }

        public DateTime CreateDateTime { get; set; }

        public DateTime? UpdateTime { get; set; }
    }
}
