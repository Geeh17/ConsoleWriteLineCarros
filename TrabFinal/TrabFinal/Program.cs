using System;
using CarrosApp.Models;
using CarrosApp.DAO;

namespace CarrosApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ICarroDAO carroDAO = new CarroDAO();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA DE CARROS =====");
                Console.WriteLine("1 - Cadastrar Carro");
                Console.WriteLine("2 - Buscar Carro por Modelo");
                Console.WriteLine("3 - Sair");
                Console.WriteLine("=============================");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarCarro(carroDAO);
                        break;

                    case "2":
                        BuscarCarro(carroDAO);
                        break;

                    case "3":
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (continuar)
                {
                    Console.Write("\nDeseja realizar outra operação? (S/N): ");
                    string resp = Console.ReadLine().ToUpper();

                    if (resp != "S")
                        continuar = false;
                }
            }

            Console.WriteLine("Encerrando o sistema...");
        }

        static void CadastrarCarro(ICarroDAO carroDAO)
        {
            Console.Clear();
            Console.WriteLine("=== Cadastro de Carro ===");

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Ano: ");
            int ano = int.Parse(Console.ReadLine());

            Console.Write("Cor: ");
            string cor = Console.ReadLine();

            Carro carro = new Carro
            {
                Marca = marca,
                Modelo = modelo,
                Ano = ano,
                Cor = cor
            };

            carroDAO.Cadastrar(carro);
            Console.WriteLine("\nCarro cadastrado com sucesso!");
        }

        static void BuscarCarro(ICarroDAO carroDAO)
        {
            Console.Clear();
            Console.WriteLine("=== Buscar Carro ===");

            Console.Write("Digite o modelo: ");
            string modelo = Console.ReadLine();

            Carro carro = carroDAO.BuscarPorModelo(modelo);

            if (carro != null)
            {
                Console.WriteLine("\nCarro encontrado:");
                Console.WriteLine($"Marca: {carro.Marca}");
                Console.WriteLine($"Modelo: {carro.Modelo}");
                Console.WriteLine($"Ano: {carro.Ano}");
                Console.WriteLine($"Cor: {carro.Cor}");
            }
            else
            {
                Console.WriteLine("\nNenhum carro encontrado com esse modelo.");
            }
        }
    }
}
