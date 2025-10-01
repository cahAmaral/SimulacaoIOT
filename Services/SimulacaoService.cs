using SimulacaoIoT.Models;

namespace SimulacaoIoT.Services
{
    public class SimulacaoService
    {
        private readonly List<MotoSensor> _motos = new List<MotoSensor>();

        public SimulacaoService()
        {
            _motos.Add(new MotoSensor { IdMoto = 1, Placa = "ABC1A23" });
            _motos.Add(new MotoSensor { IdMoto = 2, Placa = "ABC1A24" });
        }

        public List<MotoSensor> GetAll() => _motos;

        public MotoSensor? GetById(int id) => _motos.FirstOrDefault(m => m.IdMoto == id);

        public MotoSensor Add(MotoSensor moto)
        {
            moto.IdMoto = _motos.Max(m => m.IdMoto) + 1;
            _motos.Add(moto);
            return moto;
        }

        public void Update(MotoSensor moto)
        {
            var existing = GetById(moto.IdMoto);
            if (existing != null)
            {
                existing.Status = moto.Status;
                existing.SetorAtual = moto.SetorAtual;
            }
        }
        public void Delete(int id)
        {
            var moto = _motos.FirstOrDefault(m => m.IdMoto == id);
            if (moto != null)
            {
                _motos.Remove(moto);
            }
        }

    }
}