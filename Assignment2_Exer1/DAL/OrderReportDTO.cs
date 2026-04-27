using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OrderReportDTO
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string AgentName { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitAmount { get; set; }
        public decimal SubTotal { get; set; }
    }
}