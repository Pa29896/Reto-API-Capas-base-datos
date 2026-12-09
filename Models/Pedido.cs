namespace RetoPedidos.Models;

public class Pedido
{
    public int Id { get; set; }
    public string Cliente { get; set; } = "";
    public decimal Importe { get; set; }
    public int Cantidad { get; set; }
}
