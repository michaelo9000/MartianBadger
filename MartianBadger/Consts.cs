using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartianBadger
{
    public static class Directions
    {
        public static Position Up = new Position(0, 1);
        public static Position Right = new Position(1, 0);
        public static Position Down = new Position(0, -1);
        public static Position Left = new Position(-1, 0);
    }
}
