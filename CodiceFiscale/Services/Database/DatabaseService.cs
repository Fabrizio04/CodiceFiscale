using System.Text.Json;
using CodiceFiscale.Models;
using System.Text.Json.Serialization;

namespace CodiceFiscale.Services.Database
{
    public class DatabaseService : IDatabaseService
    {
        public List<Comune>? Comuni { get; set; }

        public async Task InitializeAsync()
        {
            if (Comuni != null) return;

            using var stream = await FileSystem.OpenAppPackageFileAsync("comuni.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            //Comuni = JsonSerializer.Deserialize<List<Comune>>(json) ?? [];
            Comuni = JsonSerializer.Deserialize(json, AppJsonContext.Default.ListComune) ?? [];
        }

        public async Task<List<Comune>> CercaComuniAsync(string filtro)
        {
            await InitializeAsync();
            if (Comuni == null) return [];
            return [.. Comuni.Where(c => c.Nome != null && c.Nome.Contains(filtro, StringComparison.CurrentCultureIgnoreCase))];
        }
    }

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(List<Comune>))]
    public partial class AppJsonContext : JsonSerializerContext {}
}
