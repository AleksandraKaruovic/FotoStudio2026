using BibliotekaKlasa.Modeli;
using BibliotekaKlasa.Repository;
using Microsoft.AspNetCore.Mvc;

namespace REST_SERVIS_CRUD_Operacija.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DodatneUslugeController : ControllerBase
    {
        private readonly IConfiguration konfiguracija;

        public DodatneUslugeController(IConfiguration konfiguracija)
        {
            this.konfiguracija = konfiguracija;
        }

        private DodatnaUslugaSPRepo KreirajRepo()
        {
            string konekcioniString = konfiguracija.GetConnectionString("FotoStudioBaza");
            return new DodatnaUslugaSPRepo(konekcioniString);
        }

        [HttpGet]
        public IActionResult VratiSve()
        {
            var repo = KreirajRepo();
            var dodatneUsluge = repo.VratiSve();

            return Ok(dodatneUsluge);
        }

        [HttpGet("{id}")]
        public IActionResult VratiPoID(int id)
        {
            var repo = KreirajRepo();
            var dodatnaUsluga = repo.VratiPoID(id);

            if (dodatnaUsluga == null)
            {
                return NotFound();
            }

            return Ok(dodatnaUsluga);
        }

        [HttpPost]
        public IActionResult Dodaj([FromBody] DodatnaUsluga dodatnaUsluga)
        {
            var repo = KreirajRepo();
            repo.Dodaj(dodatnaUsluga);

            return Ok(new
            {
                poruka = "Dodatna usluga je uspešno dodata."
            });
        }

        [HttpPut("{id}")]
        public IActionResult Izmeni(int id, [FromBody] DodatnaUsluga dodatnaUsluga)
        {
            dodatnaUsluga.DodatnaUslugaID = id;

            var repo = KreirajRepo();
            repo.Izmeni(dodatnaUsluga);

            return Ok(new
            {
                poruka = "Dodatna usluga je uspešno izmenjena."
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Obrisi(int id)
        {
            var repo = KreirajRepo();
            repo.Obrisi(id);

            return Ok(new
            {
                poruka = "Dodatna usluga je uspešno obrisana."
            });
        }
    }
}