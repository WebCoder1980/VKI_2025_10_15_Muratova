using System;
using System.Collections.Generic;

namespace Smagin_2025_10_15.Models;

public partial class StatusOrder
{
    public int IdStatusOrder { get; set; }

    public string StatusOrderName { get; set; } = null!;

    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();
}
