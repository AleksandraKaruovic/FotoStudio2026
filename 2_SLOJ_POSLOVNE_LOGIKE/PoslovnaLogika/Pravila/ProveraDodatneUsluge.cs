using BibliotekaKlasa.ModeliPoslovneLogike;
using System.Xml.Linq;

namespace PoslovnaLogika.Pravila
{
    public class ProveraDodatneUsluge
    {
        private readonly string putanjaDoXmlFajla;

        public ProveraDodatneUsluge(string putanjaDoXmlFajla)
        {
            this.putanjaDoXmlFajla = putanjaDoXmlFajla;
        }

        public List<PraviloDodatneUsluge> UcitajPravila()
        {
            XDocument dokument = XDocument.Load(putanjaDoXmlFajla);

            List<PraviloDodatneUsluge> pravila = dokument
                .Descendants("Pravilo")
                .Select(p => new PraviloDodatneUsluge
                {
                    TipUsluge = p.Element("TipUsluge")?.Value,
                    DodatnaUsluga = p.Element("DodatnaUsluga")?.Value,
                    DodatnaUslugaObavezna = bool.Parse(p.Element("DodatnaUslugaObavezna")?.Value ?? "false"),
                    NapomenaObavezna = bool.Parse(p.Element("NapomenaObavezna")?.Value ?? "false"),
                    AutomatskoPopunjavanje = bool.Parse(p.Element("AutomatskoPopunjavanje")?.Value ?? "true")
                })
                .ToList();

            return pravila;
        }

        public PraviloDodatneUsluge VratiPraviloZaTip(string tipUsluge)
        {
            List<PraviloDodatneUsluge> pravila = UcitajPravila();

            return pravila.FirstOrDefault(p =>
                p.TipUsluge.Equals(tipUsluge, StringComparison.OrdinalIgnoreCase));
        }

        public string VratiDodatnuUsluguZaTip(string tipUsluge)
        {
            PraviloDodatneUsluge pravilo = VratiPraviloZaTip(tipUsluge);

            if (pravilo == null)
                return null;

            return pravilo.DodatnaUsluga;
        }

        public RezultatProvere Proveri(string tipUsluge, string izabranaDodatnaUsluga, string napomena)
        {
            PraviloDodatneUsluge pravilo = VratiPraviloZaTip(tipUsluge);

            if (pravilo == null)
            {
                return new RezultatProvere
                {
                    Ispravno = false,
                    Poruka = "Za izabrani tip usluge ne postoji definisano pravilo u XML fajlu.",
                    OcekivanaDodatnaUsluga = ""
                };
            }

            if (pravilo.DodatnaUslugaObavezna && string.IsNullOrWhiteSpace(izabranaDodatnaUsluga))
            {
                return new RezultatProvere
                {
                    Ispravno = false,
                    Poruka = $"Za tip usluge {tipUsluge} mora biti izabrana dodatna usluga {pravilo.DodatnaUsluga}.",
                    OcekivanaDodatnaUsluga = pravilo.DodatnaUsluga
                };
            }

            if (!string.IsNullOrWhiteSpace(izabranaDodatnaUsluga) &&
                !pravilo.DodatnaUsluga.Equals(izabranaDodatnaUsluga, StringComparison.OrdinalIgnoreCase))
            {
                return new RezultatProvere
                {
                    Ispravno = false,
                    Poruka = $"Za tip usluge {tipUsluge} očekivana dodatna usluga je {pravilo.DodatnaUsluga}.",
                    OcekivanaDodatnaUsluga = pravilo.DodatnaUsluga
                };
            }

            bool izabranaPosebnaNapomena =
                izabranaDodatnaUsluga.Equals("Posebna napomena", StringComparison.OrdinalIgnoreCase);

            if (pravilo.NapomenaObavezna &&
                izabranaPosebnaNapomena &&
                string.IsNullOrWhiteSpace(napomena))
            {
                return new RezultatProvere
                {
                    Ispravno = false,
                    Poruka = "Kada je izabrana dodatna usluga Posebna napomena, polje Napomena je obavezno.",
                    OcekivanaDodatnaUsluga = pravilo.DodatnaUsluga
                };
            }

            return new RezultatProvere
            {
                Ispravno = true,
                Poruka = "Poslovno pravilo je ispunjeno.",
                OcekivanaDodatnaUsluga = pravilo.DodatnaUsluga
            };
        }
    }
}