using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace HttpClientDemo
{
    internal class Program
    {
        private static async Task Main()
        {
            var services = new ServiceCollection();

            services.AddHttpClient<NetmentorService>(client =>
            {
                client.BaseAddress = new Uri("https://www.netmentor.es");
            });

            using var serviceProvider = services.BuildServiceProvider();

            var service = serviceProvider.GetRequiredService<NetmentorService>();

            for (int i = 0; i < 10; i++)
            {
                var status = await service.GetStatusAsync();
                Console.WriteLine(status);
            }
        }
    }

    public class NetmentorService
    {
        private readonly HttpClient _httpClient;

        public NetmentorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<System.Net.HttpStatusCode> GetStatusAsync()
        {
            using var response = await _httpClient.GetAsync("");
            return response.StatusCode;
        }
    }
}


