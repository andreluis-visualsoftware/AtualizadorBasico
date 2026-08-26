using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using AtualizadorBasico.Models;
using AtualizadorBasico.Services;

namespace AtualizadorBasico.ViewModels;

public class MainViewModel : ViewModelBase
{
    private string _pastaSelecionada = @"C:\programacao\MyCommerce";
    private string _senha = "vssql";
    private int _progressoAtual;
    private int _progressoMaximo;
    private string _statusTexto = "Pronto para iniciar";
    private string _mensagemErro = "";
    private bool _isBusy;

    public string PastaSelecionada
    {
        get => _pastaSelecionada;
        set => SetProperty(ref _pastaSelecionada, value);
    }

    public string Senha
    {
        get => _senha;
        set => SetProperty(ref _senha, value);
    }

    public int ProgressoAtual
    {
        get => _progressoAtual;
        set => SetProperty(ref _progressoAtual, value);
    }

    public int ProgressoMaximo
    {
        get => _progressoMaximo;
        set => SetProperty(ref _progressoMaximo, value);
    }

    public string StatusTexto
    {
        get => _statusTexto;
        set => SetProperty(ref _statusTexto, value);
    }

    public string MensagemErro
    {
        get => _mensagemErro;
        set => SetProperty(ref _mensagemErro, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public ObservableCollection<FieldResultItem> Resultados { get; } = new();

    public ICommand SelecionarPastaCommand { get; }
    public ICommand IniciarCommand { get; }

    public MainViewModel()
    {
        SelecionarPastaCommand = new RelayCommand(_ => SelecionarPasta(), _ => !IsBusy);
        IniciarCommand = new AsyncRelayCommand(_ => IniciarAtualizacao(), _ => !IsBusy && !string.IsNullOrEmpty(PastaSelecionada));
    }

    private void SelecionarPasta()
    {
        var pasta = FolderPickerHelper.SelectFolder("Selecione a pasta de instalação do MyCommerce");
        if (!string.IsNullOrEmpty(pasta))
        {
            PastaSelecionada = pasta;
            MensagemErro = "";
            Resultados.Clear();
        }
    }

    private async Task IniciarAtualizacao()
    {
        MensagemErro = "";
        Resultados.Clear();
        IsBusy = true;
        ProgressoAtual = 0;
        ProgressoMaximo = 0;

        try
        {
            StatusTexto = "Validando pasta...";
            if (string.IsNullOrEmpty(PastaSelecionada) || !Directory.Exists(PastaSelecionada))
                throw new DirectoryNotFoundException("Pasta selecionada não é válida");

            StatusTexto = "Conectando ao banco de dados...";
            var orchestrator = new UpdateOrchestrator();
            var progress = new Progress<UpdateProgress>(OnProgressChanged);
            await orchestrator.ExecutarAsync(PastaSelecionada, Senha, progress);

            StatusTexto = "Atualização concluída com sucesso!";
        }
        catch (FileNotFoundException ex)
        {
            MensagemErro = ex.Message;
            StatusTexto = "Erro: arquivo não encontrado";
        }
        catch (InvalidOperationException ex)
        {
            MensagemErro = ex.Message;
            StatusTexto = "Erro: operação inválida";
        }
        catch (MySqlConnector.MySqlException ex)
        {
            MensagemErro = $"Erro de conexão ao banco de dados: {ex.Message}";
            StatusTexto = "Erro ao conectar";
        }
        catch (Exception ex)
        {
            MensagemErro = $"Erro: {ex.Message}";
            StatusTexto = "Erro durante execução";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnProgressChanged(UpdateProgress progress)
    {
        ProgressoMaximo = progress.Total;
        ProgressoAtual = progress.Atual;

        if (progress.Item != null)
        {
            Resultados.Add(progress.Item);

            var statusMsg = progress.Item.Status switch
            {
                ResultStatus.Criado => $"Campo '{progress.Item.Campo}' criado na tabela '{progress.Item.Tabela}'",
                ResultStatus.AvisoTabelaAusente => $"Tabela '{progress.Item.Tabela}' ausente no banco",
                ResultStatus.Erro => $"Erro ao criar campo '{progress.Item.Campo}' em '{progress.Item.Tabela}'",
                _ => ""
            };

            StatusTexto = statusMsg;
        }
    }
}
