namespace ONGSolidaria.Utilitarios.Dominios.Interfaces
{
    public interface IUnitOfWork
    {   
        Task<bool> CommitAsync(CancellationToken cancellationToken);
    }
}
