namespace Estacionamento
{
    public class Carro : Veiculo
    {
        private const decimal PRIMEIRA_HORA = 12m;
        private const decimal HORA_ADICIONAL = 3m;

        public Carro(int horas) : base(horas)
        {
        }

        public override decimal CalcularValor()
        {
            if (Horas <= 1)
                return PRIMEIRA_HORA;

            return PRIMEIRA_HORA + (Horas - 1) * HORA_ADICIONAL;
        }
    }
}