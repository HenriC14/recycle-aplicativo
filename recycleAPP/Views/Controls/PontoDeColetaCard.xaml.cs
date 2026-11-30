
using recycleAPP.Services;

namespace recycleAPP.Views.Controls;

public partial class PontoDeColetaCard : ContentView
{
    public PontoDeColetaCard()
    {
        InitializeComponent();
    }

    // ==========================================
    // ABRIR PERFIL DO COLETOR
    // ==========================================

    private async void OnCardTapped(
        object sender,
        TappedEventArgs e)
    {
        if (BindingContext is not MockUser usuario)
            return;

        var parametros = new Dictionary<string, object>
        {
            { "Usuario", usuario }
        };

        await Shell.Current.GoToAsync(
            nameof(Views.PerfilColetorPage),
            parametros);
    }

    // ==========================================
    // FAVORITAR / DESFAVORITAR
    // ==========================================

    private void OnFavoritarClicked(
        object sender,
        EventArgs e)
    {
        if (BindingContext is not MockUser ponto)
            return;

        string? usuarioAtual =
            CurrentSession.UsuarioLogado?.Username;

        if (string.IsNullOrWhiteSpace(usuarioAtual))
            return;

        MockUserService.AlternarFavorito(
            usuarioAtual,
            ponto.Username);

        AtualizarEstrela();
    }

    // ==========================================
    // ATUALIZAR ESTRELA
    // ==========================================

    private void AtualizarEstrela()
    {
        if (BindingContext is not MockUser ponto)
            return;

        string? usuarioAtual =
            CurrentSession.UsuarioLogado?.Username;

        bool favorito =
            !string.IsNullOrWhiteSpace(usuarioAtual) &&
            MockUserService.EstaFavorito(
                usuarioAtual,
                ponto.Username);

        if (favorito)
        {
            FavoritarButton.Text = "★";
            FavoritarButton.TextColor =
                Color.FromArgb("#E6B800");
        }
        else
        {
            FavoritarButton.Text = "☆";
            FavoritarButton.TextColor =
                Color.FromArgb("#D6A500");
        }
    }

    // ==========================================
    // ATUALIZAR MATERIAIS E FAVORITO
    // ==========================================

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        if (BindingContext is not MockUser usuario)
            return;

        AceitaPlastico.IsVisible =
            usuario.MateriaisAceitos.Contains(
                "Plastico",
                StringComparer.OrdinalIgnoreCase);

        AceitaMetal.IsVisible =
            usuario.MateriaisAceitos.Contains(
                "Metal",
                StringComparer.OrdinalIgnoreCase);

        AceitaVidro.IsVisible =
            usuario.MateriaisAceitos.Contains(
                "Vidro",
                StringComparer.OrdinalIgnoreCase);

        AceitaPapel.IsVisible =
            usuario.MateriaisAceitos.Contains(
                "Papel",
                StringComparer.OrdinalIgnoreCase);

        AtualizarEstrela();
    }
}
