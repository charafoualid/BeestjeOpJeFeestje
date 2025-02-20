using Database_Layer.Models;

namespace BeestjeOpJeFeestje.Models
{
    public class BeestjeDetailsViewModel
    {
        public Beestje Beestje { get; set; }
        public List<Booking> Boekingen { get; set; }
    }

}
