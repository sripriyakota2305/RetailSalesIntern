using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Category { get; set; }

    public decimal UnitPrice { get; set; }

    public int StockQuantity { get; set; }

    public virtual ICollection<StgOrderitem> StgOrderitems { get; set; } = new List<StgOrderitem>();
}
