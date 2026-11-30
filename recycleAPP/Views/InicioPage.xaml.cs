
using recycleAPP.Models;
using recycleAPP.Services;
using recycleAPP.Views.Controls;
using System.Collections.ObjectModel;

namespace recycleAPP.Views;

public partial class InicioPage : ContentPage
{
    private readonly MockUserService _mockUserService = new();

    private readonly ObservableCollection<PontoProximoItem>
        _pontosProximos = new();

    public InicioPage()
    {
        InitializeComponent();

        PontosProximosCollectionView.ItemsSource =
            _pontosProximos;
    }

    // ==========================================
    // CARREGAR PÁGINA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarPaginaAsync();
    }

    private async Task CarregarPaginaAsync()
    {
        CarregarDadosUsuario();

        await CarregarPontosProximosAsync();

        await CarregarPublicacoesAsync();
    }

    // ==========================================
    // DADOS DO USUÁRIO LOGADO
    // ==========================================

    private void CarregarDadosUsuario()
    {
        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is null)
        {
            PontosLabel.Text = "0";
            ImagemPerfil.Source = null;
            return;
        }

        PontosLabel.Text =
            usuario.SaldoPontos.ToString("N0");

        ImagemPerfil.Source =
            string.IsNullOrWhiteSpace(usuario.ImagemDePerfil)
                ? null
                : usuario.ImagemDePerfil;
    }

    // ==========================================
    // PONTOS DE COLETA PRÓXIMOS
    // ==========================================

    private async Task CarregarPontosProximosAsync()
    {
        _pontosProximos.Clear();

        var pontos =
            await _mockUserService.GetPontosColetaAsync();

        // Distâncias ilustrativas para a demonstração.
        // Quando tivermos a localização do usuário,
        // elas poderão ser calculadas automaticamente.

        var distancias = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["ferrovelho"] = "📍 1,2 km",
            ["metalforth"] = "📍 2,0 km",
            ["plastisul"] = "📍 2,4 km",
            ["papelnovo"] = "📍 1,5 km",
            ["vidroverde"] = "📍 2,3 km",
            ["ecodupla"] = "📍 2,8 km",
            ["reciclatres"] = "📍 2,5 km"
        };

        var resultado = pontos
            .Select(ponto => new PontoProximoItem
            {
                Ponto = ponto,

                Distancia =
                    distancias.TryGetValue(
                        ponto.Username,
                        out string? distancia)
                        ? distancia
                        : "📍 Distância não disponível",

                Imagem =
                    string.IsNullOrWhiteSpace(ponto.ImagemDePerfil)
                        ? null
                        : ponto.ImagemDePerfil
            })
            .OrderBy(item =>
                ObterDistanciaNumerica(item.Distancia))
            .ToList();

        foreach (var item in resultado)
        {
            _pontosProximos.Add(item);
        }
    }

    private static double ObterDistanciaNumerica(
        string distancia)
    {
        string numero = distancia
            .Replace("📍", "")
            .Replace("km", "")
            .Trim()
            .Replace(",", ".");

        return double.TryParse(
            numero,
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out double valor)
                ? valor
                : double.MaxValue;
    }

    // ==========================================
    // ABRIR PERFIL DO PONTO DE COLETA
    // ==========================================

    private async void OnPontoProximoTapped(
        object sender,
        TappedEventArgs e)
    {
        if (sender is not Border border ||
            border.BindingContext is not PontoProximoItem item)
            return;

        var parametros = new Dictionary<string, object>
        {
            { "Usuario", item.Ponto }
        };

        await Shell.Current.GoToAsync(
            nameof(PerfilColetorPage),
            parametros);
    }

    // ==========================================
    // VER TODOS OS PONTOS
    // ==========================================

    private async void OnVerTodosPontosClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(NovaReciclagemPage));
    }

    // ==========================================
    // CARREGAR PUBLICAÇÕES
    // ==========================================

    private async Task CarregarPublicacoesAsync()
    {
        PublicacoesContainer.Children.Clear();

        // Recupera a conta Maria diretamente do Mock.
        var maria = await _mockUserService.TryLoginAsync(
            "maria",
            "123456");

        if (maria is null)
            return;

        // Todas as publicações abaixo pertencem à Maria.
        // O modelo não está limitado a essa conta.

        var publicacoes = new List<PublicacaoReciclagem>
        {
            new()
            {
                Autor = maria,
                Data = DateTime.Today.AddHours(14).AddMinutes(30),
                PontoColetaNome = "Ferro Velho Conceição",
                PesoKg = 3.5,
                Materiais = new List<string>
                {
                    "Papel"
                }
            },

            new()
            {
                Autor = maria,
                Data = DateTime.Today.AddDays(-1).AddHours(16).AddMinutes(20),
                PontoColetaNome = "Metal Forte Reciclagem",
                PesoKg = 8.5,
                Materiais = new List<string>
                {
                    "Metal",
                    "Plástico"
                }
            },

            new()
            {
                Autor = maria,
                Data = DateTime.Today.AddDays(-2).AddHours(10).AddMinutes(15),
                PontoColetaNome = "Plastisul Reciclagem",
                PesoKg = 5.2,
                Materiais = new List<string>
                {
                    "Plástico"
                }
            },

            new()
            {
                Autor = maria,
                Data = DateTime.Today.AddDays(-3).AddHours(11).AddMinutes(40),
                PontoColetaNome = "Papel Novo Coleta",
                PesoKg = 6.7,
                Materiais = new List<string>
                {
                    "Papel",
                    "Papelão"
                }
            },

            new()
            {
                Autor = maria,
                Data = DateTime.Today.AddDays(-5).AddHours(9).AddMinutes(10),
                PontoColetaNome = "Vidro Verde Coleta",
                PesoKg = 4.3,
                Materiais = new List<string>
                {
                    "Vidro"
                }
            }
        };

        foreach (var publicacao in publicacoes
                     .OrderByDescending(p => p.Data))
        {
            var card = new PublicacaoReciclagemCard
            {
                Publicacao = publicacao
            };

            PublicacoesContainer.Children.Add(card);
        }
    }

    // ==========================================
    // HISTÓRICO DE PONTOS
    // ==========================================

    private async void OnHistoricoClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(HistoricoPontosPage));
    }

    // ==========================================
    // MODELO VISUAL DOS PONTOS PRÓXIMOS
    // ==========================================

    public class PontoProximoItem
    {
        public MockUser Ponto { get; set; } = null!;

        public string Distancia { get; set; } =
            string.Empty;

        public string? Imagem { get; set; }
    }
}
