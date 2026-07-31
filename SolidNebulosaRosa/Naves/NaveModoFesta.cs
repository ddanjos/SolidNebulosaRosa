using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SolidNebulosaRosa
{
    public class NaveModoFesta : NaveDeLuxo
    {
        //        Explique, em duas ou três frases, por que isso viola o Princípio da Substituição de Liskov — o que
        //quebra se algum código chamar nave.Abastecer(30) esperando um comportamento normal?
        //Depois proponha(em código ou em texto) como você resolveria isso sem violar o princípio.

        // R: O método abastecer da clase navemodofesta esta
        // fixando um valor de litros idependentemente do parametro
        // e sobrescrevendo o método da classe pai NaveEspacial burlando a regra de negócio
        
        
        //public void Abastecer(int litros)
        //{
        //    base.Abastecer(100);
        //}

        public NaveModoFesta(string nome) : base(nome) { }

        // solucao, remover o metodo abastecer que viola o contrato e utilizar o da classe NaveEspecial
        public override void Decolar()
        {
            Console.WriteLine("Partiu festa");
        }
    }

}
