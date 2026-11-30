
using Microsoft.Maui.Graphics;

namespace recycleAPP.Models;

public class MovimentacaoPontos
{
    public DateTime Data { get; set; }

    // Reciclagem ou compra.
    public bool Entrada { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Detalhes { get; set; } = string.Empty;

    // Quantidade reciclada em kg.
    public double QuantidadeRecicladaKg { get; set; }

    // Nome do ponto de coleta.
    public string LocalReciclado { get; set; } = string.Empty;

    // Materiais entregues na reciclagem.
    public List<string> Materiais { get; set; } = new();

    // Quantidade absoluta de pontos movimentados.
    public int QuantidadePontos { get; set; }

    // Saldo depois dessa movimentação.
    public int SaldoApos { get; set; }

    public string Icone =>
        Entrada ? "♻" : "🛒";

    public string TipoTexto =>
        Entrada ? "Pontos recebidos" : "Pontos utilizados";

    public string PontosFormatados =>
        Entrada
            ? $"+{QuantidadePontos:N0} pontos"
            : $"-{QuantidadePontos:N0} pontos";

    public string DataFormatada =>
        Data.ToString("dd/MM/yyyy");

    public string SaldoFormatado =>
        $"Saldo após movimentação: {SaldoApos:N0} pontos";

    public Color CorPontos =>
        Entrada
            ? Color.FromArgb("#168B45")
            : Color.FromArgb("#D34B4B");

    public string DetalhesCompletos =>
        Detalhes;
}
    