using BibliotekaKlasa.DBUtils;
using BibliotekaKlasa.Modeli;
using System.Data;

namespace BibliotekaKlasa.Repository
{
    public class KlijentRepo : TabelaKlasa
    {
        public KlijentRepo(string konekcioniString) : base(konekcioniString)
        {
        }

        public List<Klijent> VratiSve()
        {
            string upit = "SELECT * FROM Klijenti";
            DataTable tabela = IzvrsiUpit(upit);

            List<Klijent> klijenti = new List<Klijent>();

            foreach (DataRow red in tabela.Rows)
            {
                klijenti.Add(new Klijent
                {
                    KlijentID = Convert.ToInt32(red["KlijentID"]),
                    Ime = red["Ime"].ToString(),
                    Prezime = red["Prezime"].ToString(),
                    Telefon = red["Telefon"].ToString(),
                    Email = red["Email"] == DBNull.Value ? "" : red["Email"].ToString()
                });
            }

            return klijenti;
        }

        public Klijent VratiPoID(int id)
        {
            string upit = $"SELECT * FROM Klijenti WHERE KlijentID = {id}";
            DataTable tabela = IzvrsiUpit(upit);

            if (tabela.Rows.Count == 0)
                return null;

            DataRow red = tabela.Rows[0];

            return new Klijent
            {
                KlijentID = Convert.ToInt32(red["KlijentID"]),
                Ime = red["Ime"].ToString(),
                Prezime = red["Prezime"].ToString(),
                Telefon = red["Telefon"].ToString(),
                Email = red["Email"] == DBNull.Value ? "" : red["Email"].ToString()
            };
        }

        public void Dodaj(Klijent klijent)
        {
            string upit = $@"
                INSERT INTO Klijenti (Ime, Prezime, Telefon, Email)
                VALUES ('{klijent.Ime}', '{klijent.Prezime}', '{klijent.Telefon}', '{klijent.Email}')
            ";

            IzvrsiKomandu(upit);
        }

        public void Izmeni(Klijent klijent)
        {
            string upit = $@"
                UPDATE Klijenti
                SET Ime = '{klijent.Ime}',
                    Prezime = '{klijent.Prezime}',
                    Telefon = '{klijent.Telefon}',
                    Email = '{klijent.Email}'
                WHERE KlijentID = {klijent.KlijentID}
            ";

            IzvrsiKomandu(upit);
        }

        public void Obrisi(int id)
        {
            string upit = $"DELETE FROM Klijenti WHERE KlijentID = {id}";
            IzvrsiKomandu(upit);
        }
    }
}