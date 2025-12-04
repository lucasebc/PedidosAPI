using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PedidosAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using webapiPedidos.DTOs;
using webapiPedidos.Models;

namespace webapiPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PedidosController(AppDbContext db)
        {
            _db = db;
        }

        // POST api/pedidos/novo
        [HttpPost("novo")]
        public async Task<IActionResult> CriarPedido()
        {
            var pedido = new Pedido();
            _db.Pedidos.Add(pedido);
            await _db.SaveChangesAsync();
            return Ok(pedido);
        }

        // GET api/pedidos
        [HttpGet]
        public async Task<IActionResult> ListarPedidos()
        {
            var pedidos = await _db.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .ToListAsync();

            return Ok(pedidos);
        }

        // GET api/pedidos/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPedido(int id)
        {
            var pedido = await _db.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }

        // POST api/pedidos/{id}/produto
        [HttpPost("{id}/produto")]
        public async Task<IActionResult> AdicionarProduto(int id, [FromBody] AdicionarProdutoDto dto)
        {
            var pedido = await _db.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            if (pedido.Status == StatusPedido.Fechado)
                return BadRequest("Pedido já está fechado.");

            var produto = await _db.Produtos.FindAsync(dto.ProdutoId);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            var item = new ItemPedido
            {
                PedidoId = pedido.Id,
                ProdutoId = produto.Id,
                Quantidade = dto.Quantidade,
                PrecoUnitario = produto.Preco,

                //Produto = produto,
                //Pedido = pedido
            };

            pedido.Itens.Add(item);
            await _db.SaveChangesAsync();

            return Ok(pedido);
        }

        // DELETE api/pedidos/{id}/produto/{produtoId}
        [HttpDelete("{id}/produto/{produtoId}")]
        public async Task<IActionResult> RemoverProduto(int id, int produtoId)
        {
            var item = await _db.ItensPedido
                .FirstOrDefaultAsync(i => i.PedidoId == id && i.ProdutoId == produtoId);

            if (item == null)
                return NotFound();

            _db.ItensPedido.Remove(item);
            await _db.SaveChangesAsync();

            return Ok();
        }

        // POST api/pedidos/{id}/fechar
        [HttpPost("{id}/fechar")]
        public async Task<IActionResult> FecharPedido(int id)
        {
            var pedido = await _db.Pedidos.FindAsync(id);

            if (pedido == null)
                return NotFound();

            if (pedido.Itens.Count == 0)
                return BadRequest("O pedido não tem produtos adicionados e não pode ser fechado.");

            if (pedido.Status == StatusPedido.Fechado)
                return BadRequest("Pedido já está fechado.");

            pedido.Status = StatusPedido.Fechado;

            await _db.SaveChangesAsync();

            return Ok(pedido);
        }
    }

}
