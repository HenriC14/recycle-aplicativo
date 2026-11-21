
namespace recycleAPP.Views;

public partial class DetalhesProdutoPage : ContentPage
{
    public DetalhesProdutoPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // VOLTAR PARA A PÁGINA ANTERIOR
    // ==========================================

    private async void OnVoltarClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                $"Não foi possível voltar: {ex.Message}",
                "OK"
            );
        }
    }

    // ==========================================
    // TROCAR PRODUTO POR PONTOS
    // ==========================================

    private async void OnTrocarClicked(
        object sender,
        EventArgs e)
    {
        await DisplayAlert(
            "Troca de produto",
            "A funcionalidade de troca por pontos será implementada futuramente.",
            "OK"
        );
    }
}
 //a 