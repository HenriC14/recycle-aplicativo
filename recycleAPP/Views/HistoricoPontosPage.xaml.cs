
using recycleAPP.Services;

namespace recycleAPP.Views;

public partial class HistoricoPontosPage : ContentPage
{
    public HistoricoPontosPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        CarregarHistorico();
    }

    // ==========================================
    // CARREGAR HISTÓRICO
    // ==========================================

    private void CarregarHistorico()
    {
        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is null)
        {
            SaldoAtualLabel.Text = "0";
            EntradasLabel.Text = "+0";
            SaidasLabel.Text = "-0";

            HistoricoCollectionView.ItemsSource = null;

            return;
        }

        string username = usuario.Username;

        var movimentacoes =
            HistoricoPontosService.ObterHistorico(username);

        // Saldo atual da conta.
        SaldoAtualLabel.Text =
            usuario.SaldoPontos.ToString("N0");

        // Total de pontos recebidos.
        int entradas =
            HistoricoPontosService.ObterTotalEntradas(username);

        EntradasLabel.Text =
            $"+{entradas:N0}";

        // Total de pontos gastos.
        int saidas =
            HistoricoPontosService.ObterTotalSaidas(username);

        SaidasLabel.Text =
            $"-{saidas:N0}";

        // Lista de movimentações.
        HistoricoCollectionView.ItemsSource =
            movimentacoes;
    }

    // ==========================================
    // VOLTAR
    // ==========================================

    private async void OnVoltarClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
