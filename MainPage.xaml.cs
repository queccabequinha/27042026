using System;
using System.Net;
using Microsoft.Maui.Controls;
using TempoAgr.Models;
using TempoAgr.Services;

namespace TempoAgr
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnBuscar_Clicked(object sender, EventArgs e)
        {
            try
            {
                string cidade = txt_cidade.Text?.Trim();

                if (string.IsNullOrEmpty(cidade))
                {
                    await DisplayAlert("Aviso", "Digite o nome da cidade.", "OK");
                    return;
                }

                Tempo? t = await DataService.GetPrevisao(cidade);

                if (t != null)
                {
                    lbl_res.Text = 
                    "Latitude: " + t.lat + "\n" +
                    "Longitude: " + t.lon + "\n" +
                    "Clima: " + t.main + "\n" +
                    "Descrição: " + t.description + "\n" +
                    "Mínima: " + t.temp_min + "°C\n" +
                    "Máxima: " + t.temp_max + "°C\n" +
                    "Vento: " + t.speed + " m/s\n" +
                    "Visibilidade: " + t.visibility + " m\n" +
                    "Nascer do Sol: " + t.sunrise + "\n" +
                    "Pôr do Sol: " + t.sunset;
                }
                else
                {
                    await DisplayAlert("Erro", "Cidade não encontrada.", "OK");
                }
            }
            catch (HttpRequestException)
            {
                await DisplayAlert("Sem conexão",
                    "Verifique sua internet e tente novamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}