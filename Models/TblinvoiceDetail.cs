using System;
using System.Collections.Generic;

namespace Invoice_System_Project_18_02.Models;

public partial class TblinvoiceDetail
{
    public int InvoiceId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public double? TotalAmount { get; set; }

    public virtual Tblcustomer? Customer { get; set; }

    public virtual ICollection<TblinvoicePayment> TblinvoicePayments { get; set; } = new List<TblinvoicePayment>();

    public virtual ICollection<TblinvoiceProduct> TblinvoiceProducts { get; set; } = new List<TblinvoiceProduct>();
}
