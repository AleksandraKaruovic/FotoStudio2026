using BibliotekaKlasa.Repository;
using BibliotekaKlasa.ModeliPoslovneLogike;
using System.Net.Http.Json;

namespace PoslovnaLogika.Procesi
{
    public class ProcesNalogaZaFotografisanje
    {
        private readonly string konekcioniString;
        private readonly string proveraApiUrl;
        private readonly HttpClient httpClient;

        public ProcesNalogaZaFotografisanje(
            string konekcioniString,
            string proveraApiUrl,
            HttpClient httpClient)
        {
            this.konekcioniString = konekcioniString;
            this.proveraApiUrl = proveraApiUrl;
            this.httpClient = httpClient;
        }

        public async Task<int?> VratiIDAutomatskeDodatneUsluge(string tipUsluge)
        {
            if (string.IsNullOrWhiteSpace(tipUsluge))
            {
                return null;
            }

            string url = proveraApiUrl + tipUsluge;

            OdgovorDodatnaUsluga odgovor =
                await httpClient.GetFromJsonAsync<OdgovorDodatnaUsluga>(url);

            if (odgovor == null || string.IsNullOrWhiteSpace(odgovor.DodatnaUsluga))
            {
                return null;
            }

            DodatnaUslugaSPRepo dodatnaUslugaRepo =
                new DodatnaUslugaSPRepo(konekcioniString);

            var dodatneUsluge = dodatnaUslugaRepo.VratiSve();

            var dodatnaUsluga = dodatneUsluge
                .FirstOrDefault(d => d.NazivDodatneUsluge.Equals(
                    odgovor.DodatnaUsluga,
                    StringComparison.OrdinalIgnoreCase));

            if (dodatnaUsluga == null)
            {
                return null;
            }

            return dodatnaUsluga.DodatnaUslugaID;
        }
    }
}