using System;
using System.Collections.Generic;

namespace Practca5.Data;

public partial class Item
{
    public int IdItem { get; set; }

    public string? NameItem { get; set; }

    public string? Description { get; set; }

    public double? Price { get; set; }
    public int? StockQuantity { get; set; } = 0;

    
    public string? ImageUrl { get; set; }

    public virtual ICollection<Basket> Baskets { get; set; } = new List<Basket>();


}
