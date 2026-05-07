namespace Invoice_System_Project_18_02.Models
{
    public class ProductModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public float Rate { get; set; } 
        public float Gst { get; set; }
        public int StockQuantity { get; set; }

    }
}
