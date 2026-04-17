using System.Collections.ObjectModel;
using System.IO;
using PokerLogViewer.Models;
using PokerLogViewer.Services;
using Application = System.Windows.Application;

namespace PokerLogViewer.ViewModels;

internal class MainViewModel : BaseViewModel
{
    private PokerHand? _selectedHand;
    private string? _selectedTable;
    private string _status = "Готов";
    private string? _path;
    private bool _isScanning;
    private string? _searchText;

    private readonly FileScannerService _scanner = new();

    public ObservableCollection<string> Tables { get; } = [];
    public ObservableCollection<PokerHand> PokerHands { get; } = [];
    public ObservableCollection<PokerHand> FilteredPokerHands { get; } = [];

    public RelayCommand StartCommand { get; }
    public RelayCommand BrowseCommand { get; }

    public MainViewModel()
    {
        StartCommand = new RelayCommand(StartScan, CanStartScan);
        BrowseCommand = new RelayCommand(Browse, CanStartBrowse);

        _scanner.OnHandParsed += OnHandParsed;
        _scanner.OnCompleted += OnCompleted;
        _scanner.OnError += OnError;
    }

    public PokerHand? SelectedHand
    {
        get => _selectedHand;
        set
        {
            _selectedHand = value;
            OnPropertyChanged();
        }
    }

    public string? SelectedTable
    {
        get => _selectedTable;
        set
        {
            _selectedTable = value;
            OnPropertyChanged();
            FilterHands();
        }
    }

    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            OnPropertyChanged();
        }
    }

    public string? Path
    {
        get => _path;
        set
        {
            _path = value;
            OnPropertyChanged();
            StartCommand.RaiseCanExecuteChanged();
        }
    }

    public bool IsScanning
    {
        get => _isScanning;
        set
        {
            _isScanning = value;
            OnPropertyChanged();
            StartCommand.RaiseCanExecuteChanged();
            BrowseCommand.RaiseCanExecuteChanged();
        }
    }

    public string? SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            FilterHands();
        }
    }

    private void StartScan(object? obj)
    {
        if (string.IsNullOrWhiteSpace(Path) || Directory.Exists(Path) is false)
        {
            Status = "Укажите папку";
            return;
        }

        Tables.Clear();
        PokerHands.Clear();
        FilteredPokerHands.Clear();

        IsScanning = true;
        Status = "Сканирование...";

        _scanner.Start(Path);
        _scanner.StartWatching(Path);
    }

    private bool CanStartScan(object? obj)
    {
        return IsScanning is false &&
               string.IsNullOrWhiteSpace(Path) is false &&
               Directory.Exists(Path);
    }

    private void Browse(object? obj)
    {
        using var dialog = new FolderBrowserDialog();

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            Path = dialog.SelectedPath;
        }
    }

    private bool CanStartBrowse(object? obj)
    {
        return IsScanning is false;
    }

    private void OnHandParsed(PokerHand pokerHand)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            PokerHands.Add(pokerHand);

            if (!Tables.Contains(pokerHand.TableName))
            {
                Tables.Add(pokerHand.TableName);
                SortTables();
            }
        });
    }

    private void OnCompleted(int count)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            Status = $"Готово ({count} файлов)";
        });

        IsScanning = false;
    }

    private void OnError(string message)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            Status = $"Ошибка: {message}";
        });
    }

    private void FilterHands()
    {
        FilteredPokerHands.Clear();

        IEnumerable<PokerHand> query = PokerHands;

        if (!string.IsNullOrWhiteSpace(SelectedTable))
        {
            query = query.Where(x => x.TableName == SelectedTable);
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.Trim();

            query = query.Where(x => x.HandID.ToString().Contains(search));
        }

        foreach (var hand in query.ToList())
        {
            FilteredPokerHands.Add(hand);
        }
    }

    private void SortTables()
    {
        var sortedTables = Tables.OrderBy(x => x).ToList();
        Tables.Clear();
        foreach (var table in sortedTables)
        {
            Tables.Add(table);
        }
    }
}
