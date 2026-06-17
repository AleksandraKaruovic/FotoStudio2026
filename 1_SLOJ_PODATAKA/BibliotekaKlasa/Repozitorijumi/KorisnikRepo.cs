using BibliotekaKlasa.DBUtils;
using BibliotekaKlasa.Modeli;
using System.Data;

namespace BibliotekaKlasa.Repository
{
    public class KorisnikRepo : TabelaKlasa
    {
        public KorisnikRepo(string konekcioniString) : base(konekcioniString)
        {
        }

        public List<Korisnik> VratiSve()
        {
            string upit = "SELECT * FROM Korisnici";
            DataTable tabela = IzvrsiUpit(upit);

            List<Korisnik> korisnici = new List<Korisnik>();

            foreach (DataRow red in tabela.Rows)
            {
                korisnici.Add(new Korisnik
                {
                    KorisnikID = Convert.ToInt32(red["KorisnikID"]),
                    KorisnickoIme = red["KorisnickoIme"].ToString(),
                    Lozinka = red["Lozinka"].ToString(),
                    Ime = red["Ime"].ToString(),
                    Prezime = red["Prezime"].ToString(),
                    Uloga = red["Uloga"].ToString()
                });
            }

            return korisnici;
        }

        public Korisnik VratiPoKorisnickomImenu(string korisnickoIme)
        {
            string upit = $"SELECT * FROM Korisnici WHERE KorisnickoIme = '{korisnickoIme}'";
            DataTable tabela = IzvrsiUpit(upit);

            if (tabela.Rows.Count == 0)
                return null;

            DataRow red = tabela.Rows[0];

            return new Korisnik
            {
                KorisnikID = Convert.ToInt32(red["KorisnikID"]),
                KorisnickoIme = red["KorisnickoIme"].ToString(),
                Lozinka = red["Lozinka"].ToString(),
                Ime = red["Ime"].ToString(),
                Prezime = red["Prezime"].ToString(),
                Uloga = red["Uloga"].ToString()
            };
        }

        public bool ProveriLogin(string korisnickoIme, string lozinka)
        {
            string upit = $"SELECT COUNT(*) FROM Korisnici WHERE KorisnickoIme = '{korisnickoIme}' AND Lozinka = '{lozinka}'";
            int broj = Convert.ToInt32(IzvrsiSkalar(upit));

            return broj > 0;
        }
    }
}