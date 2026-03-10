using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova.objetos
{
    public abstract class Veiculo
    {
        public string Marcar { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }

        public void ligar()
        {
            Console.WriteLine("tac tac tac tac");
        }
        public void desligar()
        {
            Console.WriteLine("tu tu tu");
        }
          public void acelerar()
        {
            Console.WriteLine("vrum vrum vrum");
        }
            public abstract void buzinar();
        
        
        
    }
}