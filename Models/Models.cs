using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace webapiPedidos.Models
{
    public enum StatusPedido
    {
        Aberto = 1,
        Fechado = 2,
        Cancelado = 3
    }
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public bool Ativo { get; set; } = true;
    }

    public class Pedido
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public StatusPedido Status { get; set; } = StatusPedido.Aberto;

        public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }

    public class ItemPedido
    {
        public int Id { get; set; }
        [ForeignKey("Pedido")]
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        [ForeignKey("Produto")]
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; } 

        public int Quantidade { get; set; }

        public decimal PrecoUnitario { get; set; }

        public decimal Total => Quantidade * PrecoUnitario;
    }


   

}
