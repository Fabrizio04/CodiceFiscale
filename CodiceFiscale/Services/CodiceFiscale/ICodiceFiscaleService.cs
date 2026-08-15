namespace CodiceFiscale.Services.CodiceFiscale
{
    public interface ICodiceFiscaleService
    {
        string Calcola(string nome, string cognome, DateTime data, bool isMaschio, string codiceComune);
    }
}
