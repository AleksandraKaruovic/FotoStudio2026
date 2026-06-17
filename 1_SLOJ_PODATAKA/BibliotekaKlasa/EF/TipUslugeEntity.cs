using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotekaKlasa.EF
{
    [Table("TipoviUsluga")]
    public class TipUslugeEntity
    {
        [Key]
        public int TipUslugeID { get; set; }

        public string NazivTipa { get; set; }

        public string Opis { get; set; }
    }
}