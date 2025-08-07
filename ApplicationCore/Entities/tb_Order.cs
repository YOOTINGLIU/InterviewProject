namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.Order]")]
    public partial class tb_Order : BaseEntity
    {
        [Key]
        public long OrderId { get; set; }

        public long StoreProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string BuyerId { get; set; }

        public decimal FinalBidPrice { get; set; }

        public DateTime CreateDateTime { get; set; }
    }
}
