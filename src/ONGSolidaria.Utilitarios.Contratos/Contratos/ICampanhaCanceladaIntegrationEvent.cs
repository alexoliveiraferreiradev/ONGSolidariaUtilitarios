using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface ICampanhaCanceladaIntegrationEvent : IEvent
    {
        Guid CampanhaId { get; }
    }
}
