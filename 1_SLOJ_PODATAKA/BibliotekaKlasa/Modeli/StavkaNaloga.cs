namespace BibliotekaKlasa.Modeli
{
    public class StavkaNaloga
    {
        public int StavkaID { get; set; }
        public int NalogID { get; set; }

        public int TipUslugeID { get; set; }
        public TipUsluge TipUsluge { get; set; }

        public int? DodatnaUslugaID { get; set; }
        public DodatnaUsluga? DodatnaUsluga { get; set; }

        public int Trajanje { get; set; }
        public decimal Cena { get; set; }
    }
}