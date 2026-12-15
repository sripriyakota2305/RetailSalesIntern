using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgPayment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string PaymentStatus { get; set; } = null!;

    public virtual StgOrder Order { get; set; } = null!;
}
