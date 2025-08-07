namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.SMSBuyerAuthData]")]
    public partial class tb_SMSBuyerAuthData : BaseEntity
    {
        [Key]
        public long AuthId { get; set; }

        [Required]
        [StringLength(50)]
        public string BuyerId { get; set; }

        [StringLength(10)]
        public string AuthCode { get; set; }

        public int? AuthStatus { get; set; }

        public DateTime? ExpireDateTime { get; set; }

        public DateTime CreateDateTime { get; set; }
    }
}
