using System.Text.Json;

// Create a new HttpClient
HttpClient client = new HttpClient();

Console.WriteLine("Getting Pokemon data...");

// Make the API call
string url = "https://pokeapi.co/api/v2/pokemon";
HttpResponseMessage response = await client.GetAsync(url);

// Get the JSON string from the response
string json = await response.Content.ReadAsStringAsync();

// Parse the JSON
JsonDocument doc = JsonDocument.Parse(json);
JsonElement root = doc.RootElement;

// Get the results array
JsonElement results = root.GetProperty("results");

// Loop through each Pokemon
Console.WriteLine("\nPokemon List:");
int i = 1;
foreach (JsonElement pokemon in results.EnumerateArray())
{
    // Get the name
    string pokemonName = pokemon.GetProperty("name").GetString() ?? "Unknown";

    // Print it
    Console.WriteLine(i + ". " + pokemonName);
    i++;
}

