using System.ComponentModel.DataAnnotations;

namespace RestoranMVC.ViewModels.MealViewModels
{
    public class MealGetVM
    {
        public int Id { get; set; }
        [Required,MinLength(3),MaxLength(256)]
        public string Name { get; set; }
        [Required, MaxLength(1024)]

        public string ImageUrl { get; set; }
        [Required, MinLength(3), MaxLength(512)]

        public string Description { get; set; }
        [Required, MinLength(3), MaxLength(256)]

        public string CategoryName { get; set; }
    }
}
