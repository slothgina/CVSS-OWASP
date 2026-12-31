using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SlothSecDesktopApp.Views;

namespace SlothSecDesktopApp.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    public ICommand ShowAbuseCheckerCommand { get; }
    public ICommand ShowCvssCommand { get; }
    public ICommand ShowOwaspCommand { get; }
    public ICommand ShowTrainingCommand { get; }

    private object _currentView;
    public object CurrentView
    {
        get => _currentView;
        set { _currentView = value; OnPropertyChanged(); }
    }

    public MainWindowViewModel()
    {
        ShowAbuseCheckerCommand = new RelayCommand(_ => CurrentView = new AbuseCheckView());
        ShowCvssCommand = new RelayCommand(_ => CurrentView = new CvssCalculatorView());
        ShowOwaspCommand = new RelayCommand(_ => CurrentView = new OwaspRiskView());
        ShowTrainingCommand = new RelayCommand(_ => CurrentView = new TrainingView());


        _currentView = new AbuseCheckView();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
