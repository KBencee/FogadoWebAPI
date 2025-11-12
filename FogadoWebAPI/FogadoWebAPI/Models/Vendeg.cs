using System.ComponentModel.DataAnnotations;

namespace FogadoWebAPI.Models
{
    public class Vendeg
    {
        [Key]
        public int vsorsz { get; set; }
        public string vnev { get; set; }
        public int irsz { get; set; }
        public ICollection<Foglalas> Foglalasok { get; set; }
    }
}
