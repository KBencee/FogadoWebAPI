using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FogadoWebAPI.Models
{
    public class Foglalas
    {
        [Key]
        public int fsorsz { get; set; }
        public int vendeg { get; set; }
        public int szoba { get; set; }
        public DateOnly erk {get; set; }
        public DateOnly tav { get; set; }
        public int fo { get; set; }

        [ForeignKey(nameof(vendeg))]
        [JsonIgnore]
        public Vendeg? Vendeg { get; set; }

        [ForeignKey(nameof(szoba))]
        [JsonIgnore]
        public Szoba? Szoba { get; set; }
    }
}
