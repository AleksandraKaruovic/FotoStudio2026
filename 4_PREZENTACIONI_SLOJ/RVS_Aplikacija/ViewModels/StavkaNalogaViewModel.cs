using System.ComponentModel.DataAnnotations;

namespace RVS_Aplikacija.ViewModels
{
    public class StavkaNalogaViewModel
    {
        public int StavkaID { get; set; }

        [Required(ErrorMessage = "Tip usluge je obavezan.")]
        [Display(Name = "Tip usluge")]
        public int TipUslugeID { get; set; }

        [Display(Name = "Dodatna usluga")]
        public int? DodatnaUslugaID { get; set; }

        [Required(ErrorMessage = "Trajanje je obavezno.")]
        [Range(1, 1000, ErrorMessage = "Trajanje mora biti veće od 0.")]
        [Display(Name = "Trajanje")]
        public int Trajanje { get; set; }

        [Required(ErrorMessage = "Cena je obavezna.")]
        [Range(0.01, 1000000, ErrorMessage = "Cena mora biti veća od 0.")]
        [Display(Name = "Cena")]
        public decimal Cena { get; set; }
    }
}