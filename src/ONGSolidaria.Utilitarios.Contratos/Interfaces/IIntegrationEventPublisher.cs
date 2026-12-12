namespace ONGSolidaria.Utilitarios.Contratos.Interfaces
{
    public interface IIntegrationEventPublisher
    {
        Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) where T : class,IEvent;
    }
}
