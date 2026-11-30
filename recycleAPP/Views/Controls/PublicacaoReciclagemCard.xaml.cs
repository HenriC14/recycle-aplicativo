
using recycleAPP.Models;

namespace recycleAPP.Views.Controls;

public partial class PublicacaoReciclagemCard : ContentView
{
    public static readonly BindableProperty PublicacaoProperty =
        BindableProperty.Create(
            nameof(Publicacao),
            typeof(PublicacaoReciclagem),
            typeof(PublicacaoReciclagemCard),
            defaultValue: null,
            propertyChanged: OnPublicacaoChanged
        );

    public PublicacaoReciclagem? Publicacao
    {
        get => (PublicacaoReciclagem?)GetValue(
            PublicacaoProperty);

        set => SetValue(
            PublicacaoProperty,
            value);
    }

    public PublicacaoReciclagemCard()
    {
        InitializeComponent();
    }

    private static void OnPublicacaoChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not PublicacaoReciclagemCard card)
            return;

        card.BindingContext = newValue;
    }
}
