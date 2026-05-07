using System;
using System.Collections.Generic;

namespace Invoice_System_Project_18_02.Models;

public partial class TblinvoicePayment
{
    public int PaymentId { get; set; }

    public int? InvoiceId { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? PaymentMode { get; set; }

    public double? PaymentAmount { get; set; }

    public string? PaymentDescription { get; set; }

    public virtual TblinvoiceDetail? Invoice { get; set; }
}
