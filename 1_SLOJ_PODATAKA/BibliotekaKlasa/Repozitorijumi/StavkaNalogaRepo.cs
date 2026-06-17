using BibliotekaKlasa.DBUtils;
using BibliotekaKlasa.Modeli;
using System.Data;

namespace BibliotekaKlasa.Repository
{
    public class StavkaNalogaRepo : TabelaKlasa
    {
        public StavkaNalogaRepo(string konekcioniString) : base(konekcioniString)
        {
        }

        public List<StavkaNaloga> VratiZaNalog(int nalogId)
        {
            string upit = $@"
        SELECT 
            s.StavkaID,
            s.NalogID,
            s.TipUslugeID,
            s.DodatnaUslugaID,
            s.Trajanje,
            s.Cena,

            t.NazivTipa,
            t.Opis,

            d.NazivDodatneUsluge,
            d.Cena AS CenaDodatneUsluge
        FROM StavkeNaloga s
        INNER JOIN TipoviUsluga t 
            ON s.TipUslugeID = t.TipUslugeID
        LEFT JOIN DodatneUsluge d 
            ON s.DodatnaUslugaID = d.DodatnaUslugaID
        WHERE s.NalogID = {nalogId}
    ";

            DataTable tabela = IzvrsiUpit(upit);

            List<StavkaNaloga> stavke = new List<StavkaNaloga>();

            foreach (DataRow red in tabela.Rows)
            {
                StavkaNaloga stavka = new StavkaNaloga
                {
                    StavkaID = Convert.ToInt32(red["StavkaID"]),
                    NalogID = Convert.ToInt32(red["NalogID"]),
                    TipUslugeID = Convert.ToInt32(red["TipUslugeID"]),
                    DodatnaUslugaID = red["DodatnaUslugaID"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(red["DodatnaUslugaID"]),
                    Trajanje = Convert.ToInt32(red["Trajanje"]),
                    Cena = Convert.ToDecimal(red["Cena"]),

                    TipUsluge = new TipUsluge
                    {
                        TipUslugeID = Convert.ToInt32(red["TipUslugeID"]),
                        NazivTipa = red["NazivTipa"].ToString(),
                        Opis = red["Opis"] == DBNull.Value ? "" : red["Opis"].ToString()
                    },

                    DodatnaUsluga = red["DodatnaUslugaID"] == DBNull.Value
                        ? null
                        : new DodatnaUsluga
                        {
                            DodatnaUslugaID = Convert.ToInt32(red["DodatnaUslugaID"]),
                            NazivDodatneUsluge = red["NazivDodatneUsluge"].ToString(),
                            Cena = Convert.ToDecimal(red["CenaDodatneUsluge"])
                        }
                };

                stavke.Add(stavka);
            }

            return stavke;
        }

        public void Dodaj(StavkaNaloga stavka)
        {
            string dodatnaUsluga = stavka.DodatnaUslugaID.HasValue
                ? stavka.DodatnaUslugaID.Value.ToString()
                : "NULL";

            string upit = $@"
                INSERT INTO StavkeNaloga
                (NalogID, TipUslugeID, DodatnaUslugaID, Trajanje, Cena)
                VALUES
                ({stavka.NalogID}, {stavka.TipUslugeID}, {dodatnaUsluga}, {stavka.Trajanje}, {stavka.Cena.ToString(System.Globalization.CultureInfo.InvariantCulture)})
            ";

            IzvrsiKomandu(upit);
        }

        public void ObrisiZaNalog(int nalogId)
        {
            string upit = $"DELETE FROM StavkeNaloga WHERE NalogID = {nalogId}";
            IzvrsiKomandu(upit);
        }
    }
}