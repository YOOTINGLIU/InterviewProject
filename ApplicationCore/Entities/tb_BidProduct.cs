namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.BidProduct]")]
    public partial class tb_BidProduct : BaseEntity
    {
        [Key]
        public long BidId { get; set; }

        public long StoreProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string BuyerId { get; set; }

        public decimal BiddingPrice { get; set; }

        public decimal LastPrice { get; set; }

        public DateTime CreateDateTime { get; set; }
    }
}
