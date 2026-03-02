namespace Estacionamento
{
    public class Moto : Veiculo
    {
        private const decimal PRIMEIRA_HORA = 7m;
        private const decimal HORA_ADICIONAL = 3m;

        public Moto(int horas) : base(horas)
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