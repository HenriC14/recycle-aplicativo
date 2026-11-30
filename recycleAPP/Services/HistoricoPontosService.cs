
using recycleAPP.Models;

namespace recycleAPP.Services;

/// <summary>
/// Histórico temporário de movimentações de pontos.
/// Os dados são fictícios e servem para desenvolver a interface.
/// Futuramente, este serviço poderá ser substituído pelo banco de dados.
/// </summary>
public static class HistoricoPontosService
{
    private static readonly Dictionary<string, List<MovimentacaoPontos>>
        Historicos = new(StringComparer.OrdinalIgnoreCase);

    public static List<MovimentacaoPontos> ObterHistorico(
        string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return new List<MovimentacaoPontos>();

        if (!Historicos.ContainsKey(username))
        {
            Historicos[username] = CriarHistoricoFicticio();
        }

        // Mais recentes primeiro na interface.
        return Historicos[username]
            .OrderByDescending(m => m.Data)
            .ToList();
    }

    private static List<MovimentacaoPontos> CriarHistoricoFicticio()
    {
        var hoje = DateTime.Today;

        var movimentacoes = new List<MovimentacaoPontos>
        {
            // ======================================
            // RECICLAGEM 1
            // ======================================

            new()
            {
                Data = hoje.AddDays(-35),
                Entrada = true,
                Titulo = "Reciclagem realizada",
                Detalhes = "Entrega de materiais recicláveis",
                QuantidadeRecicladaKg = 8.5,
                LocalReciclado = "Ferro Velho Conceição",
                Materiais = new()
                {
                    "Plástico",
                    "Papel"
                },
                QuantidadePontos = 850
            },

            // ======================================
            // RECICLAGEM 2
            // ======================================

            new()
            {
                Data = hoje.AddDays(-28),
                Entrada = true,
                Titulo = "Reciclagem realizada",
                Detalhes = "Entrega de materiais recicláveis",
                QuantidadeRecicladaKg = 6.2,
                LocalReciclado = "Metal Forte Reciclagem",
                Materiais = new()
                {
                    "Metal"
                },
                QuantidadePontos = 620
            },

            // ======================================
            // COMPRA 1
            // ======================================

            new()
            {
                Data = hoje.AddDays(-23),
                Entrada = false,
                Titulo = "Compra na Loja de Pontos",
                Detalhes = "Resgate de produto: Fone de Ouvido Sem Fio",
                QuantidadePontos = 1200
            },

            // ======================================
            // RECICLAGEM 3
            // ======================================

            new()
            {
                Data = hoje.AddDays(-17),
                Entrada = true,
                Titulo = "Reciclagem realizada",
                Detalhes = "Entrega de materiais recicláveis",
                QuantidadeRecicladaKg = 4.3,
                LocalReciclado = "Papel Novo Coleta",
                Materiais = new()
                {
                    "Papel"
                },
                QuantidadePontos = 430
            },

            // ======================================
            // RECICLAGEM 4
            // ======================================

            new()
            {
                Data = hoje.AddDays(-12),
                Entrada = true,
                Titulo = "Reciclagem realizada",
                Detalhes = "Entrega de materiais recicláveis",
                QuantidadeRecicladaKg = 9.0,
                LocalReciclado = "Ferro Velho Conceição",
                Materiais = new()
                {
                    "Plástico",
                    "Vidro",
                    "Metal"
                },
                QuantidadePontos = 900
            },

            // ======================================
            // COMPRA 2
            // ======================================

            new()
            {
                Data = hoje.AddDays(-7),
                Entrada = false,
                Titulo = "Compra na Loja de Pontos",
                Detalhes = "Resgate de produto: Sanduicheira Press Grill",
                QuantidadePontos = 800
            },

            // ======================================
            // RECICLAGEM 5
            // ======================================

            new()
            {
                Data = hoje.AddDays(-2),
                Entrada = true,
                Titulo = "Reciclagem realizada",
                Detalhes = "Entrega de materiais recicláveis",
                QuantidadeRecicladaKg = 2.0,
                LocalReciclado = "Vidro Verde Coleta",
                Materiais = new()
                {
                    "Vidro"
                },
                QuantidadePontos = 200
            }
        };

        // Calcula o saldo acumulado em ordem cronológica.
        int saldo = 0;

        foreach (var movimentacao in movimentacoes.OrderBy(m => m.Data))
        {
            if (movimentacao.Entrada)
                saldo += movimentacao.QuantidadePontos;
            else
                saldo -= movimentacao.QuantidadePontos;

            movimentacao.SaldoApos = saldo;
        }

        return movimentacoes;
    }

    public static int ObterTotalEntradas(string username)
    {
        return ObterHistorico(username)
            .Where(m => m.Entrada)
            .Sum(m => m.QuantidadePontos);
    }

    public static int ObterTotalSaidas(string username)
    {
        return ObterHistorico(username)
            .Where(m => !m.Entrada)
            .Sum(m => m.QuantidadePontos);
    }
}
