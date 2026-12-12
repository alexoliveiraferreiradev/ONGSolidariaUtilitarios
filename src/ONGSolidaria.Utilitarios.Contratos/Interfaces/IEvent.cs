namespace ONGSolidaria.Utilitarios.Contratos.Interfaces
{
    public interface IEvent
    {
        Guid EventId { get; }
        DateTimeOffset CreatedAt { get; }
    }
}
