using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace MasonVariableProjectRedone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int hp = 100;
            int xp = 0;
            int lv = 0;
            lv = up(xp, lv);
            Callhud(hp, xp, lv);

            hp = damage(hp, 4);

            Callhud(hp, xp, lv);

            xp = Gainpoints(xp, 5);
            Callhud(hp, xp, lv);
            xp = Gainpoints(xp, 5);

            lv = up(xp, lv);
            Callhud(hp, xp, lv);
        }
        static void Callhud(int hp, int xp, int lv)
        {
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine($"Current health {hp}       Current xp {xp}         Current Level {lv}");
        }
        static int damage(int currenthp, int damage)
        {
            int newhp = currenthp - damage;
            return newhp;
        }
        static int Gainpoints(int currentxp, int gained)
        {
            int newxp = currentxp + gained;
            if (newxp >= 10)
            {
                newxp = 0;
                return newxp;
            }
            else
            {
                return newxp;
            } 
        }
        static int up(int exp, int lev)
        {
          if (exp == 0)
            {
                lev = lev + 1;
                return lev;
            }
            else
            {
                return lev;
            }
        }
    }
}
