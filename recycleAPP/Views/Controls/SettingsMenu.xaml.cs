
using recycleAPP.Services;
using recycleAPP.Views;

namespace recycleAPP.Views.Controls;

public partial class SettingsMenu : ContentView
{
    public SettingsMenu()
    {
        InitializeComponent();
    }

    private void OnEngrenagemTapped(
        object sender,
        EventArgs e)
    {
        DropdownBorder.IsVisible =
            !DropdownBorder.IsVisible;
    }

    // ==========================================
    // LOGOUT
    // ==========================================

    private async void OnLogoutClicked(
        object sender,
        EventArgs e)
    {
        DropdownBorder.IsVisible = false;

        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is null)
            return;

        // Verifica se existe reciclagem ativa
        // pertencente ao usuário atual.
        bool possuiReciclagemAtiva =
            ReciclagemEmAndamentoService.EstaAtivaPara(
                usuario.Username
            );

        if (possuiReciclagemAtiva)
        {
            // Exibe a confirmação personalizada.
            bool desejaEncerrar =
                await ConfirmarEncerramentoReciclagemPage
                    .MostrarAsync();

            // Cancelar mantém a conta e a reciclagem.
            if (!desejaEncerrar)
                return;

            // Encerrar finaliza a reciclagem.
            ReciclagemEmAndamentoService.Encerrar(
                usuario.Username
            );
        }

        // ======================================
        // FINALIZAR SESSÃO
        // ======================================

        CurrentSession.UsuarioLogado = null;

        CurrentSession.NotificacoesColetorVerificadas = false;

        await Shell.Current.GoToAsync(
            nameof(SelecionarTipoPage)
        );
    }
}
