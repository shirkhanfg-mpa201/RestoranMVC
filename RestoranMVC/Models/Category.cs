using NuGet.Protocol;
using RestoranMVC.Models.Common;

namespace RestoranMVC.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Meal> Meals { get; set; }
    }
}
