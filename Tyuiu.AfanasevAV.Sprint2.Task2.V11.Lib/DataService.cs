using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.AfanasevAV.Sprint2.Task2.V11.Lib
{
    public class DataService : ISprint2Task2V11
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res;

            if (((y == 3 || y == 4) && ((x >= 3 && x <= 5) || x == 9)) ||
                ((y == 5 || y == 6) && ((x >= 6 && x <= 9) || (x >= 11 && x <= 12))) ||
                (y == 7 && ((x >= 2 && x <= 9) || (x >= 11 && x <= 12))) ||
                (y == 8 && (x >= 6 && x <= 13)) ||
                ((y == 9 || y == 10) && (x >= 6 && x <= 12)) ||
                (y == 11 && ((x >= 3 && x <= 7) || (x >= 11 && x <= 12))) ||
                (y == 12 && x == 7))
            {
                res = true;
            }
            else
            {
                res = false;
            }

            return res;
        }
    }
}
