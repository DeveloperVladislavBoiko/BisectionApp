using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BisectionApp.Models;
using BisectionApp.Services;

namespace BisectionApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly Database _db = new();
    private double _a;
    private double _b = 2;
    private double _epsilon = 0.0001;
    private string _result = "";

    public double A { get => _a; set { _a = value; OnPropertyChanged(); } }
    public double B { get => _b; set { _b = value; OnPropertyChanged(); } }
    public double Epsilon { get => _epsilon; set { _epsilon = value; OnPropertyChanged(); } }
    public string Result { get => _result; set { _result = value; OnPropertyChanged(); } }

    public ObservableCollection<Calculation> History { get; } = new();

    public RelayCommand SolveCommand { get; }

    public MainViewModel()
    {
        SolveCommand = new RelayCommand(Solve);
        LoadHistory();
    }

    private void Solve()
    {
        try
        {
            double root = EquationSolver.Bisection(A, B, Epsilon);
            Result = $"Корень: {root:F6}";
            var c = new Calculation { A = A, B = B, Epsilon = Epsilon, Root = root, Date = DateTime.Now };
            _db.Save(c);
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadHistory()
    {
        History.Clear();
        foreach (var c in _db.GetAll()) History.Add(c);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
