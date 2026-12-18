using System.ComponentModel.DataAnnotations;

namespace SklepInternetowy.Models
{
    public class Product
    {
        public required int Id { get; set; }
        [Display(Name = "Nazwa")]
        [Required(ErrorMessage = "Podaj nazwe produktu.")]
        public required string Name { get; set; }
        [Display(Name = "Opis")]
        public string? Description { get; set; }
        [Display(Name = "Cena")]
        [Required(ErrorMessage = "Podaj cene produktu.")]
        public required decimal? Price { get; set; }
        [Display(Name = "Ilość w magazynie")]
        public int Stock { get; set; } = 0;
    }
}
