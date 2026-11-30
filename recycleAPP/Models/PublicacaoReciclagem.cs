
using recycleAPP.Services;
using System.Globalization;

namespace recycleAPP.Models;

public class PublicacaoReciclagem
{
    // Identificação da publicação.

    public Guid Id { get; set; } = Guid.NewGuid();

    // Conta que realizou a reciclagem.

    public MockUser Autor { get; set; } = null!;

    // Data e horário da reciclagem.

    public DateTime Data { get; set; } = DateTime.Now;

    // Local onde a reciclagem foi realizada.

    public string PontoColetaNome { get; set; } =
        string.Empty;

    // Quantidade reciclada em quilogramas.

    public double PesoKg { get; set; }

    // Materiais reciclados.

    public List<string> Materiais { get; set; } = new();

    // ==========================================
    // PROPRIEDADES PARA EXIBIÇÃO
    // ==========================================

    public string PesoFormatado =>
        $"{PesoKg.ToString("0.#", CultureInfo.InvariantCulture)} kg";

    public string MateriaisTexto =>
        string.Join(" • ", Materiais);

    public string DataFormatada =>
        Data.Date == DateTime.Today
            ? $"Hoje · {Data:HH:mm}"
            : Data.ToString("dd/MM/yyyy · HH:mm");
}
