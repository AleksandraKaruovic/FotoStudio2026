using Microsoft.AspNetCore.Mvc;
using PoslovnaLogika.Pravila;

namespace RVS_REST_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveraApiController : ControllerBase
    {
        private readonly IWebHostEnvironment okruzenje;

        public ProveraApiController(IWebHostEnvironment okruzenje)
        {
            this.okruzenje = okruzenje;
        }

        [HttpGet("dodatna-usluga/{tipUsluge}")]
        public IActionResult VratiDodatnuUslugu(string tipUsluge)
        {
            string putanja = Path.Combine(
                okruzenje.ContentRootPath,
                "Ogranicenja",
                "pravilaDodatnihUsluga.xml"
            );

            ProveraDodatneUsluge provera = new ProveraDodatneUsluge(putanja);

            var pravilo = provera.VratiPraviloZaTip(tipUsluge);

            if (pravilo == null)
            {
                return NotFound(new
                {
                    poruka = "Za izabrani tip usluge ne postoji definisano pravilo."
                });
            }

            return Ok(new
            {
                tipUsluge = pravilo.TipUsluge,
                dodatnaUsluga = pravilo.DodatnaUsluga,
                dodatnaUslugaObavezna = pravilo.DodatnaUslugaObavezna,
                napomenaObavezna = pravilo.NapomenaObavezna,
                automatskoPopunjavanje = pravilo.AutomatskoPopunjavanje
            });
        }

        [HttpGet("provera")]
        public IActionResult ProveriDodatnuUslugu(
        string tipUsluge,
        string dodatnaUsluga,
        string napomena = "")
        {
            string putanja = Path.Combine(
                okruzenje.ContentRootPath,
                "Ogranicenja",
                "pravilaDodatnihUsluga.xml"
            );

            ProveraDodatneUsluge provera = new ProveraDodatneUsluge(putanja);

            var rezultat = provera.Proveri(tipUsluge, dodatnaUsluga, napomena);

            return Ok(rezultat);
        }
    }
}