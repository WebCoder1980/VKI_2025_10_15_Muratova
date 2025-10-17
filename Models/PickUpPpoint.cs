using System;
using System.Collections.Generic;

namespace Smagin_2025_10_15.Models;

public partial class PickUpPpoint
{
    public int IdPickUpPpoint { get; set; }

    public string? AddressPickUpPpoint { get; set; }

    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
