using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    internal class NaveDeCarga : NaveEspacial
    {
        public NaveDeCarga(string nome) : base(nome) { }
   
    
        public override void Decolar()
        {
            Console.WriteLine("\nDecolando devagar");
        }
    }

    
}
