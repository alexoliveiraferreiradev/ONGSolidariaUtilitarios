using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface IUsuarioDesativadoIntegrationEvent : IEvent
    {
        Guid UsuarioId { get; }
    }
}
