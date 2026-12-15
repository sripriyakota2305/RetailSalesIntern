using System;
using System.Collections.Generic;

namespace RetailSalesEFCore.Models;

public partial class StgEmployee
{
    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = null!;

    public string? JobTitle { get; set; }

    public string? OfficeLocation { get; set; }

    public DateOnly? HireDate { get; set; }

    public virtual ICollection<StgOrder> StgOrders { get; set; } = new List<StgOrder>();
}
