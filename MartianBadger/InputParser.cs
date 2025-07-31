using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartianBadger
{
    public static class InputParser
    {
        public static List<Robot> GetRobots(string input)
        {
            // A test robot for now.
            return new List<Robot>() { new Robot(0, 0, "N", "FFRFL") };
        }
    }
}
