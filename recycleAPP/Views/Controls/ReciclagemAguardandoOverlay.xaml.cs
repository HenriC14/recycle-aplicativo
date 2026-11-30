
using recycleAPP.Services;
using recycleAPP.Services;

namespace recycleAPP.Views.Controls;

public partial class ReciclagemAguardandoOverlay : ContentView
{
    private CancellationTokenSource? _animacaoCts;

    private bool _inscritoNoServico;

    private const double OPACIDADE_CINZA = 0.78;

    // ==========================================
    // CONSTRUTOR
    // ==========================================

    public ReciclagemAguardandoOverlay()
    {
        InitializeComponent();

        Loaded += OnLoaded;

        Unloaded += OnUnloaded;
    }

    // ==========================================
    // CARREGAMENTO
    // ==========================================

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (!_inscritoNoServico)
        {
            ReciclagemEmAndamentoService.EstadoAlterado +=
                OnEstadoReciclagemAlterado;

            _inscritoNoServico = true;
        }

        AtualizarVisibilidade();
    }

    // ==========================================
    // DESCARREGAMENTO
    // ==========================================

    private void OnUnloaded(object? sender, EventArgs e)
    {
        if (_inscritoNoServico)
        {
            ReciclagemEmAndamentoService.EstadoAlterado -=
                OnEstadoReciclagemAlterado;

            _inscritoNoServico = false;
        }

        PararAnimacao();
    }

    // ==========================================
    // ALTERAÇÃO DO ESTADO DA RECICLAGEM
    // ==========================================

    private void OnEstadoReciclagemAlterado(
        object? sender,
        EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(
            AtualizarVisibilidade
        );
    }

    // ==========================================
    // VERIFICAR SE A CAIXA DEVE APARECER
    // ==========================================

    private void AtualizarVisibilidade()
    {
        var usuario = CurrentSession.UsuarioLogado;

        bool deveMostrar =
            usuario is not null && usuario.Tipo == MockUserService.TipoUsuario.Reciclador &&
            ReciclagemEmAndamentoService.EstaAtivaPara(
                usuario.Username
            );

        IsVisible = deveMostrar;

        if (deveMostrar)
        {
            IniciarAnimacao();
        }
        else
        {
            PararAnimacao();
        }
    }

    // ==========================================
    // OBTER CAMADAS CINZAS DOS SÍMBOLOS
    // ==========================================

    private Border[] ObterSimbolos()
    {
        return new Border[]
        {
            FiltroPlastico,
            FiltroMetal,
            FiltroVidro,
            FiltroPapel
        };
    }

    // ==========================================
    // INICIAR ANIMAÇÃO
    // ==========================================

    private void IniciarAnimacao()
    {
        if (_animacaoCts is not null)
            return;

        var fonte = new CancellationTokenSource();

        _animacaoCts = fonte;

        _ = ExecutarAnimacaoAsync(fonte);
    }

    // ==========================================
    // ANIMAÇÃO PROGRESSIVA
    // ==========================================

    private async Task ExecutarAnimacaoAsync(
        CancellationTokenSource fonte)
    {
        var token = fonte.Token;

        var simbolos = ObterSimbolos();

        try
        {
            while (!token.IsCancellationRequested)
            {
                // 1. TODOS COMEÇAM CINZA

                foreach (var simbolo in simbolos)
                {
                    simbolo.CancelAnimations();

                    simbolo.Opacity = OPACIDADE_CINZA;
                }

                // 2. ACENDER UM DE CADA VEZ
                // Os anteriores permanecem acesos.

                foreach (var simbolo in simbolos)
                {
                    token.ThrowIfCancellationRequested();

                    await simbolo.FadeTo(
                        0,
                        300,
                        Easing.CubicInOut
                    );

                    await Task.Delay(180, token);
                }

                // 3. TODOS PERMANECEM ACESOS

                await Task.Delay(350, token);

                // 4. TODOS APAGAM SIMULTANEAMENTE

                await Task.WhenAll(
                    simbolos.Select(simbolo =>
                        simbolo.FadeTo(
                            OPACIDADE_CINZA,
                            300,
                            Easing.CubicInOut
                        )
                    )
                );

                // 5. PAUSA ANTES DE RECOMEÇAR

                await Task.Delay(250, token);
            }
        }
        catch (OperationCanceledException)
        {
            // A animação foi interrompida.
        }
        finally
        {
            if (ReferenceEquals(_animacaoCts, fonte))
            {
                _animacaoCts = null;
            }

            fonte.Dispose();
        }
    }

    // ==========================================
    // PARAR ANIMAÇÃO
    // ==========================================

    private void PararAnimacao()
    {
        if (_animacaoCts is not null)
        {
            _animacaoCts.Cancel();

            _animacaoCts = null;
        }

        foreach (var simbolo in ObterSimbolos())
        {
            simbolo.CancelAnimations();

            simbolo.Opacity = OPACIDADE_CINZA;
        }
    }

    // ==========================================
    // CANCELAR RECICLAGEM
    // ==========================================

    private async void OnCancelarClicked(
        object sender,
        EventArgs e)
    {
        var usuario = CurrentSession.UsuarioLogado;

        if (usuario is null)
            return;

        if (!ReciclagemEmAndamentoService.EstaAtivaPara(
            usuario.Username))
        {
            return;
        }

        // CONFIRMAR CANCELAMENTO

        bool desejaCancelar =
            await Shell.Current.DisplayAlert(
                "Cancelar reciclagem",
                "Tem certeza de que deseja cancelar esta reciclagem?",
                "Sim, cancelar",
                "Voltar"
            );

        if (!desejaCancelar)
            return;

        // REMOVER SOLICITAÇÃO PENDENTE DO MOCK

        var solicitacao =
            MockUserService.Solicitacoes.LastOrDefault(
                s => string.Equals(
                    s.RecicladorUsername,
                    usuario.Username,
                    StringComparison.OrdinalIgnoreCase
                )
            );

        if (solicitacao is not null)
        {
            MockUserService.Solicitacoes.Remove(
                solicitacao
            );
        }

        // CANCELAR RECICLAGEM

        bool cancelada =
            ReciclagemEmAndamentoService.Cancelar(
                usuario.Username
            );

        if (!cancelada)
            return;

        await Shell.Current.DisplayAlert(
            "Reciclagem cancelada",
            "Sua solicitação de reciclagem foi cancelada.",
            "OK"
        );
    }
}
