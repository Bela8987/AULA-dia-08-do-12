using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ead_04._12
{
    public class Produto
    {
        public string Nome { get; set; }

        public double Preco { get; set; }

        public int Quantidade { get; set; }


        public double ValorTotal()
        {
            return Preco * Quantidade;
        }

    }
}