
using System.Collections.ObjectModel;
using recycleAPP.Services;

namespace recycleAPP.Views;

public partial class NovaReciclagemPage : ContentPage
{
    private readonly MockUserService _mockService = new();

    private List<MockUser> _todosOsPontos = new();

    private readonly HashSet<string> _filtrosSelecionados =
        new(StringComparer.OrdinalIgnoreCase);

    public ObservableCollection<MockUser> PontosFiltrados { get; set; }
        = new();

    private string _termoPesquisa = string.Empty;

    public NovaReciclagemPage()
    {
        InitializeComponent();

        BindingContext = this;
    }

    // ==========================================
    // APARECER NA TELA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MockUserService.FavoritosAlterados -= OnFavoritosAlterados;
        MockUserService.FavoritosAlterados += OnFavoritosAlterados;

        if (_todosOsPontos.Count == 0)
        {
            await CarregarPontosAsync();
        }
        else
        {
            AplicarFiltro();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        MockUserService.FavoritosAlterados -= OnFavoritosAlterados;
    }

    // ==========================================
    // CARREGAR PONTOS DE COLETA
    // ==========================================

    private async Task CarregarPontosAsync()
    {
        _todosOsPontos = await _mockService.GetPontosColetaAsync();

        AplicarFiltro();
    }

    // ==========================================
    // PESQUISA EM TEMPO REAL
    // ==========================================

    private void OnPesquisaTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        _termoPesquisa = e.NewTextValue?.Trim() ?? string.Empty;

        AplicarFiltro();
    }

    // ==========================================
    // FILTROS DE MATERIAIS
    // ==========================================

    private void OnFiltroClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        string material =
            button.CommandParameter?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(material))
            return;

        if (_filtrosSelecionados.Contains(material))
        {
            _filtrosSelecionados.Remove(material);
        }
        else
        {
            _filtrosSelecionados.Add(material);
        }

        AplicarFiltro();

        AtualizarBotoes();
    }

    // ==========================================
    // APLICAR PESQUISA E FILTROS
    // ==========================================

    private void AplicarFiltro()
    {
        string usuarioAtual =
            CurrentSession.UsuarioLogado?.Username ?? string.Empty;

        var resultado = _todosOsPontos

            // Primeiro respeita os filtros de materiais.
            .Where(AtendeFiltrosSelecionados)

            // Depois pesquisa pelo nome.
            // Favoritos não desaparecem por causa da pesquisa.
            .Where(ponto =>
            {
                bool favorito =
                    !string.IsNullOrWhiteSpace(usuarioAtual) &&
                    MockUserService.EstaFavorito(
                        usuarioAtual,
                        ponto.Username);

                bool correspondePesquisa =
                    string.IsNullOrWhiteSpace(_termoPesquisa) ||
                    ponto.Nome.Contains(
                        _termoPesquisa,
                        StringComparison.OrdinalIgnoreCase);

                return favorito || correspondePesquisa;
            })

            // Favoritos aparecem primeiro.
            .OrderByDescending(ponto =>
                !string.IsNullOrWhiteSpace(usuarioAtual) &&
                MockUserService.EstaFavorito(
                    usuarioAtual,
                    ponto.Username))

            .ToList();

        PontosFiltrados.Clear();

        foreach (var ponto in resultado)
        {
            PontosFiltrados.Add(ponto);
        }
    }

    // ==========================================
    // VERIFICAR FILTROS SELECIONADOS
    // ==========================================

    private bool AtendeFiltrosSelecionados(MockUser ponto)
    {
        if (_filtrosSelecionados.Count == 0)
            return true;

        var materiaisDoColetor =
            ponto.MateriaisAceitos.ToHashSet(
                StringComparer.OrdinalIgnoreCase);

        // Os materiais devem ser exatamente iguais
        // aos selecionados pelo usuário.
        return materiaisDoColetor.SetEquals(
            _filtrosSelecionados);
    }

    // ==========================================
    // ATUALIZAR LISTA QUANDO FAVORITAR
    // ==========================================

    private void OnFavoritosAlterados()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            AplicarFiltro();
        });
    }

    // ==========================================
    // ATUALIZAR APARÊNCIA DOS FILTROS
    // ==========================================

    private void AtualizarBotoes()
    {
        AtualizarBotao(PlasticoButton, "Plastico");
        AtualizarBotao(MetalButton, "Metal");
        AtualizarBotao(VidroButton, "Vidro");
        AtualizarBotao(PapelButton, "Papel");
    }

    private void AtualizarBotao(
        Button button,
        string material)
    {
        bool selecionado =
            _filtrosSelecionados.Contains(material);

        if (selecionado)
        {
            button.BackgroundColor =
                Color.FromArgb("#3FBF63");

            button.TextColor = Colors.White;
        }
        else
        {
            button.BackgroundColor =
                Color.FromArgb("#696969");

            button.TextColor = Colors.White;
        }
    }
}
