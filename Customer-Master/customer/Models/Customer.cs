using System;
using System.Collections.Generic;

namespace Viskanna.Customer.Models;

public partial class Customer
{
    public int CustId { get; set; }

    public string? CustDesc1 { get; set; }

    public string? CustDesc2 { get; set; }

    public string? InvAdress { get; set; }

    public string? InvZipcode { get; set; }

    public string? InvCity { get; set; }

    public DateOnly? AddressDate { get; set; }

    public int? LangId { get; set; }

    public DateOnly? PurchaseFirst { get; set; }

    public DateOnly? PurchaseLast { get; set; }

    public decimal? PurchaseSum { get; set; }

    public int? PurchaseCnt { get; set; }

    public int? PrevcuupdateReason { get; set; }

    public decimal? AmountCredited { get; set; }

    public int? CnaId { get; set; }

    public string? CustomerUuid { get; set; }
}
