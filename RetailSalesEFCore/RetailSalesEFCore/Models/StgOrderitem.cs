using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgOrderitem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPriceAtSale { get; set; }

    public decimal DiscountPercent { get; set; }

    public virtual StgOrder Order { get; set; } = null!;

    public virtual StgProduct Product { get; set; } = null!;
}
