using System.ComponentModel.DataAnnotations;

namespace RestoranMVC.ViewModels.CategoryViewModels
{
    public class CategoryGetVM
    {

        public int Id { get; set; }
        [Required, MinLength(3), MaxLength(256)]
        public string Name { get; set; }
    }
}
