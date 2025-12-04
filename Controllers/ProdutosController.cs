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

namespace PedidosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProdutosController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("novo")]
        public async Task<IActionResult> CriarProduto([FromBody] Produto novoProduto)
        {
            _db.Produtos.Add(novoProduto);
            await _db.SaveChangesAsync();
            return Ok(novoProduto);
        }
    }
}
