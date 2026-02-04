using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MCPWeatherClient
{
	internal class Program
	{
		public static async Task Main(string[] args)
		{
			Console.WriteLine("Enter city name:");
			var city = Console.ReadLine();
			var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
			{
				Name = "WeatherServer",
				Command = "dotnet",
				Arguments = new[] { "run", "--project", "MCPWeatherServer" }
			});

			var client = await McpClient.CreateAsync(clientTransport);
			var result = await client.CallToolAsync(
				"GetWeather",
				new Dictionary<string, object?>() { ["city"] = city },
				cancellationToken: default
			);

			var weather = result.Content.OfType<TextContentBlock>().FirstOrDefault()?.Text;
			Console.WriteLine(weather ?? "No weather info returned.");
		}
	}
}
