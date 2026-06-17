using BibliotekaKlasa.DBUtils;
using BibliotekaKlasa.Modeli;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BibliotekaKlasa.Repository
{
    public class NalogRepo : TabelaKlasa
    {
        public NalogRepo(string konekcioniString) : base(konekcioniString)
        {
        }

        public List<NalogZaFotografisanje> VratiSve()
        {
            string upit = "SELECT * FROM NaloziZaFotografisanje ORDER BY DatumFotografisanja DESC";
            DataTable tabela = IzvrsiUpit(upit);

            List<NalogZaFotografisanje> nalozi = new List<NalogZaFotografisanje>();

            foreach (DataRow red in tabela.Rows)
            {
                nalozi.Add(MapirajNalog(red));
            }

            return nalozi;
        }

        public List<NalogZaFotografisanje> VratiPoFilteru(string filter)
        {
            string upit = $@"
                SELECT n.*
                FROM NaloziZaFotografisanje n
                INNER JOIN Klijenti k ON n.KlijentID = k.KlijentID
                WHERE k.Ime LIKE '%{filter}%'
                   OR k.Prezime LIKE '%{filter}%'
                   OR n.Napomena LIKE '%{filter}%'
                ORDER BY n.DatumFotografisanja DESC
            ";

            DataTable tabela = IzvrsiUpit(upit);

            List<NalogZaFotografisanje> nalozi = new List<NalogZaFotografisanje>();

            foreach (DataRow red in tabela.Rows)
            {
                nalozi.Add(MapirajNalog(red));
            }

            return nalozi;
        }

        public NalogZaFotografisanje VratiPoID(int id)
        {
            string upit = $"SELECT * FROM NaloziZaFotografisanje WHERE NalogID = {id}";
            DataTable tabela = IzvrsiUpit(upit);

            if (tabela.Rows.Count == 0)
                return null;

            NalogZaFotografisanje nalog = MapirajNalog(tabela.Rows[0]);

            StavkaNalogaRepo stavkaRepo = new StavkaNalogaRepo(konekcioniString);
            nalog.Stavke = stavkaRepo.VratiZaNalog(id);

            return nalog;
        }

        public int Dodaj(NalogZaFotografisanje nalog)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            konekcija.Open();

            using SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                string upitNalog = @"
                    INSERT INTO NaloziZaFotografisanje
                    (DatumFotografisanja, KlijentID, FotografID, VremePocetka, VremeZavrsetka, Napomena)
                    OUTPUT INSERTED.NalogID
                    VALUES
                    (@DatumFotografisanja, @KlijentID, @FotografID, @VremePocetka, @VremeZavrsetka, @Napomena)
                ";

                using SqlCommand komandaNalog = new SqlCommand(upitNalog, konekcija, transakcija);

                komandaNalog.Parameters.AddWithValue("@DatumFotografisanja", nalog.DatumFotografisanja);
                komandaNalog.Parameters.AddWithValue("@KlijentID", nalog.KlijentID);
                komandaNalog.Parameters.AddWithValue("@FotografID", nalog.FotografID);
                komandaNalog.Parameters.AddWithValue("@VremePocetka", nalog.VremePocetka);
                komandaNalog.Parameters.AddWithValue("@VremeZavrsetka", nalog.VremeZavrsetka);
                komandaNalog.Parameters.AddWithValue("@Napomena", string.IsNullOrEmpty(nalog.Napomena) ? DBNull.Value : nalog.Napomena);

                int noviNalogId = Convert.ToInt32(komandaNalog.ExecuteScalar());

                foreach (var stavka in nalog.Stavke)
                {
                    string upitStavka = @"
                        INSERT INTO StavkeNaloga
                        (NalogID, TipUslugeID, DodatnaUslugaID, Trajanje, Cena)
                        VALUES
                        (@NalogID, @TipUslugeID, @DodatnaUslugaID, @Trajanje, @Cena)
                    ";

                    using SqlCommand komandaStavka = new SqlCommand(upitStavka, konekcija, transakcija);

                    komandaStavka.Parameters.AddWithValue("@NalogID", noviNalogId);
                    komandaStavka.Parameters.AddWithValue("@TipUslugeID", stavka.TipUslugeID);
                    komandaStavka.Parameters.AddWithValue("@DodatnaUslugaID", stavka.DodatnaUslugaID.HasValue ? stavka.DodatnaUslugaID.Value : DBNull.Value);
                    komandaStavka.Parameters.AddWithValue("@Trajanje", stavka.Trajanje);
                    komandaStavka.Parameters.AddWithValue("@Cena", stavka.Cena);

                    komandaStavka.ExecuteNonQuery();
                }

                transakcija.Commit();
                return noviNalogId;
            }
            catch
            {
                transakcija.Rollback();
                throw;
            }
        }

        public void Izmeni(NalogZaFotografisanje nalog)
        {
            using SqlConnection konekcija = new SqlConnection(konekcioniString);
            konekcija.Open();

            using SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                string upitNalog = @"
                    UPDATE NaloziZaFotografisanje
                    SET DatumFotografisanja = @DatumFotografisanja,
                        KlijentID = @KlijentID,
                        FotografID = @FotografID,
                        VremePocetka = @VremePocetka,
                        VremeZavrsetka = @VremeZavrsetka,
                        Napomena = @Napomena
                    WHERE NalogID = @NalogID
                ";

                using SqlCommand komandaNalog = new SqlCommand(upitNalog, konekcija, transakcija);

                komandaNalog.Parameters.AddWithValue("@NalogID", nalog.NalogID);
                komandaNalog.Parameters.AddWithValue("@DatumFotografisanja", nalog.DatumFotografisanja);
                komandaNalog.Parameters.AddWithValue("@KlijentID", nalog.KlijentID);
                komandaNalog.Parameters.AddWithValue("@FotografID", nalog.FotografID);
                komandaNalog.Parameters.AddWithValue("@VremePocetka", nalog.VremePocetka);
                komandaNalog.Parameters.AddWithValue("@VremeZavrsetka", nalog.VremeZavrsetka);
                komandaNalog.Parameters.AddWithValue("@Napomena", string.IsNullOrEmpty(nalog.Napomena) ? DBNull.Value : nalog.Napomena);

                komandaNalog.ExecuteNonQuery();

                string obrisiStavke = "DELETE FROM StavkeNaloga WHERE NalogID = @NalogID";
                using SqlCommand komandaBrisanje = new SqlCommand(obrisiStavke, konekcija, transakcija);
                komandaBrisanje.Parameters.AddWithValue("@NalogID", nalog.NalogID);
                komandaBrisanje.ExecuteNonQuery();

                foreach (var stavka in nalog.Stavke)
                {
                    string upitStavka = @"
                        INSERT INTO StavkeNaloga
                        (NalogID, TipUslugeID, DodatnaUslugaID, Trajanje, Cena)
                        VALUES
                        (@NalogID, @TipUslugeID, @DodatnaUslugaID, @Trajanje, @Cena)
                    ";

                    using SqlCommand komandaStavka = new SqlCommand(upitStavka, konekcija, transakcija);

                    komandaStavka.Parameters.AddWithValue("@NalogID", nalog.NalogID);
                    komandaStavka.Parameters.AddWithValue("@TipUslugeID", stavka.TipUslugeID);
                    komandaStavka.Parameters.AddWithValue("@DodatnaUslugaID", stavka.DodatnaUslugaID.HasValue ? stavka.DodatnaUslugaID.Value : DBNull.Value);
                    komandaStavka.Parameters.AddWithValue("@Trajanje", stavka.Trajanje);
                    komandaStavka.Parameters.AddWithValue("@Cena", stavka.Cena);

                    komandaStavka.ExecuteNonQuery();
                }

                transakcija.Commit();
            }
            catch
            {
                transakcija.Rollback();
                throw;
            }
        }

        public void Obrisi(int id)
        {
            string upit = $"DELETE FROM NaloziZaFotografisanje WHERE NalogID = {id}";
            IzvrsiKomandu(upit);
        }

        private NalogZaFotografisanje MapirajNalog(DataRow red)
        {
            return new NalogZaFotografisanje
            {
                NalogID = Convert.ToInt32(red["NalogID"]),
                DatumFotografisanja = Convert.ToDateTime(red["DatumFotografisanja"]),
                KlijentID = Convert.ToInt32(red["KlijentID"]),
                FotografID = Convert.ToInt32(red["FotografID"]),
                VremePocetka = (TimeSpan)red["VremePocetka"],
                VremeZavrsetka = (TimeSpan)red["VremeZavrsetka"],
                Napomena = red["Napomena"] == DBNull.Value ? "" : red["Napomena"].ToString()
            };
        }
    }
}