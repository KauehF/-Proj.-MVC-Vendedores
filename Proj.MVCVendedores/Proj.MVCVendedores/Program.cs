using Proj.MVCVendedores;
using System;

class Program
{
    static void Main()
    {
        Vendedores vendedores = new Vendedores();

        int opcao;
        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Cadastrar Vendedor");
            Console.WriteLine("2. Consultar Vendedor");
            Console.WriteLine("3. Excluir Vendedor");
            Console.WriteLine("4. Registrar Venda");
            Console.WriteLine("5. Listar Vendedores");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Encerrando...");
                    break;

                case 1:
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Nome: ");
                    string nome = Console.ReadLine();
                    Console.Write("Percentual Comissão (%): ");
                    double perc = double.Parse(Console.ReadLine());

                    Vendedor novo = new Vendedor(id, nome, perc);
                    if (vendedores.AddVendedor(novo))
                        Console.WriteLine("Vendedor cadastrado com sucesso.");
                    else
                        Console.WriteLine("Erro: Limite de vendedores atingido ou ID duplicado.");
                    break;

                case 2:
                    Console.Write("Informe o ID do vendedor: ");
                    int idBusca = int.Parse(Console.ReadLine());
                    Vendedor v = vendedores.SearchVendedor(idBusca);
                    if (v != null)
                    {
                        Console.WriteLine($"ID: {v.Id}");
                        Console.WriteLine($"Nome: {v.Nome}");
                        Console.WriteLine($"Total de Vendas: R${v.ValorVendas():F2}");
                        Console.WriteLine($"Comissão Devida: R${v.ValorComissao():F2}");
                        Console.WriteLine($"Valor Médio das Vendas Diárias: R${v.ValorMedioVendas():F2}");
                    }
                    else
                    {
                        Console.WriteLine("Vendedor não encontrado.");
                    }
                    break;

                case 3:
                    Console.Write("Informe o ID do vendedor a excluir: ");
                    int idDel = int.Parse(Console.ReadLine());
                    Vendedor del = vendedores.SearchVendedor(idDel);
                    if (del != null)
                    {
                        if (vendedores.DelVendedor(del))
                            Console.WriteLine("Vendedor excluído com sucesso.");
                        else
                            Console.WriteLine("Erro: O vendedor possui vendas registradas.");
                    }
                    else
                    {
                        Console.WriteLine("Vendedor não encontrado.");
                    }
                    break;

                case 4:
                    Console.Write("ID do Vendedor: ");
                    int idVend = int.Parse(Console.ReadLine());
                    Vendedor vend = vendedores.SearchVendedor(idVend);
                    if (vend != null)
                    {
                        Console.Write("Dia (1-31): ");
                        int dia = int.Parse(Console.ReadLine());
                        Console.Write("Quantidade de Vendas: ");
                        int qtde = int.Parse(Console.ReadLine());
                        Console.Write("Valor Total da Venda: ");
                        double valor = double.Parse(Console.ReadLine());

                        vend.RegistrarVenda(dia, new Venda(qtde, valor));
                        Console.WriteLine("Venda registrada com sucesso.");
                    }
                    else
                    {
                        Console.WriteLine("Vendedor não encontrado.");
                    }
                    break;

                case 5:
                    vendedores.ListarVendedores();
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != 0);
    }
}