using OpenTK;
using System;
using System.Drawing;

namespace ConsoleApp4
{
    /// <summary>
    /// Utilitar pentru generarea de valori pseudo-aleatoare folosite în scenă
    /// </summary>
    class Randomizer
    {
        private readonly Random r;

        private const int COLOR_MIN = 0;
        private const int COLOR_MAX_EXCLUSIVE = 256;
        private const int LOW_INT_VAL = -25;
        private const int HIGH_INT_VAL = 26;
        private const int LOW_COORD_VAL = -25;
        private const int HIGH_COORD_VAL = 25;

        public Randomizer()
        {
            r = new Random();
        }

        /// <summary>
        /// Returneaza o culoare RGB aleatoare.
        /// </summary>
        public Color RandomColor()
        {
            int genR = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            int genG = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            int genB = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            return Color.FromArgb(genR, genG, genB);
        }

        /// <summary>
        /// Dintr-n interval se genereaza un punct 3D cu coordonate intregi.
        /// </summary>
        public Vector3 Random3DPoint()
        {
            int genA = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            int genB = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            int genC = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            return new Vector3(genA, genB, genC);
        }

        /// <summary>Intreg aleator in intervalul [-25, 25].</summary>
        public int RandomInt() => r.Next(LOW_INT_VAL, HIGH_INT_VAL);

        /// <summary>Intreg aleator in intervalul [minVal, maxVal).</summary>
        public int RandomInt(int minVal, int maxVal) => r.Next(minVal, maxVal);

        /// <summary>Intreg aleator in intervalul [0, maxVal).</summary>
        public int RandomInt(int maxVal) => r.Next(maxVal);
    }
}
