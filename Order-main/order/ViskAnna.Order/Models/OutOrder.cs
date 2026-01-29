using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViskAnna.Order.Models;

[Table("OutOrder")]
public partial class OutOrder
{
    [Key]
    public int outorder { get; set; }

    public int cust_id { get; set; }

    [StringLength(110)]
    public string del_city { get; set; } = null!;

    public int del_country_id { get; set; }

    [StringLength(110)]
    public string inv_city { get; set; } = null!;

    public int inv_country_id { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime orderdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime min_del_date { get; set; }

    public int camp_id { get; set; }

    public double discount { get; set; }

    public double tot_value { get; set; }

    [StringLength(110)]
    public string cust_desc1 { get; set; } = null!;

    [StringLength(110)]
    public string cust_desc2 { get; set; } = null!;

    public int bundle_id { get; set; }

    [InverseProperty("outorderNavigation")]
    public virtual ICollection<OutOrderRow> OutOrderRows { get; set; } = new List<OutOrderRow>();
}
