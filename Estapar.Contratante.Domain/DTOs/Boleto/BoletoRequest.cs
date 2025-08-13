namespace Estapar.Contratante.Domain.DTOs;

public class BoletoRequest
{
    public BoletoRequest(string chave)
    {
        Chave = chave;
    }
    public string Chave { get; set; } = string.Empty;
}