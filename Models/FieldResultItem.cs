namespace AtualizadorBasico.Models;

public enum ResultStatus
{
    Criado,
    Erro,
    AvisoTabelaAusente
}

public class FieldResultItem
{
    public required string Tabela { get; set; }
    public required string Campo { get; set; }
    public required ResultStatus Status { get; set; }
    public required string Mensagem { get; set; }
}
