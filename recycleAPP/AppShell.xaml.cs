using recycleAPP.Views;
using recycleAPP.Views.Controls;


namespace recycleAPP
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // ==========================================
            // ROTAS DO APLICATIVO
            // ==========================================

            Routing.RegisterRoute(nameof(CadastroPage), typeof(CadastroPage));
            Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));
            Routing.RegisterRoute(nameof(SelecionarTipoPage), typeof(SelecionarTipoPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(CadastroColetorPage), typeof(CadastroColetorPage));
            Routing.RegisterRoute(nameof(LoginColetorPage), typeof(LoginColetorPage));
            Routing.RegisterRoute(nameof(PerfilColetorPage), typeof(PerfilColetorPage));
            Routing.RegisterRoute(nameof(PerfilRecicladorPage), typeof(PerfilRecicladorPage));
            Routing.RegisterRoute(nameof(LojaPontosPage), typeof(LojaPontosPage));
            Routing.RegisterRoute(nameof(DetalhesProdutoPage), typeof(DetalhesProdutoPage));
            Routing.RegisterRoute(nameof(InicioPage), typeof(InicioPage));
            Routing.RegisterRoute(nameof(NovaReciclagemPage), typeof(NovaReciclagemPage));
            Routing.RegisterRoute(nameof(SolicitacaoReciclagemPage), typeof(SolicitacaoReciclagemPage));
            Routing.RegisterRoute(nameof(HistoricoPontosPage), typeof(HistoricoPontosPage)
);

            // ==========================================
            // SOBREPOSIÇÃO GLOBAL DA RECICLAGEM
            // ==========================================

            Navigated += OnShellNavigated;

            Loaded += (sender, args) =>
            {
                AdicionarOverlayNaPaginaAtual();
            };
        }

        // ==========================================
        // QUANDO O USUÁRIO NAVEGA ENTRE PÁGINAS
        // ==========================================

        private void OnShellNavigated(
            object? sender,
            ShellNavigatedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(
                AdicionarOverlayNaPaginaAtual
            );
        }

        // ==========================================
        // ADICIONAR A CAIXA SOBRE A PÁGINA
        // ==========================================

        private void AdicionarOverlayNaPaginaAtual()
        {
            if (CurrentPage is not ContentPage pagina)
                return;

            if (pagina.Content is null)
                return;

            // Evita adicionar a caixa duas vezes
            // na mesma página.
            if (pagina.Content is Grid gradeExistente &&
                gradeExistente.Children
                    .OfType<ReciclagemAguardandoOverlay>()
                    .Any())
            {
                return;
            }

            // Guarda o conteúdo original da página.
            var conteudoOriginal = pagina.Content;

            // Retira temporariamente o conteúdo.
            pagina.Content = null;

            // Cria uma camada que permite colocar
            // o conteúdo original e a caixa juntos.
            var camada = new Grid();

            // Conteúdo original.
            camada.Children.Add(conteudoOriginal);

            // Nova caixa de espera.
            var overlay = new ReciclagemAguardandoOverlay
            {
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                ZIndex = 1000
            };

            // Adiciona a caixa acima de tudo.
            camada.Children.Add(overlay);

            // Devolve a estrutura para a página.
            pagina.Content = camada;
        }
    }
}