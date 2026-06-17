using BibliotekaKlasa.Repository;
using Microsoft.AspNetCore.Mvc;
using RVS_Aplikacija.ViewModels;

namespace RVS_Aplikacija.Controllers
{
    public class NalogController : Controller
    {
        private readonly IConfiguration konfiguracija;

        public NalogController(IConfiguration konfiguracija)
        {
            this.konfiguracija = konfiguracija;
        }

        private string KonekcioniString()
        {
            return konfiguracija.GetConnectionString("FotoStudioBaza");
        }

        public IActionResult Prijava()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Prijava(PrijavaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            KorisnikRepo repo = new KorisnikRepo(KonekcioniString());

            var korisnik = repo.VratiPoKorisnickomImenu(model.KorisnickoIme);

            if (korisnik == null || korisnik.Lozinka != model.Lozinka)
            {
                ModelState.AddModelError("", "Pogrešno korisničko ime ili lozinka.");
                return View(model);
            }

            HttpContext.Session.SetInt32("KorisnikID", korisnik.KorisnikID);
            HttpContext.Session.SetString("KorisnickoIme", korisnik.KorisnickoIme);
            HttpContext.Session.SetString("ImePrezime", korisnik.Ime + " " + korisnik.Prezime);
            HttpContext.Session.SetString("Uloga", korisnik.Uloga);

            return RedirectToAction("Index", "Nalozi");
        }

        public IActionResult Odjava()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Prijava");
        }
    }
}