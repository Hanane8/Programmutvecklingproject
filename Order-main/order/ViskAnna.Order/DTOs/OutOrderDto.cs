namespace ViskAnna.Order.DTOs;
public class OutOrderDto
{
    public int? outorder { get; set; }
    public int? cust_id { get; set; }
    public string? del_city { get; set; } = null!;
    public int? del_country_id { get; set; }
    public string? inv_city { get; set; } = null!;
    public int? inv_country_id { get; set; }
    public DateTime? orderdate { get; set; }
    public DateTime? min_del_date { get; set; }
    public int? camp_id { get; set; }
    public double? discount { get; set; }
    public double? tot_value { get; set; }
    public string? cust_desc1 { get; set; } = null!;
    public string? cust_desc2 { get; set; } = null!;
    public int? bundle_id { get; set; }

    public List<OutOrderRowDto> OutOrderRows { get; set; } = new();
}