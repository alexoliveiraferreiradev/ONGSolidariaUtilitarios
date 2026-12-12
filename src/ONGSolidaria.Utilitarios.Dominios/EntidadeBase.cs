namespace ONGSolidaria.Utilitarios.Dominios
{
    public abstract class EntidadeBase
    {
        public Guid Id { get; private set; }
        public EntidadeBase()
        {
            Id = Guid.NewGuid();
        }

        protected abstract void ValidarEntidade();
    }
}
