using System.ComponentModel.DataAnnotations;

namespace FogadoWebAPI.Models
{
    public class Szoba
    {
        [Key]
        public int szazon { get; set; }
        public string sznev { get; set; }
        public int agy { get; set; }
        public int potagy { get; set; }
        public ICollection<Foglalas> Foglalasok { get; set; }
    }
}
