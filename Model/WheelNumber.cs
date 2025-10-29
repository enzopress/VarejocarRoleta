

using static VarejocarRoleta.Pages.Wheel;

namespace VarejocarRoleta.Model
{
    public class WheelNumber
    {

        public int Number { get; }

        public WheelNumberColourEnum Colour { get; }

        public bool Selected { get; set; }

        public WheelNumber(int number, WheelNumberColourEnum colour)
        {
            Number = number;
            Colour = colour;
    
        }
    }
}
