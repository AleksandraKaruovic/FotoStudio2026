using BibliotekaKlasa.EF;
using BibliotekaKlasa.Modeli;

namespace BibliotekaKlasa.Repository
{
    public class TipUslugeRepo
    {
        private readonly FotoStudioDbContext context;

        public TipUslugeRepo(FotoStudioDbContext context)
        {
            this.context = context;
        }

        public List<TipUsluge> VratiSve()
        {
            return context.TipoviUsluga
                .Select(t => new TipUsluge
                {
                    TipUslugeID = t.TipUslugeID,
                    NazivTipa = t.NazivTipa,
                    Opis = t.Opis
                })
                .ToList();
        }

        public TipUsluge VratiPoID(int id)
        {
            var t = context.TipoviUsluga.FirstOrDefault(x => x.TipUslugeID == id);

            if (t == null)
                return null;

            return new TipUsluge
            {
                TipUslugeID = t.TipUslugeID,
                NazivTipa = t.NazivTipa,
                Opis = t.Opis
            };
        }

        public TipUsluge VratiPoNazivu(string naziv)
        {
            var t = context.TipoviUsluga.FirstOrDefault(x => x.NazivTipa == naziv);

            if (t == null)
                return null;

            return new TipUsluge
            {
                TipUslugeID = t.TipUslugeID,
                NazivTipa = t.NazivTipa,
                Opis = t.Opis
            };
        }

        public void Dodaj(TipUsluge tip)
        {
            TipUslugeEntity entity = new TipUslugeEntity
            {
                NazivTipa = tip.NazivTipa,
                Opis = tip.Opis
            };

            context.TipoviUsluga.Add(entity);
            context.SaveChanges();
        }

        public void Izmeni(TipUsluge tip)
        {
            var entity = context.TipoviUsluga.FirstOrDefault(x => x.TipUslugeID == tip.TipUslugeID);

            if (entity == null)
                return;

            entity.NazivTipa = tip.NazivTipa;
            entity.Opis = tip.Opis;

            context.SaveChanges();
        }

        public void Obrisi(int id)
        {
            var entity = context.TipoviUsluga.FirstOrDefault(x => x.TipUslugeID == id);

            if (entity == null)
                return;

            context.TipoviUsluga.Remove(entity);
            context.SaveChanges();
        }
    }
}