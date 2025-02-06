using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Layer.Models
{
    public class Beestje
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public BeestjeType Type { get; set; }
        public decimal Prijs { get; set; }
        public string Afbeelding { get; set; }
    }
}
