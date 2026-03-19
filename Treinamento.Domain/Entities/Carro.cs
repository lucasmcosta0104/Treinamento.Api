using Treinamento.Domain.Dto;

namespace Treinamento.Domain.Entities
{
    public class Carro
    {
        public Guid Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Placa { get; set; }
        public bool Disponivel { get; set; }

        public static implicit operator Carro(CarroDto dto)
        {
            return new Carro
            {
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                Ano = dto.Ano,
                Placa = dto.Placa,
                Disponivel = true
            };
        }

        public void Atualizar(CarroDto dto)
        {
            Marca = dto.Marca;
            Modelo = dto.Modelo;
            Ano = dto.Ano;
            Placa = dto.Placa;
        }
    }
}
