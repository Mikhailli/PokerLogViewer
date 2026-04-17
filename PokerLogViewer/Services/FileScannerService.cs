using System.IO;
using System.Text.Json;
using PokerLogViewer.Models;

namespace PokerLogViewer.Services;

internal class FileScannerService
{
    public event Action<PokerHand>? OnHandParsed;
    public event Action<int>? OnCompleted;
    public event Action<string>? OnError;

    public void Start(string path)
    {
        var thread = new Thread(() => Scan(path))
        {
            IsBackground = true
        };

        thread.Start();
    }

    private void Scan(string path)
    {
        var count = 0;

        try
        {
            var files = Directory.GetFiles(path, "*.json", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var hands = JsonSerializer.Deserialize<List<PokerHand>>(json);

                    if (hands is null)
                    {
                        continue;
                    }

                    foreach(var hand in hands)
                    {
                        OnHandParsed?.Invoke(hand);
                    }

                    count++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing {file}: {ex.Message}");
                }
            }

            OnCompleted?.Invoke(count);
        }
        catch (Exception ex)
        {
            OnError?.Invoke(ex.Message);
        }
    }
}
