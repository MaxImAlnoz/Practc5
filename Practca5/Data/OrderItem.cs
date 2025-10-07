using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practca5.Data
{
    public partial class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; } // цена на момент заказа

        public virtual Order Order { get; set; } = null!;
        public virtual Item Item { get; set; } = null!;
    }
}
