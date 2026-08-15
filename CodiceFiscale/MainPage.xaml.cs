using CodiceFiscale.Models;
using CodiceFiscale.ViewModels;

namespace CodiceFiscale
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnComuneEntryUnfocused(object? sender, FocusEventArgs e)
        {
            // Un piccolo delay è necessario perché se l'utente clicca 
            // su un suggerimento, l'evento Unfocused scatta PRIMA del Tap.
            await Task.Delay(200);

            if (BindingContext is MainViewModel vm)
            {
                vm.IsSuggerimentiVisible = false;
            }
        }

        //private void OnComuneTapped(object? sender, SelectionChangedEventArgs e)
        //{
        //    // Il "sender" è la Grid su cui abbiamo fatto tap.
        //    // Il suo contesto dati (BindingContext) è esattamente il Comune cliccato!
        //    if (sender is Grid grid && grid.BindingContext is Models.Comune comuneSelezionato)
        //    {
        //        if (BindingContext is ViewModels.MainViewModel vm)
        //        {
        //            vm.SelezionaComuneCommand.Execute(comuneSelezionato);
        //        }
        //    }
        //}

        private void TapGestureRecognizer_Tapped(object? sender, TappedEventArgs e)
        {
            // Il "sender" è la Grid su cui abbiamo fatto tap.
            // Il suo contesto dati (BindingContext) è esattamente il Comune cliccato!
            if (sender is Grid grid && grid.BindingContext is Models.Comune comuneSelezionato)
            {
                if (BindingContext is ViewModels.MainViewModel vm)
                {
                    vm.SelezionaComuneCommand.Execute(comuneSelezionato);
                }
            }
        }
    }
}
