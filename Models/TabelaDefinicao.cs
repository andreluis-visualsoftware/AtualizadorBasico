namespace AtualizadorBasico.Models;

public class TabelaDefinicao
{
    public required string Nome { get; set; }
    public required List<CampoDefinicao> Campos { get; set; }
}
