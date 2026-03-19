using Microsoft.AspNetCore.Mvc;
using Treinamento.Domain.Dto;
using Treinamento.Service.Interfaces;

namespace Treinamento.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {
        private readonly ICarroService _carroService;

        public CarroController(ICarroService carroService)
        {
            _carroService = carroService;
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar([FromBody] CarroDto dto, CancellationToken cancellationToken = default)
        {
            await _carroService.Adicionar(dto, cancellationToken);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] CarroDto dto, CancellationToken cancellationToken = default)
        {
            await _carroService.Atualizar(id, dto, cancellationToken);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(Guid id, CancellationToken cancellationToken = default)
        {
            await _carroService.Remover(id, cancellationToken);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var carros = await _carroService.ObterTodos();
            return Ok(carros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken = default)
        {
            var carro = await _carroService.ObterPorId(id, cancellationToken);
            if (carro is null)
                return NotFound();
            return Ok(carro);
        }
    }
}
