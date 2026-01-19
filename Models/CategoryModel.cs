namespace VegetablesMVC.Models
{
    public class CategoryModel: BaseModel
    {
        public string Name { get; set; }
        public ICollection<ProductModel> Products { get; set; }
    }
}
