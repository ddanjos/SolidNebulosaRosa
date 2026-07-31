using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    public class NaveDeLuxo : NaveEspacial, ITeletransportavel
    {
        public NaveDeLuxo(string nome) : base(nome) { }


        public override void Decolar()
        {
            Console.WriteLine("\nDecolando com muito estilo");
            Console.WriteLine("Ao som de Shooting Stars!");
            Console.WriteLine("Luzes e pisca pisca :_");
        }
        public void Teletransportar(string destino)
        {
            Console.WriteLine("Estamos nos teletransportando para: " + destino);
        }
    }
}

