using BibliotekaKlasa.Modeli;
using BibliotekaKlasa.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RVS_Aplikacija.ViewModels;
using BibliotekaKlasa.EF;
using Microsoft.EntityFrameworkCore;
using PoslovnaLogika.Procesi;
using PoslovnaLogika.Pravila;

namespace RVS_Aplikacija.Controllers
{
    public class NaloziController : Controller
    {
        private readonly IConfiguration konfiguracija;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly FotoStudioDbContext dbContext;

        public NaloziController(
            IConfiguration konfiguracija,
            IHttpClientFactory httpClientFactory,
            FotoStudioDbContext dbContext)
        {
            this.konfiguracija = konfiguracija;
            this.httpClientFactory = httpClientFactory;
            this.dbContext = dbContext;
        }

        private string KonekcioniString()
        {
            return konfiguracija.GetConnectionString("FotoStudioBaza");
        }

        private bool KorisnikJePrijavljen()
        {
            return HttpContext.Session.GetInt32("KorisnikID") != null;
        }

        private string NazivTipaUsluge(int tipUslugeID)
        {
            TipUslugeRepo tipUslugeRepo = new TipUslugeRepo(dbContext);

            var tip = tipUslugeRepo.VratiPoID(tipUslugeID);

            if (tip == null)
            {
                return "";
            }

            return tip.NazivTipa;
        }

        private string NazivDodatneUsluge(int? dodatnaUslugaID)
        {
            if (!dodatnaUslugaID.HasValue)
            {
                return "";
            }

            DodatnaUslugaSPRepo dodatnaUslugaRepo =
                new DodatnaUslugaSPRepo(KonekcioniString());

            var dodatna = dodatnaUslugaRepo.VratiPoID(dodatnaUslugaID.Value);

            if (dodatna == null)
            {
                return "";
            }

            return dodatna.NazivDodatneUsluge;
        }

        private void ProveriPoslovnoPravilo(NalogViewModel model)
        {
            if (model.Stavke == null || model.Stavke.Count == 0)
            {
                ModelState.AddModelError("", "Nalog mora imati najmanje jednu stavku usluge.");
                return;
            }

            var stavka = model.Stavke[0];

            string tipUsluge = NazivTipaUsluge(stavka.TipUslugeID);
            string dodatnaUsluga = NazivDodatneUsluge(stavka.DodatnaUslugaID);

            string putanja = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Ogranicenja",
                "pravilaDodatnihUsluga.xml"
            );

            ProveraDodatneUsluge provera = new ProveraDodatneUsluge(putanja);

            var rezultat = provera.Proveri(
                tipUsluge,
                dodatnaUsluga,
                model.Napomena
            );

            if (!rezultat.Ispravno)
            {
                ModelState.AddModelError("", rezultat.Poruka);
            }
        }

