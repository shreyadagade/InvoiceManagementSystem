using System;
using System.Collections.Generic;

namespace Invoice_System_Project_18_02.Models;

public partial class Tblproduct
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public double? Rate { get; set; }

    public double? Gst { get; set; }

    public int? StockQuantity { get; set; }

    public virtual ICollection<TblinvoiceProduct> TblinvoiceProducts { get; set; } = new List<TblinvoiceProduct>();
}
