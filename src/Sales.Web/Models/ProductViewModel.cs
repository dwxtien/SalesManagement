namespace Sales.Web.Models
{
    // Chỉ chứa các trường cần thiết cho việc hiển thị danh sách
    public class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; }
    public string CategoryName { get; set; }
}
}