        public IActionResult Index(string filter)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());

            List<NalogZaFotografisanje> nalozi;

            if (string.IsNullOrWhiteSpace(filter))
            {
                nalozi = repo.VratiSve();
            }
            else
            {
                nalozi = repo.VratiPoFilteru(filter);
            }

            KlijentRepo klijentRepo = new KlijentRepo(KonekcioniString());
            KorisnikRepo korisnikRepo = new KorisnikRepo(KonekcioniString());

            ViewBag.Klijenti = klijentRepo.VratiSve();
            ViewBag.Fotografi = korisnikRepo.VratiSve();

            ViewBag.Filter = filter;

            return View(nalozi);
        }

        public IActionResult Detalji(int id)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());
            NalogZaFotografisanje nalog = repo.VratiPoID(id);

            if (nalog == null)
            {
                return NotFound();
            }

            KlijentRepo klijentRepo = new KlijentRepo(KonekcioniString());
            KorisnikRepo korisnikRepo = new KorisnikRepo(KonekcioniString());
            DodatnaUslugaSPRepo dodatnaUslugaRepo = new DodatnaUslugaSPRepo(KonekcioniString());

            ViewBag.Klijent = klijentRepo.VratiPoID(nalog.KlijentID);

            ViewBag.Fotograf = korisnikRepo.VratiSve()
                .FirstOrDefault(k => k.KorisnikID == nalog.FotografID);

            ViewBag.DodatneUsluge = dodatnaUslugaRepo.VratiSve();

            TipUslugeRepo tipUslugeRepo = new TipUslugeRepo(dbContext);

            ViewBag.TipoviUsluga = tipUslugeRepo.VratiSve()
                .ToDictionary(t => t.TipUslugeID, t => t.NazivTipa);

            return View(nalog);
        }

        public IActionResult Dodaj()
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogViewModel model = new NalogViewModel();
            PopuniPadajuceListe(model);

            model.Stavke.Add(new StavkaNalogaViewModel());

            return View(model);
        }

        [HttpPost]
        public IActionResult Dodaj(NalogViewModel model)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            if (model.VremeZavrsetka <= model.VremePocetka)
            {
                ModelState.AddModelError("VremeZavrsetka", "Vreme završetka mora biti posle vremena početka.");
            }

            ProveriPoslovnoPravilo(model);

            if (!ModelState.IsValid)
            {
                PopuniPadajuceListe(model);
                return View(model);
            }

            NalogZaFotografisanje nalog = new NalogZaFotografisanje
            {
                DatumFotografisanja = model.DatumFotografisanja,
                KlijentID = model.KlijentID,
                FotografID = model.FotografID,
                VremePocetka = model.VremePocetka,
                VremeZavrsetka = model.VremeZavrsetka,
                Napomena = model.Napomena,
                Stavke = model.Stavke.Select(s => new StavkaNaloga
                {
                    TipUslugeID = s.TipUslugeID,
                    DodatnaUslugaID = s.DodatnaUslugaID,
                    Trajanje = s.Trajanje,
                    Cena = s.Cena
                }).ToList()
            };

            NalogRepo repo = new NalogRepo(KonekcioniString());
            repo.Dodaj(nalog);

            return RedirectToAction("Index");
        }

        public IActionResult Izmeni(int id)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());
            NalogZaFotografisanje nalog = repo.VratiPoID(id);

            if (nalog == null)
            {
                return NotFound();
            }

            NalogViewModel model = new NalogViewModel
            {
                NalogID = nalog.NalogID,
                DatumFotografisanja = nalog.DatumFotografisanja,
                KlijentID = nalog.KlijentID,
                FotografID = nalog.FotografID,
                VremePocetka = nalog.VremePocetka,
                VremeZavrsetka = nalog.VremeZavrsetka,
                Napomena = nalog.Napomena,
                Stavke = nalog.Stavke.Select(s => new StavkaNalogaViewModel
                {
                    StavkaID = s.StavkaID,
                    TipUslugeID = s.TipUslugeID,
                    DodatnaUslugaID = s.DodatnaUslugaID,
                    Trajanje = s.Trajanje,
                    Cena = s.Cena
                }).ToList()
            };

            if (model.Stavke.Count == 0)
            {
                model.Stavke.Add(new StavkaNalogaViewModel());
            }

            PopuniPadajuceListe(model);

            return View(model);
        }

        [HttpPost]
        public IActionResult Izmeni(NalogViewModel model)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            if (model.VremeZavrsetka <= model.VremePocetka)
            {
                ModelState.AddModelError("VremeZavrsetka", "Vreme završetka mora biti posle vremena početka.");
            }

            ProveriPoslovnoPravilo(model);

            if (!ModelState.IsValid)
            {
                PopuniPadajuceListe(model);
                return View(model);
            }

            NalogZaFotografisanje nalog = new NalogZaFotografisanje
            {
                NalogID = model.NalogID,
                DatumFotografisanja = model.DatumFotografisanja,
                KlijentID = model.KlijentID,
                FotografID = model.FotografID,
                VremePocetka = model.VremePocetka,
                VremeZavrsetka = model.VremeZavrsetka,
                Napomena = model.Napomena,
                Stavke = model.Stavke.Select(s => new StavkaNaloga
                {
                    StavkaID = s.StavkaID,
                    NalogID = model.NalogID,
                    TipUslugeID = s.TipUslugeID,
                    DodatnaUslugaID = s.DodatnaUslugaID,
                    Trajanje = s.Trajanje,
                    Cena = s.Cena
                }).ToList()
            };

            NalogRepo repo = new NalogRepo(KonekcioniString());
            repo.Izmeni(nalog);

            return RedirectToAction("Index");
        }

        public IActionResult Obrisi(int id)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());
            NalogZaFotografisanje nalog = repo.VratiPoID(id);

            if (nalog == null)
            {
                return NotFound();
            }

            return View(nalog);
        }

        [HttpPost]
        [ActionName("Obrisi")]
        public IActionResult ObrisiPotvrda(int id)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());
            repo.Obrisi(id);

            return RedirectToAction("Index");
        }

        private void PopuniPadajuceListe(NalogViewModel model)
        {
            KlijentRepo klijentRepo = new KlijentRepo(KonekcioniString());
            KorisnikRepo korisnikRepo = new KorisnikRepo(KonekcioniString());
            DodatnaUslugaSPRepo dodatnaUslugaRepo = new DodatnaUslugaSPRepo(KonekcioniString());
            TipUslugeRepo tipUslugeRepo = new TipUslugeRepo(dbContext);

            model.Klijenti = klijentRepo.VratiSve()
                .Select(k => new SelectListItem
                {
                    Value = k.KlijentID.ToString(),
                    Text = k.Ime + " " + k.Prezime
                })
                .ToList();

            model.Fotografi = korisnikRepo.VratiSve()
                .Where(k => k.Uloga == "Fotograf" || k.Uloga == "Administrator")
                .Select(k => new SelectListItem
                {
                    Value = k.KorisnikID.ToString(),
                    Text = k.Ime + " " + k.Prezime
                })
                .ToList();

            model.TipoviUsluga = tipUslugeRepo.VratiSve()
                .Select(t => new SelectListItem
                {
                    Value = t.TipUslugeID.ToString(),
                    Text = t.NazivTipa
                })
                .ToList();

            model.DodatneUsluge = dodatnaUslugaRepo.VratiSve()
                .Select(d => new SelectListItem
                {
                    Value = d.DodatnaUslugaID.ToString(),
                    Text = d.NazivDodatneUsluge
                })
                .ToList();
        }

        [HttpGet]
        public async Task<IActionResult> VratiDodatnuUsluguZaTip(string tipUsluge)
        {
            if (!KorisnikJePrijavljen())
            {
                return Unauthorized("Korisnik nije prijavljen.");
            }

            try
            {
                if (string.IsNullOrWhiteSpace(tipUsluge))
                {
                    return BadRequest("Tip usluge nije prosleđen.");
                }

                string osnovniUrl = konfiguracija["Servisi:ProveraApiUrl"];

                if (string.IsNullOrWhiteSpace(osnovniUrl))
                {
                    return BadRequest("ProveraApiUrl nije podešen u appsettings.json.");
                }

                HttpClient klijent = httpClientFactory.CreateClient();

                ProcesNalogaZaFotografisanje proces =
                    new ProcesNalogaZaFotografisanje(
                        KonekcioniString(),
                        osnovniUrl,
                        klijent);

                int? dodatnaUslugaID =
                    await proces.VratiIDAutomatskeDodatneUsluge(tipUsluge);

                if (dodatnaUslugaID == null)
                {
                    return NotFound("Nije pronađena odgovarajuća dodatna usluga.");
                }

                DodatnaUslugaSPRepo dodatnaUslugaRepo =
                    new DodatnaUslugaSPRepo(KonekcioniString());

                var dodatnaUsluga = dodatnaUslugaRepo.VratiPoID(dodatnaUslugaID.Value);

                if (dodatnaUsluga == null)
                {
                    return NotFound("Dodatna usluga ne postoji u bazi.");
                }

                return Json(new
                {
                    dodatnaUslugaID = dodatnaUsluga.DodatnaUslugaID,
                    nazivDodatneUsluge = dodatnaUsluga.NazivDodatneUsluge
                });
            }
            catch (Exception ex)
            {
                return BadRequest("Greška: " + ex.Message);
            }
        }

        public IActionResult StampaSpiska(string filter)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());

            List<NalogZaFotografisanje> nalozi;

            if (string.IsNullOrWhiteSpace(filter))
            {
                nalozi = repo.VratiSve();
            }
            else
            {
                nalozi = repo.VratiPoFilteru(filter);
            }

            KlijentRepo klijentRepo = new KlijentRepo(KonekcioniString());
            KorisnikRepo korisnikRepo = new KorisnikRepo(KonekcioniString());

            ViewBag.Klijenti = klijentRepo.VratiSve();
            ViewBag.Fotografi = korisnikRepo.VratiSve();

            ViewBag.Filter = filter;

            return View(nalozi);
        }

        public IActionResult StampaDokumenta(int id)
        {
            if (!KorisnikJePrijavljen())
            {
                return RedirectToAction("Prijava", "Nalog");
            }

            NalogRepo repo = new NalogRepo(KonekcioniString());
            NalogZaFotografisanje nalog = repo.VratiPoID(id);

            if (nalog == null)
            {
                return NotFound();
            }

            KlijentRepo klijentRepo = new KlijentRepo(KonekcioniString());
            KorisnikRepo korisnikRepo = new KorisnikRepo(KonekcioniString());
            DodatnaUslugaSPRepo dodatnaUslugaRepo = new DodatnaUslugaSPRepo(KonekcioniString());

            ViewBag.Klijent = klijentRepo.VratiPoID(nalog.KlijentID);

            var fotograf = korisnikRepo.VratiSve()
                .FirstOrDefault(k => k.KorisnikID == nalog.FotografID);

            ViewBag.Fotograf = fotograf;

            ViewBag.DodatneUsluge = dodatnaUslugaRepo.VratiSve();

            TipUslugeRepo tipUslugeRepo = new TipUslugeRepo(dbContext);

            ViewBag.TipoviUsluga = tipUslugeRepo.VratiSve()
                .ToDictionary(t => t.TipUslugeID, t => t.NazivTipa);

            return View(nalog);
        }
    }
}