using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface IUsuarioCriadoIntegrationEvent : IEvent
    {
        Guid UsuarioId { get; }
        string Nome { get; }
        string Email { get; }
        string Documento { get; }
    }
}
