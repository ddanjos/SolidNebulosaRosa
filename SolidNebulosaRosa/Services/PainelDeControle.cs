using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    internal class PainelDeControle
    {
        public void ExibirDados(NaveEspacial nave)
        {
            Console.WriteLine("Painel de controle\n");
            Console.WriteLine("Nave: "+ nave.Nome);
            Console.WriteLine("Combustivel: "+ nave.NivelCombustivel);
        }
    }
}
