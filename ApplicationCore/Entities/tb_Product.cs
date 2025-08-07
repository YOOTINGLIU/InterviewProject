namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.Product]")]
    public partial class tb_Product : BaseEntity
    {
        [Key]
        public long StoreProductId { get; set; }

        public long ShopId { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductLabel { get; set; }

        public int? ProductNO { get; set; }

        public int BiddingTime { get; set; }

        public decimal ReservePrice { get; set; }

        public decimal? PurchasePrice { get; set; }

        [StringLength(200)]
        public string ImgUrl { get; set; }

        public bool ProductStatus { get; set; }

        public int BiddingStatus { get; set; }

        public int IsAbandon { get; set; }

        public bool IsDel { get; set; }

        public DateTime CreateDateTime { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }
    }
}
