namespace AtualizadorBasico.Services;

public class ServidorConfig
{
    public required string Host { get; set; }
    public required int Porta { get; set; }
    public required string Usuario { get; set; }
    public required string Database { get; set; }
}
