
using Microsoft.Maui.Controls.Shapes;

namespace recycleAPP.Views;

public class ConfirmarEncerramentoReciclagemPage : ContentPage
{
    private readonly TaskCompletionSource<bool> _resultado =
        new();

    private bool _respondido;

    private ConfirmarEncerramentoReciclagemPage()
    {
        BackgroundColor = Color.FromArgb("#99000000");

        // ======================================
        // TÍTULO
        // ======================================

        var titulo = new Label
        {
            Text = "Reciclagem em andamento",
            FontSize = 19,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Black,
            HorizontalTextAlignment = TextAlignment.Center
        };

        // ======================================
        // MENSAGEM
        // ======================================

        var mensagem = new Label
        {
            Text = "Você precisa encerrar a reciclagem antes de sair da sua conta.",
            FontSize = 14,
            TextColor = Color.FromArgb("#555555"),
            HorizontalTextAlignment = TextAlignment.Center
        };

        // ======================================
        // BOTÃO CANCELAR
        // ======================================

        var cancelarButton = new Button
        {
            Text = "Cancelar",
            BackgroundColor = Color.FromArgb("#AAAAAA"),
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 12,
            HeightRequest = 46,
            HorizontalOptions = LayoutOptions.Fill
        };

        cancelarButton.Clicked += async (sender, args) =>
        {
            await ResponderAsync(false);
        };

        // ======================================
        // BOTÃO ENCERRAR
        // ======================================

        var encerrarButton = new Button
        {
            Text = "Encerrar",
            BackgroundColor = Color.FromArgb("#3FBF63"),
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 12,
            HeightRequest = 46,
            HorizontalOptions = LayoutOptions.Fill
        };

        encerrarButton.Clicked += async (sender, args) =>
        {
            await ResponderAsync(true);
        };

        // ======================================
        // ORGANIZAÇÃO DOS BOTÕES
        // ======================================

        var botoesGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition
                {
                    Width = GridLength.Star
                },

                new ColumnDefinition
                {
                    Width = GridLength.Star
                }
            },

            ColumnSpacing = 10
        };

        botoesGrid.Children.Add(cancelarButton);
        Grid.SetColumn(cancelarButton, 0);

        botoesGrid.Children.Add(encerrarButton);
        Grid.SetColumn(encerrarButton, 1);

        // ======================================
        // CONTEÚDO DO CARTÃO
        // ======================================

        var conteudo = new VerticalStackLayout
        {
            Spacing = 16,
            Children =
            {
                titulo,
                mensagem,
                botoesGrid
            }
        };

        var cartao = new Border
        {
            BackgroundColor = Colors.White,
            Stroke = Colors.Transparent,

            StrokeShape = new RoundRectangle
            {
                CornerRadius = 18
            },

            Padding = 20,

            WidthRequest = 330,

            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,

            Content = conteudo
        };

        Content = new Grid
        {
            Padding = 20,
            Children =
            {
                cartao
            }
        };
    }

    // ==========================================
    // EXIBIR CONFIRMAÇÃO
    // ==========================================

    public static async Task<bool> MostrarAsync()
    {
        var pagina =
            new ConfirmarEncerramentoReciclagemPage();

        await Shell.Current.Navigation.PushModalAsync(
            pagina
        );

        return await pagina._resultado.Task;
    }

    // ==========================================
    // PROCESSAR RESPOSTA
    // ==========================================

    private async Task ResponderAsync(bool encerrar)
    {
        if (_respondido)
            return;

        _respondido = true;

        await Shell.Current.Navigation.PopModalAsync();

        _resultado.TrySetResult(encerrar);
    }
}
