using Treinamento.Domain.Dto;

namespace Treinamento.Service.Interfaces
{
    public interface ICarroService
    {
        Task Adicionar(CarroDto carroDto, CancellationToken cancellationToken);
        Task Atualizar(Guid id, CarroDto dto, CancellationToken cancellationToken);
        Task Remover(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<CarroDto>> ObterTodos();
        Task<CarroDto> ObterPorId(Guid id, CancellationToken cancellationToken);
    }
}
