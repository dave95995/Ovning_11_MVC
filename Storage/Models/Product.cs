using System.ComponentModel.DataAnnotations;

namespace Storage.Models
{
	public class Product
	{
		public int Id { get; set; }

		[StringLength(30, MinimumLength = 1)]
		[Required]
		public string Name { get; set; }


		[Range(1, 10000)]
		public int Price { get; set; }



		[DataType(DataType.Date)]
		public DateTime Orderdate { get; set; }

		[StringLength(30, MinimumLength = 1)]
		[Required]
		public string Category { get; set; }


		[StringLength(30, MinimumLength = 1)]
		[Required]
		public string Shelf { get; set; }



		[Range(0, 10000)]
		public int Count { get; set; }

		[StringLength(50, MinimumLength = 1)]
		[Required]
		public string Description { get; set; }
	}
}
