using RestoranMVC.Models.Common;

namespace RestoranMVC.Models
{
    public class Meal:BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }

        public decimal Price { get; set; }

        public Category Category { get; set; }

        public int CategoryId { get; set; }


    }
}
