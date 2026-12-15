using System.Net;
using System.Net.Http.Json;

namespace ConsumeAPI
{
    public static class Crud<T>
    {
        public static string EndPoint { get; set; }

        public static List<T> GetAll()
        {
            using (var api = new HttpClient())
            {
                return api.GetFromJsonAsync<List<T>>(EndPoint).GetAwaiter().GetResult();
            }
        }

        public static T GetById(string id)
        {
            using (var api = new HttpClient())
            {
                return api.GetFromJsonAsync<T>($"{EndPoint}/{id}").GetAwaiter().GetResult();
            }
        }

        public static T Post(T datos)
        {
            using (var api = new HttpClient())
            {
                var response = api.PostAsJsonAsync(EndPoint, datos).GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();
                return response.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();
            }
        }

        public static T Put(string id, T datos)
        {
            using (var api = new HttpClient())
            {
                var response = api.PutAsJsonAsync($"{EndPoint}/{id}", datos).GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();
                return response.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();
            }
        }

        public static void Delete( string id)
        {
            using (var api = new HttpClient())
            {
                var response = api.DeleteAsync($"{EndPoint}/{id}").GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();
            }
        }
    }
}
