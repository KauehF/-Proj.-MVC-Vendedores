using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.MVCVendedores
{
    internal class Vendedor
    {

        public int Id { get; set; }
        public string Nome { get; set; }
        public double PercComissao { get; set; }
        private Venda[] asVendas;

        public Vendedor(int id, string nome, double percComissao)
        {
            Id = id;
            Nome = nome;
            PercComissao = percComissao;
            asVendas = new Venda[31]; // Um para cada dia do mês
        }

        public void RegistrarVenda(int dia, Venda venda)
        {
            if (dia >= 1 && dia <= 31)
            {
                asVendas[dia - 1] = venda;
            }
        }

        public double ValorVendas()
        {
            double total = 0;
            foreach (var venda in asVendas)
            {
                if (venda != null)
                    total += venda.Valor;
            }
            return total;
        }

        public double ValorComissao()
        {
            return ValorVendas() * PercComissao / 100;
        }

        public double ValorMedioVendas()
        {
            double soma = 0;
            int diasComVenda = 0;
            foreach (var venda in asVendas)
            {
                if (venda != null)
                {
                    soma += venda.ValorMedio();
                    diasComVenda++;
                }
            }
            return diasComVenda > 0 ? soma / diasComVenda : 0;
        }

        public bool TemVendas()
        {
            foreach (var venda in asVendas)
            {
                if (venda != null) return true;
            }
            return false;
        }

    }
}
