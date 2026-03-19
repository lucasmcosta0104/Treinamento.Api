namespace Treinamento.Infrastructure
{
    public interface IRepository<T>
    {
        Task Add(T entity, CancellationToken cancellationToken);
        Task Update(T entity, CancellationToken cancellationToken);
        Task Delete(T entity, CancellationToken cancellationToken);
        Task<T> Get(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<T>> GetAll();
    }
}
