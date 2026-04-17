using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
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
    private int _lastProcessedFilesCount;

    private readonly FileScannerService _scanner = new();

    public ObservableCollection<string> Tables { get; } = [];
    public ObservableCollection<PokerHand> PokerHands { get; } = [];
    public ObservableCollection<PokerHand> FilteredPokerHands { get; } = [];

    public RelayCommand StartCommand { get; }
    public RelayCommand BrowseCommand { get; }
    public RelayCommand SetRussianLanguageCommand { get; }
    public RelayCommand SetEnglishLanguageCommand { get; }

    public MainViewModel()
    {
        StartCommand = new RelayCommand(StartScan, CanStartScan);
        BrowseCommand = new RelayCommand(Browse, CanStartBrowse);
        SetRussianLanguageCommand = new RelayCommand(_ => SetLanguage("ru"), null);
        SetEnglishLanguageCommand = new RelayCommand(_ => SetLanguage("en"), null);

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

    public bool IsEnglishLanguage
    {
        get
        {
            var currentDict = Application.Current.Resources.MergedDictionaries.FirstOrDefault();
            return currentDict?.Source?.OriginalString?.Contains("Strings.en.xaml") == true;
        }
        set
        {
            if (value == IsEnglishLanguage) return;

            var newLang = value ? "en" : "ru";
            SetLanguage(newLang);

            OnPropertyChanged();
        }
    }

    public void SetLanguage(string lang)
    {
        var dict = new ResourceDictionary
        {
            Source = lang switch
            {
                "en" => new Uri("Resources/Strings.en.xaml", UriKind.Relative),
                "ru" => new Uri("Resources/Strings.ru.xaml", UriKind.Relative),
                _ => new Uri("Resources/Strings.ru.xaml", UriKind.Relative),
            }
        };

        Application.Current.Resources.MergedDictionaries.Clear();
        Application.Current.Resources.MergedDictionaries.Add(dict);

        UpdateStatusBasedOnState();
    }

    private string GetLocalizedString(string key, string defaultValue)
    {
        var resource = Application.Current.Resources[key];
        return resource?.ToString() ?? defaultValue;
    }

    private void UpdateStatusBasedOnState()
    {
        if (_isScanning)
        {
            var scanningText = GetLocalizedString("StatusScanning", "Сканирование...");
            Status = scanningText;
        }
        else if (_lastProcessedFilesCount > 0)
        {
            var completeText = GetLocalizedString("StatusComplete", "Готово ({0} файлов)");
            Status = string.Format(completeText, _lastProcessedFilesCount);
        }
        else if (string.IsNullOrEmpty(Status) is false && Status.Contains("Ошибка"))
        {
            var errorText = GetLocalizedString("StatusError", "Ошибка");
            if (Status.Contains("Ошибка:"))
            {
                var errorMessage = Status.Split(':').Last().Trim();
                Status = $"{errorText}: {errorMessage}";
            }
        }
        else
        {
            var readyText = GetLocalizedString("StatusReady", "Готов");
            Status = readyText;
        }
    }

    private void StartScan(object? obj)
    {
        if (string.IsNullOrWhiteSpace(Path) || Directory.Exists(Path) is false)
        {
            Status = GetLocalizedString("StatusNoFolder", "Укажите папку");
            return;
        }

        Tables.Clear();
        PokerHands.Clear();
        FilteredPokerHands.Clear();
        _lastProcessedFilesCount = 0;

        IsScanning = true;
        Status = (string)Application.Current.Resources["StatusScanning"];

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
        _lastProcessedFilesCount = count;

        Application.Current.Dispatcher.Invoke(() =>
        {
            var completeText = GetLocalizedString("StatusComplete", "Готово ({0} файлов)");
            Status = string.Format(completeText, count);
        });

        IsScanning = false;
    }

    private void OnError(string message)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            Status = (string)Application.Current.Resources["StatusError"];

        });
    }

    private void FilterHands()
    {
        FilteredPokerHands.Clear();

        IEnumerable<PokerHand> query = PokerHands;

        if (string.IsNullOrWhiteSpace(SelectedTable) is false)
        {
            query = query.Where(x => x.TableName == SelectedTable);
        }

        if (string.IsNullOrWhiteSpace(SearchText) is false)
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
