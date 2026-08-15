using CodiceFiscale.Models;

namespace CodiceFiscale.Services.Database
{
    public interface IDatabaseService
    {
        List<Comune>? Comuni { get; set; }
        Task InitializeAsync();
        Task<List<Comune>> CercaComuniAsync(string filtro);
    }
}
