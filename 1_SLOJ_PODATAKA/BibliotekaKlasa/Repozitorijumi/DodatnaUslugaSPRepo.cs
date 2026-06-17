using BibliotekaKlasa.Modeli;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BibliotekaKlasa.Repository
{
    public class DodatnaUslugaSPRepo
    {
        private readonly string konekcioniString;

        public DodatnaUslugaSPRepo(string konekcioniString)
        {
            this.konekcioniString = konekcioniString;
        }

        public List<DodatnaUsluga> VratiSve()
        {
            List<DodatnaUsluga> lista = new List<DodatnaUsluga>();

            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand("VratiSveDodatneUsluge", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;

            konekcija.Open();

            using SqlDataReader citac = komanda.ExecuteReader();

            while (citac.Read())
            {
                lista.Add(new DodatnaUsluga
                {
                    DodatnaUslugaID = Convert.ToInt32(citac["DodatnaUslugaID"]),
                    NazivDodatneUsluge = citac["NazivDodatneUsluge"].ToString(),
                    Cena = Convert.ToDecimal(citac["Cena"])
                });
            }

            return lista;
        }

        public DodatnaUsluga VratiPoID(int id)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand("VratiDodatnuUsluguPoID", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.AddWithValue("@DodatnaUslugaID", id);

            konekcija.Open();

            using SqlDataReader citac = komanda.ExecuteReader();

            if (citac.Read())
            {
                return new DodatnaUsluga
                {
                    DodatnaUslugaID = Convert.ToInt32(citac["DodatnaUslugaID"]),
                    NazivDodatneUsluge = citac["NazivDodatneUsluge"].ToString(),
                    Cena = Convert.ToDecimal(citac["Cena"])
                };
            }

            return null;
        }

        public void Dodaj(DodatnaUsluga dodatnaUsluga)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand("DodajDodatnuUslugu", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.AddWithValue("@NazivDodatneUsluge", dodatnaUsluga.NazivDodatneUsluge);
            komanda.Parameters.AddWithValue("@Cena", dodatnaUsluga.Cena);

            konekcija.Open();
            komanda.ExecuteNonQuery();
        }

        public void Izmeni(DodatnaUsluga dodatnaUsluga)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand("IzmeniDodatnuUslugu", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.AddWithValue("@DodatnaUslugaID", dodatnaUsluga.DodatnaUslugaID);
            komanda.Parameters.AddWithValue("@NazivDodatneUsluge", dodatnaUsluga.NazivDodatneUsluge);
            komanda.Parameters.AddWithValue("@Cena", dodatnaUsluga.Cena);

            konekcija.Open();
            komanda.ExecuteNonQuery();
        }

        public void Obrisi(int id)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand("ObrisiDodatnuUslugu", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.AddWithValue("@DodatnaUslugaID", id);

            konekcija.Open();
            komanda.ExecuteNonQuery();
        }
    }
}