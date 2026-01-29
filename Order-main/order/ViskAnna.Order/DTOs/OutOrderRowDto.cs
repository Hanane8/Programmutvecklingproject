namespace ViskAnna.Order.DTOs;
public class OutOrderRowDto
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
}