using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgOrder
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly OrderDate { get; set; }

    public string OrderStatus { get; set; } = null!;

    public virtual StgCustomer Customer { get; set; } = null!;

    public virtual StgEmployee Employee { get; set; } = null!;

    public virtual ICollection<StgOrderitem> StgOrderitems { get; set; } = new List<StgOrderitem>();

    public virtual ICollection<StgPayment> StgPayments { get; set; } = new List<StgPayment>();
}
