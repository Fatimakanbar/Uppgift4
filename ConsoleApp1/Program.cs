using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");

        string url = "https://api.github.com/orgs/dotnet/repos";
        string json = await client.GetStringAsync(url);

        var repos = JsonSerializer.Deserialize<List<Repo>>(json);

        foreach (var repo in repos)
        {
            Console.WriteLine($"Name: {repo.Name}");

            Console.WriteLine($"Homepage: {repo.Homepage}");

             Console.WriteLine($"GitHub: {repo.HtmlUrl}");
            
            Console.WriteLine($"Description: {repo.Description}");

           
           
            Console.WriteLine($"Watchers: {repo.Watchers}");

            Console.WriteLine($"Last Push: {repo.PushedAt}");

            Console.WriteLine(new string('-', 40));
        }
    }
}

public class Repo
{
    [JsonPropertyName("name")]
    public string Name { get; set; }


    [JsonPropertyName("homepage")]
    public string Homepage { get; set; }


    [JsonPropertyName("description")]
    public string Description { get; set; }



    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; set; }





    [JsonPropertyName("watchers")]
    public int Watchers { get; set; }



    [JsonPropertyName("pushed_at")]
    public DateTime PushedAt { get; set; }
}
