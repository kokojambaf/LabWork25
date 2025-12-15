using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using LabWork25.Data;
using LabWork25.Services;
using Microsoft.EntityFrameworkCore;

namespace LabWork25;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly ScheduleExportService _scheduleExportService = new();

    private DateTime _selectedDate = DateTime.Today;
    private string _selectedCinema = string.Empty;

    public ObservableCollection<string> Cinemas { get; } = new();

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (value != _selectedDate)
            {
                _selectedDate = value;
                OnPropertyChanged();
            }
        }
    }

    public string SelectedCinema
    {
        get => _selectedCinema;
        set
        {
            if (value != _selectedCinema)
            {
                _selectedCinema = value;
                OnPropertyChanged();
            }
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        Loaded += async (_, _) => await LoadCinemasAsync();
    }

    private async Task LoadCinemasAsync()
    {
        try
        {
            await using var db = new AppDbContext();
            var names = await db.Halls
                .Select(h => h.Cinema)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            Cinemas.Clear();
            foreach (var name in names)
            {
                Cinemas.Add(name);
            }

            if (string.IsNullOrEmpty(SelectedCinema) && Cinemas.Count > 0)
            {
                SelectedCinema = Cinemas[0];
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки списка кинотеатров: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void OnSaveCsvClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _scheduleExportService.SaveScheduleCsvAsync(SelectedDate, SelectedCinema);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения расписания: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void OnSaveXlsxAllCinemasClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _scheduleExportService.SaveScheduleXlsxByDayAllCinemasAsync(SelectedDate);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения расписания: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void OnSaveXlsxCinemaClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _scheduleExportService.SaveScheduleXlsxForCinemaAsync(SelectedDate, SelectedCinema);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения расписания: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void OnSaveHtmlCinemaClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _scheduleExportService.SaveScheduleHtmlForCinemaAsync(SelectedDate, SelectedCinema);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения расписания: {ex.Message}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


