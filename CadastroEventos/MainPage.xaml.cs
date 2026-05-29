using CadastroEventos.Models;

namespace CadastroEventos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Evento ev = new Evento
            {
                NomeEvento = txt_nome.Text,
                DataInicio = dt_inicio.Date ?? DateTime.Now,
                DataFim = dt_fim.Date ?? DateTime.Now,
                NumeroParticipantes = Convert.ToInt32(txt_participantes.Text),
                LocalEvento = txt_local.Text,
                CustoPorParticipante = Convert.ToDouble(txt_custo.Text)
            };

            await Navigation.PushAsync(new ResumoEvento
            {
                BindingContext = ev
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}