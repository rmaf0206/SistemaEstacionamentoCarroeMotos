namespace Estacionamento
{
    public abstract class Veiculo
    {
        protected int Horas { get; private set; }

        public Veiculo(int horas)
        {
            Horas = horas;
        }

        public abstract decimal CalcularValor();
    }
}