using System.ComponentModel.DataAnnotations;

namespace RetoPedidos.Dtos;

public class PedidoInDto
{
    [Required, StringLength(100)]
    public string Cliente { get; set; } = "";
    [Range(0.01, 100000)]
    public decimal Importe { get; set; }
    [Range(0, int.MaxValue)]
    public int Cantidad { get; set; }
}
