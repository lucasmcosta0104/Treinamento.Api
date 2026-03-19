using Treinamento.Domain.Entities;
using Treinamento.Infrastructure.Interface;

namespace Treinamento.Infrastructure.Repositories
{
    public class CarroRepository : Repository<Carro>, ICarroRepository
    {
        public CarroRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
