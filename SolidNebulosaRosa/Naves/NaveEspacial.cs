using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SolidNebulosaRosa
{
    public abstract class NaveEspacial
    {
        public string Nome { get; private set; }
        private int Combustivel { get; set; }
        public int NivelCombustivel => Combustivel;


        public NaveEspacial(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Um nome deve ser informado!");

            Nome = nome;
        }
       
        public  void Abastecer(int qtdLitros)
        {
            if (qtdLitros < 0 )
                throw new ArgumentException("A quantidade deve ser maior que 0");

            if (qtdLitros > 100)
                throw new ArgumentException("A quantidade não pode ser superior a capacidade máxima do tanque!");

            Combustivel += qtdLitros;
        }

        public abstract void Decolar();
    }
}
