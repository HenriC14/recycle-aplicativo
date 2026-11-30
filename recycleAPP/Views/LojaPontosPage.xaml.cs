
using System.Collections.ObjectModel;
using recycleAPP.Models;
using recycleAPP.Services;
using recycleAPP.Views;

namespace recycleAPP.Views;

public partial class LojaPontosPage : ContentPage
{
    private List<ProdutoLoja> _todosOsProdutos = new();

    private readonly ObservableCollection<ProdutoLoja> _produtosExibidos =
        new();

    private string _categoriaSelecionada = "Todos";

    public LojaPontosPage()
    {
        InitializeComponent();

        // Carrega os produtos do catálogo Mock.
        _todosOsProdutos = LojaProdutosService.ObterProdutos();

        ProdutosCollectionView.ItemsSource = _produtosExibidos;

        // Exibe todos os produtos inicialmente.
        AplicarFiltroCategoria();
    }


    // ==========================================
    // ABRIR HISTÓRICO DE PONTOS
    // ==========================================

    private async void OnHistoricoClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(HistoricoPontosPage)
        );
    }


    // ==========================================
    // VOLTAR PARA A PÁGINA ANTERIOR
    // ==========================================

    private async void OnVoltarClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }



    // ==========================================
    // ATUALIZAR INFORMAÇÕES DO USUÁRIO
    // ==========================================

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is not null)
        {
            PontosLabel.Text =
                usuario.SaldoPontos.ToString("N0");

            ImagemPerfil.Source =
                string.IsNullOrWhiteSpace(usuario.ImagemDePerfil)
                    ? null
                    : usuario.ImagemDePerfil;
        }
        else
        {
            PontosLabel.Text = "0";

            ImagemPerfil.Source = null;
        }
    }

    // ==========================================
    // SELEÇÃO DE CATEGORIAS
    // ==========================================

    private void OnCategoriaClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button button)
            return;

        _categoriaSelecionada =
            button.CommandParameter?.ToString() ?? "Todos";

        AplicarFiltroCategoria();

        AtualizarBotoesCategoria();
    }

    // ==========================================
    // APLICAR FILTRO
    // ==========================================

    private void AplicarFiltroCategoria()
    {
        IEnumerable<ProdutoLoja> resultado = _todosOsProdutos;

        if (_categoriaSelecionada != "Todos")
        {
            resultado = resultado.Where(produto =>
                produto.Categoria.Equals(
                    _categoriaSelecionada,
                    StringComparison.OrdinalIgnoreCase));
        }

        _produtosExibidos.Clear();

        foreach (var produto in resultado)
        {
            _produtosExibidos.Add(produto);
        }
    }

    // ==========================================
    // ATUALIZAR VISUAL DOS BOTÕES
    // ==========================================

    private void AtualizarBotoesCategoria()
    {
        AtualizarBotao(TodosButton, "Todos");
        AtualizarBotao(EletronicosButton, "Eletrônicos");
        AtualizarBotao(CasaButton, "Casa");
        AtualizarBotao(DiversosButton, "Diversos");
    }

    private void AtualizarBotao(
        Button button,
        string categoria)
    {
        bool selecionado =
            _categoriaSelecionada.Equals(
                categoria,
                StringComparison.OrdinalIgnoreCase);

        if (selecionado)
        {
            button.BackgroundColor =
                Color.FromArgb("#087B39");

            button.TextColor = Colors.White;

            button.BorderColor =
                Color.FromArgb("#087B39");
        }
        else
        {
            button.BackgroundColor = Colors.White;

            button.TextColor =
                Color.FromArgb("#087B39");

            button.BorderColor =
                Color.FromArgb("#D5E9D9");
        }
    }
}
