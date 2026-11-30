
using System.Globalization;
using System.Text.Json;

namespace recycleAPP.Views.Controls;

public partial class MapaLeafletView : ContentView
{
    // ==========================================
    // PROPRIEDADES RECEBIDAS DO COLETOR
    // ==========================================

    public static readonly BindableProperty LatitudeProperty =
        BindableProperty.Create(
            nameof(Latitude),
            typeof(double),
            typeof(MapaLeafletView),
            0.0,
            propertyChanged: OnLocalizacaoChanged);

    public static readonly BindableProperty LongitudeProperty =
        BindableProperty.Create(
            nameof(Longitude),
            typeof(double),
            typeof(MapaLeafletView),
            0.0,
            propertyChanged: OnLocalizacaoChanged);

    public static readonly BindableProperty MarkerTitleProperty =
        BindableProperty.Create(
            nameof(MarkerTitle),
            typeof(string),
            typeof(MapaLeafletView),
            "Ponto de coleta",
            propertyChanged: OnLocalizacaoChanged);

    public double Latitude
    {
        get => (double)GetValue(LatitudeProperty);
        set => SetValue(LatitudeProperty, value);
    }

    public double Longitude
    {
        get => (double)GetValue(LongitudeProperty);
        set => SetValue(LongitudeProperty, value);
    }

    public string MarkerTitle
    {
        get => (string)GetValue(MarkerTitleProperty);
        set => SetValue(MarkerTitleProperty, value);
    }

    // ==========================================
    // CONSTRUTOR
    // ==========================================

    public MapaLeafletView()
    {
        InitializeComponent();

        InicializarMapa();
    }

    // ==========================================
    // DETECTAR ALTERAÇÃO NAS COORDENADAS
    // ==========================================

    private static void OnLocalizacaoChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is MapaLeafletView controle &&
            controle.MapaWebView != null)
        {
            controle.InicializarMapa();
        }
    }

    // ==========================================
    // INICIALIZAR MAPA
    // ==========================================

    private void InicializarMapa()
    {
        MapaWebView.Source = new HtmlWebViewSource
        {
            Html = ObterHtmlMapa()
        };
    }

    // ==========================================
    // HTML DO MAPA
    // ==========================================

    private string ObterHtmlMapa()
    {
        string latitude = Latitude.ToString(
            CultureInfo.InvariantCulture);

        string longitude = Longitude.ToString(
            CultureInfo.InvariantCulture);

        string titulo = JsonSerializer.Serialize(MarkerTitle);

        string html = """
        <!DOCTYPE html>
        <html lang="pt-BR">

        <head>

            <meta charset="UTF-8">

            <meta name="viewport"
                  content="width=device-width,
                           initial-scale=1.0,
                           maximum-scale=1.0,
                           user-scalable=no">

            <title>Mapa RecycleApp</title>

            <link
                rel="stylesheet"
                href="https://unpkg.com/maplibre-gl@6.19.0/dist/maplibre-gl.css"/>

            <style>

                html,
                body,
                #mapa {

                    width: 100%;
                    height: 100%;

                    margin: 0;
                    padding: 0;

                    overflow: hidden;

                }

                body {
                    background-color: #D9D9D9;
                }

                #mensagem {

                    position: absolute;
                    top: 50%;
                    left: 50%;

                    transform: translate(-50%, -50%);

                    font-family: Arial, sans-serif;
                    font-size: 14px;

                    color: #333;
                    text-align: center;

                    z-index: 1;

                }

            </style>

        </head>

        <body>

            <div id="mapa"></div>

            <div id="mensagem">
                Carregando mapa...
            </div>

            <script type="module">

                import * as maplibregl from
                    'https://unpkg.com/maplibre-gl@6.19.0/dist/maplibre-gl.mjs';

                try {

                    // ==================================
                    // DADOS RECEBIDOS DO C#
                    // ==================================

                    const latitude = __LATITUDE__;
                    const longitude = __LONGITUDE__;
                    const titulo = __TITULO__;

                    const possuiCoordenadas =
                        latitude !== 0 || longitude !== 0;

                    // ==================================
                    // CONFIGURAÇÃO INICIAL
                    // ==================================

                    const mapa = new maplibregl.Map({

                        container: 'mapa',

                        style: 'https://tiles.openfreemap.org/styles/liberty',

                        center: possuiCoordenadas
                            ? [longitude, latitude]
                            : [0, 20],

                        zoom: possuiCoordenadas
                            ? 15
                            : 1.5,

                        minZoom: 1,
                        maxZoom: 19,

                        attributionControl: true

                    });

                    // ==================================
                    // CONTROLES DE ZOOM
                    // ==================================

                    mapa.addControl(
                        new maplibregl.NavigationControl(),
                        'top-right'
                    );

                    // ==================================
                    // MARCADOR DO PONTO DE COLETA
                    // ==================================

                    if (possuiCoordenadas) {

                        const marcador = new maplibregl.Marker({
                            color: '#35B95B'
                        })
                        .setLngLat([longitude, latitude])
                        .addTo(mapa);

                        marcador.setPopup(
                            new maplibregl.Popup({
                                offset: 25
                            }).setText(titulo)
                        );

                    }

                    // ==================================
                    // MAPA CARREGADO
                    // ==================================

                    mapa.on('load', function() {

                        document.getElementById('mensagem').style.display = 'none';

                        mapa.resize();

                    });

                    // ==================================
                    // TRATAR ERROS
                    // ==================================

                    mapa.on('error', function(erro) {

                        console.error('Erro no mapa:', erro);

                    });

                    // ==================================
                    // AJUSTAR TAMANHO
                    // ==================================

                    window.addEventListener('resize', function() {

                        mapa.resize();

                    });

                    setTimeout(function() {

                        mapa.resize();

                    }, 500);

                }
                catch (erro) {

                    console.error('Erro ao inicializar o mapa:', erro);

                    document.getElementById('mensagem').innerText =
                        'Não foi possível carregar o mapa. Verifique sua conexão.';

                }

            </script>

        </body>

        </html>
        """;

        return html
            .Replace("__LATITUDE__", latitude)
            .Replace("__LONGITUDE__", longitude)
            .Replace("__TITULO__", titulo);
    }
}
