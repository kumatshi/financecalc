using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOPKART_App.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal PricePerUnit { get; set; }
        public int WarehouseID { get; set; }
        public Warehouse Warehouse { get; set; }
    }

}
