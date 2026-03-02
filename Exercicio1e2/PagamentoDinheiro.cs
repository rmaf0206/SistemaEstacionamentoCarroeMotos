using System;

namespace Estacionamento
{
    public class PagamentoDinheiro : IPagamento
    {
        public void FinalizarPagamento(decimal valor)
        {
            Console.WriteLine("Pagamento em Dinheiro");
            Console.WriteLine($"Valor a pagar: R$ {valor:F2}");

            Console.Write("Digite o valor entregue: R$ ");
            decimal valorEntregue = decimal.Parse(Console.ReadLine());

            if (valorEntregue < valor)
            {
                Console.WriteLine("Valor insuficiente. Pagamento não realizado.");
                return;
            }

            decimal troco = valorEntregue - valor;
            Console.WriteLine($"Troco: R$ {troco:F2}");
        }
    }
}