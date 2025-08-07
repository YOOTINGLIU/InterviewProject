namespace ApplicationCore.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("[tb.SMSBuyerAuthSendlog]")]
    public partial class tb_SMSBuyerAuthSendlog : BaseEntity
    {
        [Key]
        public long LogId { get; set; }

        [StringLength(50)]
        public string BuyerId { get; set; }

        [StringLength(50)]
        public string BuyerPhone { get; set; }

        [Required]
        [StringLength(256)]
        public string SMSMsg { get; set; }

        public DateTime CreateDateTime { get; set; }
    }
}
