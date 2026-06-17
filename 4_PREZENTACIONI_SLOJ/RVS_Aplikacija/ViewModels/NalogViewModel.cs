using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace RVS_Aplikacija.ViewModels
{
    public class NalogViewModel
    {
        public int NalogID { get; set; }

        [Required(ErrorMessage = "Datum fotografisanja je obavezan.")]
        [Display(Name = "Datum fotografisanja")]
        [DataType(DataType.Date)]
        public DateTime DatumFotografisanja { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Klijent je obavezan.")]
        [Display(Name = "Klijent")]
        public int KlijentID { get; set; }

        [Required(ErrorMessage = "Fotograf je obavezan.")]
        [Display(Name = "Fotograf")]
        public int FotografID { get; set; }

        [Required(ErrorMessage = "Vreme početka je obavezno.")]
        [Display(Name = "Vreme početka")]
        [DataType(DataType.Time)]
        public TimeSpan VremePocetka { get; set; }

        [Required(ErrorMessage = "Vreme završetka je obavezno.")]
        [Display(Name = "Vreme završetka")]
        [DataType(DataType.Time)]
        public TimeSpan VremeZavrsetka { get; set; }

        [StringLength(500, ErrorMessage = "Napomena može imati najviše 500 karaktera.")]
        [Display(Name = "Napomena")]
        public string? Napomena { get; set; }

        public List<StavkaNalogaViewModel> Stavke { get; set; } = new List<StavkaNalogaViewModel>();

        public List<SelectListItem> Klijenti { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Fotografi { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> TipoviUsluga { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> DodatneUsluge { get; set; } = new List<SelectListItem>();
    }
}