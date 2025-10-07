using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practca5.Views
{
    internal static class Session
    {
        public static Data.Login? CurrentLogin { get; set; }
        public static Data.Item? CurrentItem { get; set; }
    }
}
