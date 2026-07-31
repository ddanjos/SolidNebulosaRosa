using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    internal class NaveDeCombate : NaveEspacial
    {
        public NaveDeCombate(string nome) : base(nome) { }


        public override void Decolar()
        {
            Console.WriteLine("\nSegure firme, a decolagem será brusca!");
        }
    }
}

