
using Microsoft.Maui.Controls.Shapes;
using recycleAPP.Models;
using recycleAPP.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace recycleAPP.Views;

public partial class PerfilColetorPage : ContentPage, IQueryAttributable
{
    public MockUser? UsuarioExibido { get; set; }

    public PerfilColetorPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // RECEBER USUÁRIO PELA NAVEGAÇÃO
    // ==========================================

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Usuario", out var valor) &&
            valor is MockUser usuario)
        {
            UsuarioExibido = usuario;
        }
    }

    // ==========================================
    // CARREGAR PERFIL
    // ==========================================

    protected override void OnAppearing()
    {
        base.OnAppearing();

        UsuarioExibido ??= CurrentSession.UsuarioLogado;

        var usuario = UsuarioExibido;

        if (usuario is null)
        {
            NomeLabel.Text = "Nenhum coletor encontrado";
            return;
        }

        NomeLabel.Text = usuario.Nome;

        ImagemPerfil.Source =
            string.IsNullOrWhiteSpace(usuario.ImagemDePerfil)
                ? null
                : usuario.ImagemDePerfil;

        SeguidoresLabel.Text = usuario.Seguidores.ToString();
        SeguindoLabel.Text = usuario.Seguindo.ToString();

        HorarioLabel.Text = usuario.HorarioFuncionamento;

        StatusAbertoLabel.Text = usuario.PontoAberto
            ? "Aberto"
            : "Fechado";

        StatusAbertoLabel.TextColor = usuario.PontoAberto
            ? Color.FromArgb("#278B50")
            : Colors.Red;

        EnderecoLabel.Text = usuario.Endereco;

        // ======================================
        // MAPA
        // ======================================

        MapaColetor.MarkerTitle = usuario.Nome;
        MapaColetor.Latitude = usuario.Latitude;
        MapaColetor.Longitude = usuario.Longitude;

        // ======================================
        // MATERIAIS ACEITOS
        // ======================================

        MateriaisFlexLayout.Children.Clear();

        foreach (string material in usuario.MateriaisAceitos)
        {
            var imagem = MaterialIconHelper.ObterIcone(material);

            var item = new VerticalStackLayout
            {
                Spacing = 4,
                WidthRequest = 65,
                HorizontalOptions = LayoutOptions.Center
            };

            if (!string.IsNullOrWhiteSpace(imagem))
            {
                item.Children.Add(new Image
                {
                    Source = imagem,
                    HeightRequest = 35,
                    WidthRequest = 35,
                    Aspect = Aspect.AspectFit,
                    HorizontalOptions = LayoutOptions.Center
                });
            }

            item.Children.Add(new Label
            {
                Text = material,
                FontSize = 11,
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center
            });

            MateriaisFlexLayout.Children.Add(item);
        }

        // ======================================
        // BOTÕES DE AÇÃO
        // ======================================

        bool ehPerfilProprio =
            CurrentSession.UsuarioLogado is not null &&
            CurrentSession.UsuarioLogado.Username.Equals(
                usuario.Username,
                StringComparison.OrdinalIgnoreCase);

        NovaReciclagemBorder.IsVisible =
            !ehPerfilProprio &&
            CurrentSession.UsuarioLogado?.Tipo ==
            MockUserService.TipoUsuario.Reciclador;

        AcaoPerfilButton.Text = ehPerfilProprio
            ? "Editar perfil"
            : "Seguir";

        // ======================================
        // NOTIFICAÇÕES DO COLETOR
        // ======================================

        if (usuario.Tipo == MockUserService.TipoUsuario.Coletor &&
            ehPerfilProprio &&
            !CurrentSession.NotificacoesColetorVerificadas)
        {
            CurrentSession.NotificacoesColetorVerificadas = true;

            MostrarSolicitacoes();
        }
    }

    // ==========================================
    // BOTÃO DE AÇÃO DO PERFIL
    // ==========================================

    private async void OnAcaoPerfilClicked(
        object sender,
        EventArgs e)
    {
        var usuario = UsuarioExibido;

        if (usuario is null)
            return;

        bool ehPerfilProprio =
            CurrentSession.UsuarioLogado is not null &&
            CurrentSession.UsuarioLogado.Username.Equals(
                usuario.Username,
                StringComparison.OrdinalIgnoreCase);

        if (ehPerfilProprio)
        {
            await DisplayAlert(
                "Editar perfil",
                "A edição do perfil ainda será implementada.",
                "OK"
            );

            return;
        }

        await DisplayAlert(
            "Seguir",
            "A funcionalidade de seguir será implementada.",
            "OK"
        );
    }

    // ==========================================
    // NOVA SOLICITAÇÃO DE RECICLAGEM
    // ==========================================

    private async void OnNovaReciclagemTapped(
        object sender,
        TappedEventArgs e)
    {
        if (UsuarioExibido is null)
            return;

        if (CurrentSession.UsuarioLogado?.Tipo !=
            MockUserService.TipoUsuario.Reciclador)
        {
            await DisplayAlert(
                "Atenção",
                "Entre como reciclador para solicitar uma coleta.",
                "OK"
            );

            return;
        }

        var parametros = new Dictionary<string, object>
        {
            { "Coletor", UsuarioExibido }
        };

        await Shell.Current.GoToAsync(
            nameof(SolicitacaoReciclagemPage),
            parametros
        );
    }

    // ==========================================
    // MOSTRAR SOLICITAÇÕES RECEBIDAS
    // ==========================================

    private void MostrarSolicitacoes()
    {
        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is null)
            return;

        var solicitacoes = MockUserService.Solicitacoes
            .Where(s =>
                s.ColetorUsername.Equals(
                    usuario.Username,
                    StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.DataCriacao)
            .ToList();

        if (solicitacoes.Count == 0)
            return;

        SolicitacoesStack.Children.Clear();

        NotificacaoQuantidadeLabel.Text =
            solicitacoes.Count == 1
                ? "Você recebeu 1 solicitação."
                : $"Você recebeu {solicitacoes.Count} solicitações.";

        foreach (var solicitacao in solicitacoes)
        {
            SolicitacoesStack.Children.Add(
                CriarCardSolicitacao(solicitacao)
            );
        }

        NotificacaoOverlay.IsVisible = true;
    }

    // ==========================================
    // CRIAR CARD DA SOLICITAÇÃO
    // ==========================================

    private View CriarCardSolicitacao(
        SolicitacaoReciclagem solicitacao)
    {
        var conteudo = new VerticalStackLayout
        {
            Spacing = 8
        };

        // Dados do reciclador

        var cabecalho = new HorizontalStackLayout
        {
            Spacing = 10
        };

        cabecalho.Children.Add(new Image
        {
            Source = string.IsNullOrWhiteSpace(solicitacao.RecicladorImagem)
                ? null
                : solicitacao.RecicladorImagem,
            WidthRequest = 48,
            HeightRequest = 48,
            Aspect = Aspect.AspectFill
        });

        cabecalho.Children.Add(new Label
        {
            Text = solicitacao.RecicladorNome,
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Black,
            VerticalOptions = LayoutOptions.Center
        });

        conteudo.Children.Add(cabecalho);

        // Materiais

        conteudo.Children.Add(new Label
        {
            Text = "Materiais: " +
                   string.Join(", ", solicitacao.Materiais),
            TextColor = Colors.Black,
            FontSize = 13
        });

        // Peso

        conteudo.Children.Add(new Label
        {
            Text = "Peso estimado: " + solicitacao.PesoEstimado,
            TextColor = Colors.Black,
            FontSize = 13
        });

        // Volume

        conteudo.Children.Add(new Label
        {
            Text = "Volume:\n" +
                   string.Join("\n", solicitacao.Volume),
            TextColor = Colors.Black,
            FontSize = 13
        });

        // Estado do material

        conteudo.Children.Add(new Label
        {
            Text = "Estado do material: " +
                   solicitacao.EstadoMaterial,
            TextColor = Colors.Black,
            FontSize = 13
        });

        // Data

        conteudo.Children.Add(new Label
        {
            Text = solicitacao.DataCriacao.ToString("dd/MM/yyyy HH:mm"),
            TextColor = Colors.Gray,
            FontSize = 11
        });

        // Botões

        var botoes = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8
        };

        var cancelarButton = new Button
        {
            Text = "Cancelar",
            BackgroundColor = Color.FromArgb("#AAAAAA"),
            TextColor = Colors.White,
            CornerRadius = 10,
            FontSize = 12
        };

        cancelarButton.Clicked += async (s, e) =>
        {
            await DisplayAlert(
                "Cancelar solicitação",
                "A funcionalidade de cancelamento será implementada.",
                "OK"
            );
        };

        var aceitarButton = new Button
        {
            Text = "Aceitar",
            BackgroundColor = Color.FromArgb("#278B50"),
            TextColor = Colors.White,
            CornerRadius = 10,
            FontSize = 12
        };

        aceitarButton.Clicked += async (s, e) =>
        {
            await DisplayAlert(
                "Aceitar solicitação",
                "A confirmação e o aceite da reciclagem serão implementados futuramente.",
                "OK"
            );
        };

        botoes.Add(cancelarButton, 0, 0);
        botoes.Add(aceitarButton, 1, 0);

        conteudo.Children.Add(botoes);

        return new Border
        {
            BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#D0E8D7"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 12
            },
            Padding = 12,
            Content = conteudo
        };
    }

    // ==========================================
    // FECHAR NOTIFICAÇÕES
    // ==========================================

    private void OnFecharNotificacoesClicked(
        object sender,
        EventArgs e)
    {
        NotificacaoOverlay.IsVisible = false;
    }
}
