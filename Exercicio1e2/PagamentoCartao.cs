using System;

namespace Estacionamento
{
    public class PagamentoCartao : IPagamento
    {
        public void FinalizarPagamento(decimal valor)
        {
            decimal taxa = valor * 0.02m;
            decimal total = valor + taxa;

            Console.WriteLine("Pagamento via Cartão");
            Console.WriteLine($"Valor original: R$ {valor:F2}");
            Console.WriteLine($"Taxa de 2%: R$ {taxa:F2}");
            Console.WriteLine($"Total a pagar: R$ {total:F2}");
        }
    }
}