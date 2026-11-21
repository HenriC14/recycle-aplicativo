
using recycleAPP.Services;

namespace recycleAPP.Views.Controls;

public partial class BottomNavBar : ContentView
{
    private readonly IDispatcherTimer _timer;

    private bool _inscritoNoServico;

    public BottomNavBar()
    {
        InitializeComponent();

        // Timer responsável por atualizar a interface.
        _timer = Dispatcher.CreateTimer();

        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += OnTimerTick;

        // Acompanha quando o componente aparece ou desaparece.
        Loaded += OnLoaded;

        Unloaded += OnUnloaded;
    }

    // ==========================================
    // CARREGAMENTO DO COMPONENTE
    // ==========================================

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (!_inscritoNoServico)
        {
            ReciclagemEmAndamentoService.EstadoAlterado +=
                OnEstadoReciclagemAlterado;

            _inscritoNoServico = true;
        }

        AtualizarBarraReciclagem();
    }

    // ==========================================
    // DESCARREGAMENTO DO COMPONENTE
    // ==========================================

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _timer.Stop();

        if (_inscritoNoServico)
        {
            ReciclagemEmAndamentoService.EstadoAlterado -=
                OnEstadoReciclagemAlterado;

            _inscritoNoServico = false;
        }
    }

    // ==========================================
    // ALTERAÇÃO DO ESTADO DA RECICLAGEM
    // ==========================================

    private void OnEstadoReciclagemAlterado(
        object? sender,
        EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(
            AtualizarBarraReciclagem
        );
    }

    // ==========================================
    // ATUALIZAÇÃO DO CRONÔMETRO
    // ==========================================

    private void OnTimerTick(
        object? sender,
        EventArgs e)
    {
        AtualizarBarraReciclagem();
    }

    private void AtualizarBarraReciclagem()
    {
        string? username =
            CurrentSession.UsuarioLogado?.Username;

        bool ativa =
            ReciclagemEmAndamentoService.EstaAtivaPara(
                username
            );

        ReciclagemAndamentoBorder.IsVisible = ativa;

        if (!ativa)
        {
            _timer.Stop();
            return;
        }

        var tempo =
            ReciclagemEmAndamentoService.ObterTempoDecorrido();

        // Mostra minutos totais e segundos.
        CronometroLabel.Text =
            $"{(int)tempo.TotalMinutes:00}:{tempo.Seconds:00}";

        if (!_timer.IsRunning)
        {
            _timer.Start();
        }
    }

    // ==========================================
    // SETA DA RECICLAGEM
    // ==========================================

    private async void OnReciclagemAndamentoTapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.DisplayAlert(
            "Reciclagem em andamento",
            "A tela com os detalhes da reciclagem será implementada futuramente.",
            "OK"
        );
    }

    // ==========================================
    // NAVEGAÇÃO ORIGINAL
    // ==========================================

    private async void OnInicioTapped(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(Views.InicioPage)
        );
    }

    private async void OnNovaReciclagemTapped(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(Views.NovaReciclagemPage)
        );
    }

    private async void OnLojaTapped(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(Views.LojaPontosPage)
        );
    }
}
