using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private const string ApiKey = "3b756a46b60227b65c88408ff2911b39";

        public async Task<WeatherModel?> GetWeatherAsync(string city)
        {
            try
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={ApiKey}&units=metric";
                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);

                var weather = new WeatherModel
                {
                    City = city,
                    Temperature = json.RootElement.GetProperty("main").GetProperty("temp").GetDouble(),
                    Description = json.RootElement.GetProperty("weather")[0].GetProperty("description").GetString(),
                    Icon = json.RootElement.GetProperty("weather")[0].GetProperty("icon").GetString()
                };

                return weather;
            }
            catch
            {
                return null; // Hantera fel senare i ViewModel
            }
        }
    }
}
