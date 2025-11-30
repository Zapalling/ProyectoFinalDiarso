using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace ShalomLogistica.Logica
{
    // === PATRÓN DECORATOR ===
    public interface IPaquete
    {
        string GetDescripcion();
        decimal GetCosto();
    }

    public class PaqueteBase : IPaquete
    {
        private decimal _peso;
        public PaqueteBase(decimal peso) { _peso = peso; }
        public string GetDescripcion() => "Envío Estándar";
        public decimal GetCosto() => 10 + (_peso * 2);
    }

    public abstract class PaqueteDecorator : IPaquete
    {
        protected IPaquete _paquete;
        public PaqueteDecorator(IPaquete paquete) { _paquete = paquete; }
        public virtual string GetDescripcion() => _paquete.GetDescripcion();
        public virtual decimal GetCosto() => _paquete.GetCosto();
    }

    public class SeguroDecorator : PaqueteDecorator
    {
        public SeguroDecorator(IPaquete paquete) : base(paquete) { }
        public override string GetDescripcion() => base.GetDescripcion() + " + Seguro";
        public override decimal GetCosto() => base.GetCosto() + 15;
    }

    public class FragilDecorator : PaqueteDecorator
    {
        public FragilDecorator(IPaquete paquete) : base(paquete) { }
        public override string GetDescripcion() => base.GetDescripcion() + " + Embalaje Frágil";
        public override decimal GetCosto() => base.GetCosto() + 10;
    }

    // === PATRÓN REPOSITORY ===
    public class PaqueteRepository
    {
        // OJO: Cambia "Server=." por tu servidor si es necesario (ej: Server=.\SQLEXPRESS)
        private string _connectionString = "Server=.;Database=ShalomDB;Integrated Security=True;TrustServerCertificate=True;";

        public void Guardar(string remitente, string destino, decimal peso, decimal costo)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Paquetes (Remitente, Destino, Peso, CostoTotal) VALUES (@r, @d, @p, @c)";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@r", remitente);
                cmd.Parameters.AddWithValue("@d", destino);
                cmd.Parameters.AddWithValue("@p", peso);
                cmd.Parameters.AddWithValue("@c", costo);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // === PATRÓN FACADE ===
    public class EnvioFacade
    {
        private PaqueteRepository _repo;

        public EnvioFacade()
        {
            _repo = new PaqueteRepository();
        }

        public void ProcesarEnvio(string remitente, string destino, decimal peso, bool conSeguro, bool esFragil)
        {
            IPaquete miPaquete = new PaqueteBase(peso);

            if (conSeguro) miPaquete = new SeguroDecorator(miPaquete);
            if (esFragil) miPaquete = new FragilDecorator(miPaquete);

            decimal costoFinal = miPaquete.GetCosto();

            _repo.Guardar(remitente, destino, peso, costoFinal);
        }
    }
}