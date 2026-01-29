using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViskAnna.Order.Models;

[Table("OutOrderRow")]
public partial class OutOrderRow
{
    public int outorder { get; set; }

    public int outorderrow { get; set; }

    public int? art_id { get; set; }

    public int? attr1_id { get; set; }

    public int? qty { get; set; }

    public double? price_exvat { get; set; }

    public double? price_incvat { get; set; }

    public double? discount { get; set; }

    public int? camp_id { get; set; }

    [Key]
    public int Id { get; set; }

    [ForeignKey("outorder")]
    [InverseProperty("OutOrderRows")]
    public virtual OutOrder outorderNavigation { get; set; } = null!;
}
