using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appWeather
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
           private const string API_KEY = "a60eb7317b54ba04e2d8ef2df8cb3f42";
        private async void btnxem_Click(object sender, EventArgs e)
        {
            string city = txtttp.Text.Trim();
            if (string.IsNullOrEmpty(city)) 
            {
                MessageBox.Show("Vui lòng nhập tên thành phố.");
                return;
            }

            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={API_KEY}&units=metric&lang=vi";

            try
            {
                string result = await GetWeatherDataAsync(url);
                DisplayWeather(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async Task<string> GetWeatherDataAsync(string url)
         {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage res = await client.GetAsync(url);
                res.EnsureSuccessStatusCode();
                return await res.Content.ReadAsStringAsync();
            }
        }

        private void DisplayWeather(string json)
        {
            JObject data = JObject.Parse(json);

            string cityName = data["name"].ToString();
            string temp = data["main"]["temp"].ToString();
            string desc = data["weather"][0]["description"].ToString();
            string humidity = data["main"]["humidity"].ToString();
            string windSpeed = data["wind"]["speed"].ToString();

            txttp.Text = cityName;
            txtnd.Text = $"{temp} °C";
            txtmt.Text = desc;
            txtda.Text = $"{humidity}%";
            txtg.Text = $"{windSpeed} m/s";
        }
    }
}
