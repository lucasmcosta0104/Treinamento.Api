using Treinamento.Domain.Dto;
using Treinamento.Infrastructure.Interface;
using Treinamento.Service.Interfaces;

namespace Treinamento.Service.Services
{
    public class CarroService : ICarroService
    {
        private readonly ICarroRepository _carroRepository;

        public CarroService(ICarroRepository carroRepository)
        {
            _carroRepository = carroRepository;
        }

        public async Task Adicionar(CarroDto carroDto, CancellationToken cancellationToken)
        {
            await _carroRepository.Add(carroDto, cancellationToken);
        }

        public async Task Atualizar(Guid id, CarroDto dto, CancellationToken cancellationToken)
        {
            var carro = await _carroRepository.Get(id, cancellationToken);

            if (carro is null)
                return;

            carro.Atualizar(dto);

            await _carroRepository.Update(carro, cancellationToken);
        }

        public async Task Remover(Guid id, CancellationToken cancellationToken)
        {
            var carro = await _carroRepository.Get(id, cancellationToken);

            if (carro is null)
                return;

            await _carroRepository.Delete(carro, cancellationToken);
        }

        public async Task<IEnumerable<CarroDto>> ObterTodos()
        {
            var carros = await _carroRepository.GetAll();

            return carros.Select(x => new CarroDto
            {
                Id = x.Id,
                Placa = x.Placa,
                Ano = x.Ano,
                Marca = x.Marca,
                Modelo = x.Modelo,
            });
        }

        public async Task<CarroDto> ObterPorId(Guid id, CancellationToken cancellationToken)
        {
            var carro = await _carroRepository.Get(id, cancellationToken);
            if (carro is null)
                return null;

            return new CarroDto
            {
                Id = id,
                Placa = carro.Placa,
                Ano = carro.Ano,
                Marca = carro.Marca,
                Modelo = carro.Modelo,
            };
        }
    }
}
