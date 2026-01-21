using System.ComponentModel.DataAnnotations;

namespace RestoranMVC.ViewModels.CategoryViewModels
{
    public class CategoryCreateVM
    {
        [Required,MinLength(3), MaxLength(256)]
        public string Name { get; set; }
    }
}
