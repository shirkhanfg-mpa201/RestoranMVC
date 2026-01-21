using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranMVC.Models;

namespace RestoranMVC.Configuration
{
    public class MealConfiguration : IEntityTypeConfiguration<Meal>
    {
        public void Configure(EntityTypeBuilder<Meal> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
            builder.Property(x => x.ImageUrl).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.Price).IsRequired().HasPrecision(10,2);

            builder.ToTable(x =>
            {

                x.HasCheckConstraint("CK_Meal_Price", "[Price]>0");
            });


            builder.HasOne(x => x.Category).WithMany(x => x.Meals).HasForeignKey(x => x.CategoryId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
