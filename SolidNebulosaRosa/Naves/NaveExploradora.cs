using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    internal class NaveExploradora : NaveEspacial
    {
        public NaveExploradora(string nome) : base(nome) { }

        public override void Decolar()
        {
            Console.WriteLine("Vamos explorar o espaço!");
        }
    }
}
