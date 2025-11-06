using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var http = new HttpClient();
        Console.WriteLine("Type 'exit' to quit.\n");
        while (true)
        {
            Console.WriteLine("You: ");
            var userInput = Console.ReadLine();

            if (string.Equals(userInput , "exit" , StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            //generate a request
            var content = new StringContent
                (JsonSerializer.Serialize(new
                {
                    model = "phi3",
                    prompt = userInput
                }),
                Encoding.UTF8, "application/json");
            Console.WriteLine("sending");
            var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:11434/api/generate")
            {
                Content = content
            };
            var responseStream = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            using var stream = await responseStream.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);
            Console.Write("\nAssistant: ");
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var json = JsonNode.Parse(line);
                    var part = json?["response"]?.ToString();
                    if (part != null)
                        Console.Write(part);
                }
                catch
                {
                    // ignore malformed chunks
                }
            }
            Console.WriteLine("\n");


        }

    }
}
