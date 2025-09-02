using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.MVCVendedores
{
    internal class Vendedores
    {
        private Vendedor[] osVendedores;
        private int max;
        private int qtde;

        public Vendedores(int max = 10)
        {
            this.max = max;
            qtde = 0;
            osVendedores = new Vendedor[max];
        }

        public bool AddVendedor(Vendedor v)
        {
            if (qtde >= max || SearchVendedor(v.Id) != null) return false;
            osVendedores[qtde++] = v;
            return true;
        }

        public bool DelVendedor(Vendedor v)
        {
            for (int i = 0; i < qtde; i++)
            {
                if (osVendedores[i].Id == v.Id && !osVendedores[i].TemVendas())
                {
                    for (int j = i; j < qtde - 1; j++)
                    {
                        osVendedores[j] = osVendedores[j + 1];
                    }
                    qtde--;
                    return true;
                }
            }
            return false;
        }

        public Vendedor SearchVendedor(int id)
        {
            for (int i = 0; i < qtde; i++)
            {
                if (osVendedores[i].Id == id)
                    return osVendedores[i];
            }
            return null;
        }

        public double ValorVendas()
        {
            double total = 0;
            for (int i = 0; i < qtde; i++)
            {
                total += osVendedores[i].ValorVendas();
            }
            return total;
        }

        public double ValorComissao()
        {
            double total = 0;
            for (int i = 0; i < qtde; i++)
            {
                total += osVendedores[i].ValorComissao();
            }
            return total;
        }

        public void ListarVendedores()
        {
            Console.WriteLine("\n--- Lista de Vendedores ---");
            double totalVendas = 0, totalComissao = 0;

            for (int i = 0; i < qtde; i++)
            {
                Vendedor v = osVendedores[i];
                double vendas = v.ValorVendas();
                double comissao = v.ValorComissao();
                Console.WriteLine($"ID: {v.Id}, Nome: {v.Nome}, Total Vendas: R${vendas:F2}, Comissão: R${comissao:F2}");

                totalVendas += vendas;
                totalComissao += comissao;
            }

            Console.WriteLine($"Total Geral de Vendas: R${totalVendas:F2}");
            Console.WriteLine($"Total Geral de Comissões: R${totalComissao:F2}");
        }

    }
}
