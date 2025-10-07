using System;
using System.Collections.Generic;

namespace Practca5.Data;

public partial class Basket
{
    public int IdBasket { get; set; }

    public int? ItemId { get; set; }

    public int? UserId { get; set; }

    public int? Count { get; set; }


    public double Total => (double)Count * (double)Item.Price;
    

    public virtual Item? Item { get; set; }

    public virtual User? User { get; set; }
}
