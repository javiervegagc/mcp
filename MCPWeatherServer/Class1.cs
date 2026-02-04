using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using ModelContextProtocol.Protocol;
using System.Text.Json;

[McpServerToolType]
public static class WeatherTool
{
	[McpServerTool, Description("Returns weather info for a city.")]
	public static Dictionary<string, object> GetWeather([Description("City name")] string city)
	{
		var rnd = new Random(city.GetHashCode());
		var temperature = rnd.Next(-5, 40);
		var conditions = new[] { "Sunny", "Cloudy", "Rainy", "Windy", "Snowy" };
		var condition = conditions[rnd.Next(conditions.Length)];
		return new Dictionary<string, object>
		{
			{ "city", city },
			{ "temperature", temperature },
			{ "condition", condition },
			{ "timestamp", DateTime.UtcNow }
		};
	}
}


public class Program
{
    public static async Task Main(string[] args)
    {
        var options = new McpServerOptions
        {
            ServerInfo = new Implementation { Name = "WeatherServer", Version = "1.0.0" },
            Handlers = new McpServerHandlers
            {
                ListToolsHandler = (request, cancellationToken) =>
                    ValueTask.FromResult(new ListToolsResult
                    {
                        Tools = new[]
                        {
                            new Tool
                            {
                                Name = "GetWeather",
                                Description = "Returns weather info for a city.",
                                InputSchema = JsonSerializer.Deserialize<JsonElement>(
                                    @"{
                                        ""type"": ""object"",
                                        ""properties"": { ""city"": { ""type"": ""string"" } },
                                        ""required"": [""city""]
                                    }")
                            }
                        }
                    }),
                CallToolHandler = (request, cancellationToken) =>
                {
                    if (request.Params?.Name == "GetWeather" &&
                        request.Params.Arguments?.TryGetValue("city", out var cityObj) == true)
                    {
                        string city = cityObj is JsonElement je && je.ValueKind == JsonValueKind.String ? je.GetString() ?? "" : cityObj.ToString();
                        var rnd = new Random(city.GetHashCode());
                        var temperature = rnd.Next(-5, 40);
                        var conditions = new[] { "Sunny", "Cloudy", "Rainy", "Windy", "Snowy" };
                        var condition = conditions[rnd.Next(conditions.Length)];
                        var result = $"Weather for {city}: {temperature}°C, {condition} (UTC: {DateTime.UtcNow})";
                        return ValueTask.FromResult(new CallToolResult
                        {
                            Content = new[] { new TextContentBlock { Text = result } }
                        });
                    }
                    throw new Exception("Unknown tool or missing parameters");
                }
            }
        };

        await using var server = McpServer.Create(new StdioServerTransport("WeatherServer"), options, null, null);
        await server.RunAsync();
    }
}
