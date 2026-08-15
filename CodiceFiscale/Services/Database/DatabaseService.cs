using System.Text.Json;
using CodiceFiscale.Models;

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

            Comuni = JsonSerializer.Deserialize<List<Comune>>(json) ?? [];
        }

        public async Task<List<Comune>> CercaComuniAsync(string filtro)
        {
            await InitializeAsync();
            if (Comuni == null) return [];
            return [.. Comuni.Where(c => c.Nome != null && c.Nome.Contains(filtro, StringComparison.CurrentCultureIgnoreCase))];
        }
    }
}
