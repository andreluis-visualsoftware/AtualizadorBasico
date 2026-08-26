namespace AtualizadorBasico.Models;

public class CampoDefinicao
{
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required bool Nullable { get; set; }
    public required string Key { get; set; }
    public required string Default { get; set; }
    public required string Extra { get; set; }
}
