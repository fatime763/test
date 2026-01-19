namespace VegetablesMVC.Models
{
    public class ProductImgModel:BaseModel
    {
        public string ImgUrl { get; set; }
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }
    }
}
