using Microsoft.EntityFrameworkCore;
using Storage.Data;

namespace Storage.Models
{
	// Based on official Microsoft documentation:
	// https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/working-with-sql?view=aspnetcore-10.0&tabs=visual-studio

	public static class SeedData
	{
		public static void Initialize(IServiceProvider serviceProvider)
		{
			using (var context = new StorageContext(
				serviceProvider.GetRequiredService<
					DbContextOptions<StorageContext>>()))
			{
				// Look for any products.
				if (context.Product.Any())
				{
					return;   // DB has been seeded
				}
				context.Product.AddRange(
					new Product
					{
						Name = "Thinkpad X31",
						Price = 100,
						Orderdate = DateTime.Now,
						Category = "Personal computer",
						Shelf = "Shelf 1",
						Count = 10,
						Description = "This is a great laptop"
					},
					new Product
					{
						Name = "iPhone 12",
						Price = 200,
						Orderdate = DateTime.Now,
						Category = "Mobile phone",
						Shelf = "Shelf 2",
						Count = 15,
						Description = "This is a great phone"
					},
					new Product
					{
						Name = "Samsung Galaxy S21",
						Price = 250,
						Orderdate = DateTime.Now,
						Category = "Mobile phone",
						Shelf = "Shelf 2",
						Count = 20,
						Description = "This is another great phone"
					}, 
					new Product
					{
						Name = "Dell XPS 13",
						Price = 150,
						Orderdate = DateTime.Now,
						Category = "Personal computer",
						Shelf = "Shelf 1",
						Count = 5,
						Description = "This is a powerful laptop"
					}


				);
				context.SaveChanges();
			}
		}
	}
}
