using System;
using System.Collections.Generic;

namespace Cinema
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Ingresso> ingressos = new List<Ingresso>();

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine("CINEMA");
                Console.WriteLine("1 - Cadastrar ingresso");
                Console.WriteLine("2 - Listar ingressos vendidos");
                Console.WriteLine("3 - Buscar por cliente");
                Console.WriteLine("4 - Total arrecadado");
                Console.WriteLine("5 - Sair");

                Console.Write("Escolha: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        CadastrarIngresso(ingressos);
                        break;

                    case 2:
                        ListarIngressos(ingressos);
                        break;

                    case 3:
                        BuscarCliente(ingressos);
                        break;

                    case 4:
                        TotalArrecadado(ingressos);
                        break;

                    case 5:
                        Console.WriteLine("Encerrando...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }

                Console.WriteLine("\nPressione ENTER...");
                Console.ReadLine();

            } while (opcao != 5);
        }

        static void CadastrarIngresso(List<Ingresso> ingressos)
        {
            Ingresso novo = new Ingresso();

            Console.Write("Nome do cliente: ");
            novo.NomeCliente = Console.ReadLine();

            Console.Write("Nome do filme: ");
            novo.Filme = Console.ReadLine();

            Console.Write("Número da poltrona: ");
            novo.NumeroPoltrona = int.Parse(Console.ReadLine());

            Console.Write("Valor do ingresso: ");
            novo.Valor = double.Parse(Console.ReadLine());

            Console.Write("É meia entrada? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            novo.MeiaEntrada = resposta == "S";

            bool ocupada = false;

            foreach (Ingresso i in ingressos)
            {
                if (i.Filme.ToLower() == novo.Filme.ToLower() &&
                    i.NumeroPoltrona == novo.NumeroPoltrona)
                {
                    ocupada = true;
                    break;
                }
            }

            if (ocupada)
            {
                Console.WriteLine("\nPoltrona já vendida para este filme!");
            }
            else
            {
                ingressos.Add(novo);
                Console.WriteLine("\nIngresso cadastrado!");
            }
        }

        static void ListarIngressos(List<Ingresso> ingressos)
        {
            if (ingressos.Count == 0)
            {
                Console.WriteLine("Nenhum ingresso cadastrado.");
                return;
            }

            foreach (Ingresso i in ingressos)
            {
                Console.WriteLine("\n--------------------");

                Console.WriteLine("Cliente: " + i.NomeCliente);
                Console.WriteLine("Filme: " + i.Filme);
                Console.WriteLine("Poltrona: " + i.NumeroPoltrona);
                Console.WriteLine("Valor: R$ " + i.Valor);

                if (i.MeiaEntrada)
                    Console.WriteLine("Tipo: Meia");
                else
                    Console.WriteLine("Tipo: Inteira");
            }
        }

        static void BuscarCliente(List<Ingresso> ingressos)
        {
            Console.Write("Digite o nome do cliente: ");

            string nome = Console.ReadLine();

            bool encontrou = false;

            foreach (Ingresso i in ingressos)
            {
                if (i.NomeCliente.ToLower() == nome.ToLower())
                {
                    encontrou = true;

                    Console.WriteLine("\nCliente: " + i.NomeCliente);
                    Console.WriteLine("Filme: " + i.Filme);
                    Console.WriteLine("Poltrona: " + i.NumeroPoltrona);
                    Console.WriteLine("Valor: R$ " + i.Valor);
                }
            }

            if (!encontrou)
            {
                Console.WriteLine("Cliente não encontrado.");
            }
        }

        static void TotalArrecadado(List<Ingresso> ingressos)
        {
            double total = 0;

            foreach (Ingresso i in ingressos)
            {
                total += i.Valor;
            }

            Console.WriteLine("Total arrecadado: R$ " + total);
        }
    }
}