namespace VegetablesMVC.Models
{
    public class ProductModel: BaseModel
    {
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public int CategoryId { get; set; }
        public CategoryModel Category { get; set; }
        public ICollection<ProductImgModel> ProductImages { get; set; }
    }
}
