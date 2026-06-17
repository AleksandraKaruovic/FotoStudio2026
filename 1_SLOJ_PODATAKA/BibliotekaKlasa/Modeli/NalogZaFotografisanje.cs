namespace BibliotekaKlasa.Modeli
{
    public class NalogZaFotografisanje
    {
        public int NalogID { get; set; }
        public DateTime DatumFotografisanja { get; set; }
        public int KlijentID { get; set; }
        public int FotografID { get; set; }
        public TimeSpan VremePocetka { get; set; }
        public TimeSpan VremeZavrsetka { get; set; }
        public string? Napomena { get; set; }

        public List<StavkaNaloga> Stavke { get; set; } = new List<StavkaNaloga>();
    }
}