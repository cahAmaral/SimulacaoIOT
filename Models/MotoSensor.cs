namespace SimulacaoIoT.Models
{
    public class MotoSensor
    {
        public int IdMoto { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Status { get; set; } = "Estacionada";
        public string SetorAtual { get; set; } = "A1";
    }
}