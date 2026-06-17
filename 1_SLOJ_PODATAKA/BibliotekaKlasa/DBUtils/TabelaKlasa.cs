using Microsoft.Data.SqlClient;
using System.Data;

namespace BibliotekaKlasa.DBUtils
{
    public abstract class TabelaKlasa
    {
        protected string konekcioniString;

        public TabelaKlasa(string konekcioniString)
        {
            this.konekcioniString = konekcioniString;
        }

        protected DataTable IzvrsiUpit(string upit)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand(upit, konekcija);
            using SqlDataAdapter adapter = new SqlDataAdapter(komanda);

            DataTable tabela = new DataTable();
            adapter.Fill(tabela);

            return tabela;
        }

        protected int IzvrsiKomandu(string upit)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand(upit, konekcija);

            konekcija.Open();
            return komanda.ExecuteNonQuery();
        }

        protected object IzvrsiSkalar(string upit)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            using SqlCommand komanda = new SqlCommand(upit, konekcija);

            konekcija.Open();
            return komanda.ExecuteScalar();
        }
    }
}