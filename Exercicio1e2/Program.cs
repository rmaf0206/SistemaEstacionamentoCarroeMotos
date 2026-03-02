using System;

namespace Estacionamento
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escolha o tipo de veículo:");
            Console.WriteLine("1 - Carro");
            Console.WriteLine("2 - Moto");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Quantidade de horas estacionado: ");
            int horas = int.Parse(Console.ReadLine());

            Veiculo veiculo;

            if (tipo == 1)
                veiculo = new Carro(horas);
            else
                veiculo = new Moto(horas);

            decimal valor = veiculo.CalcularValor();

            Console.WriteLine($"Valor total a pagar: R$ {valor:F2}");

            Console.WriteLine("\nEscolha a forma de pagamento:");
            Console.WriteLine("1 - Cartão");
            Console.WriteLine("2 - Dinheiro");
            Console.WriteLine("3 - PIX");

            int opcao = int.Parse(Console.ReadLine());

            IPagamento pagamento;

            switch (opcao)
            {
                case 1:
                    pagamento = new PagamentoCartao();
                    break;
                case 2:
                    pagamento = new PagamentoDinheiro();
                    break;
                case 3:
                    pagamento = new PagamentoPix();
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }

            pagamento.FinalizarPagamento(valor);

            Console.ReadLine();
        }
    }
}