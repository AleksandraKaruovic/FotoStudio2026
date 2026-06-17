namespace BibliotekaKlasa.ModeliPoslovneLogike
{
    public class PraviloDodatneUsluge
    {
        public string TipUsluge { get; set; }
        public string DodatnaUsluga { get; set; }

        public bool DodatnaUslugaObavezna { get; set; }
        public bool NapomenaObavezna { get; set; }
        public bool AutomatskoPopunjavanje { get; set; }
    }
}