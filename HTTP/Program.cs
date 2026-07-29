using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;

namespace HTTP
{
    public record Res(int userId,int id , string title,bool completed);
    class HTTP
    {
        async static Task Main(string[] args){
        using(var client = new HttpClient()){
            var response = await client.GetFromJsonAsync<Res>("https://jsonplaceholder.typicode.com/todos/2");
            string jsonString = JsonSerializer.Serialize(response);
            // var responsePost = await client.PostAsJsonAsync("https://jsonplaceholder.typicode.com/todos");
            Console.WriteLine(jsonString);
        }
    }
    }

}