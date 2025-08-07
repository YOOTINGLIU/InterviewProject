namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.Buyer]")]
    public partial class tb_Buyer : BaseEntity
    {
        [Key]
        [StringLength(50)]
        public string BuyerId { get; set; }

        [Required]
        [StringLength(50)]
        public string BuyerName { get; set; }

        [StringLength(50)]
        public string BuyerPhone { get; set; }

        public int BuyerStatus { get; set; }

        public DateTime CreateDateTime { get; set; }

        public DateTime? LastLoginDateTime { get; set; }
    }
}
