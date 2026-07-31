using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    internal class Program
    {
        // as respostas das últimas perguntas estão nas classes: Nave.NaveModoFesta e Service.CentralDocas
        static void Main(string[] args)
        {
            List<NaveEspacial> naves = new List<NaveEspacial>();
            NaveDeCarga cargo = new NaveDeCarga("Zepelim Estela");
            NaveDeCombate combatente = new NaveDeCombate("Lutadores");
            NaveDeLuxo lux = new NaveDeLuxo("Premium");

            NaveExploradora explorer = new NaveExploradora("Explorer Masters");
            NaveModoFesta festinha = new NaveModoFesta("PartyShip");

            naves.Add(cargo);
            naves.Add(combatente);
            naves.Add(lux);
            naves.Add(explorer);
            naves.Add(festinha);

            try
            {
                AbastecerNaves(naves);
                Console.WriteLine("Violando regra de negócio tentando colocar mais combustivel: ");

                AbastecerNave("Zepelim Estela", naves, 200);
                Console.WriteLine();

              
            }
            catch (Exception ex) 
            { 
                Console.WriteLine(ex.Message);
                //Continuando os testes
                Ex01Decolar(naves);
                Ex02ExibirNaves(naves);
                Console.ReadKey() ;
            }
        }

        private static void Ex01Decolar(List<NaveEspacial> naves)
        {

            foreach(NaveEspacial nave in naves)
            {
                Console.WriteLine("Nave: " +nave.Nome);
                nave.Decolar();
                Console.WriteLine();
            }
        }

        private static void Ex02ExibirNaves(List<NaveEspacial> listNaves)
        {
            PainelDeControle controle = new PainelDeControle();
            
            foreach(NaveEspacial nave in listNaves)
            {
                controle.ExibirDados(nave);
            }
        }
        
        private static void AbastecerNave(string nome, List<NaveEspacial> naves, int quantidade)
        {
            foreach(var nave in naves)
            {
                if (nave.Nome == nome)
                {
                    nave.Abastecer(quantidade);
                }
               
            }
        }
        private static void AbastecerNaves(List<NaveEspacial> listNaves)
        { 
            Random random = new Random();

            foreach (NaveEspacial nave in listNaves)
            {
                nave.Abastecer(random.Next(0,100));
                Console.WriteLine("------ Abastecendo as Naves ------");
                Console.WriteLine("Nave: "+ nave.Nome + "\nCombustível: "+nave.NivelCombustivel);
                Console.WriteLine("Abastecendo.... Aguarde...");
                Console.WriteLine();
            }
        }

    }
}
