using System.Windows;
using AtualizadorBasico.ViewModels;

namespace AtualizadorBasico;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}