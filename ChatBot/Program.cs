using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

class Program
{
    private static List<Dictionary<string, string>> chatHistory = new List<Dictionary<string, string>>();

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

            chatHistory.Add(new Dictionary<string, string> { { "role", "user" }, { "content", userInput ?? "" } });
            
            var content = new StringContent
              (JsonSerializer.Serialize(new
              {
                  model = "phi3",
                  stream = false, 
                  messages = chatHistory 
              }),
              Encoding.UTF8, "application/json");

            Console.WriteLine("sending");

            var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:11434/api/chat")
            {
                Content = content
            };
            var responseStream = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            using var stream = await responseStream.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            Console.Write("\nAssistant: ");

            var fullResponse = "";

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var json = JsonNode.Parse(line);
                    var part = json?["message"]?["content"]?.ToString();
                    if (part != null)
                    {
                        Console.Write(part);
                        fullResponse += part;
                    }
                }
                catch
                {
                    Console.WriteLine("Something went wrong");
                }
            }
            Console.WriteLine("\n");

            // Add assistant's response to history
            chatHistory.Add(new Dictionary<string, string> { { "role", "assistant" }, { "content", fullResponse } });


        }

    }
}
