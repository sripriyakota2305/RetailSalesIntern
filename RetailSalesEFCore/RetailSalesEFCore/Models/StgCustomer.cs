using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgCustomer
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string? Email { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public DateOnly? JoinDate { get; set; }

    public virtual ICollection<StgOrder> StgOrders { get; set; } = new List<StgOrder>();
}
