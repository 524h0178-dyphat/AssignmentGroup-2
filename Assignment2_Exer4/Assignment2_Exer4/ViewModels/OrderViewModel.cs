using System;
using System.Collections.Generic;

namespace Assignment2_Exer4.ViewModels
{
    // Dữ liệu của Form gửi lên (Bao gồm Agent và Danh sách Item)
    public class OrderSubmitViewModel
    {
        public int AgentID { get; set; }
        public DateTime OrderDate { get; set; }
        public required List<OrderDetailSubmitModel> Details { get; set; }
    }

    public class OrderDetailSubmitModel
    {
        public int ItemID { get; set; }
        public int Quantity { get; set; }
    }
}