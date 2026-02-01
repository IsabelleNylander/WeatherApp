using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Models;
using WeatherApp.Services;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.ComponentModel;       
using System.Runtime.CompilerServices;

namespace WeatherApp.ViewModels
{
    public class WeatherViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _weatherService = new WeatherService();
        private WeatherModel? _currentWeather;
        private string _city = "Stockholm";
        private string _errorMessage = "";

        public WeatherModel? CurrentWeather
        {
            get => _currentWeather;
            set { _currentWeather = value; OnPropertyChanged(); }
        }

        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand FetchWeatherCommand => new Command(async () =>
        {
            var weather = await _weatherService.GetWeatherAsync(City);
            if (weather != null)
            {
                CurrentWeather = weather;
                ErrorMessage = "";
            }
            else
            {
                ErrorMessage = "Kunde inte hämta väder.";
            }
        });

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
