using System;

namespace Assignment2_Exer4.ViewModels
{
    // Class chứa dữ liệu Top Sản Phẩm
    public class TopItemViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}