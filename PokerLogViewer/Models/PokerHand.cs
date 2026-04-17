namespace PokerLogViewer.Models;

internal class PokerHand
{
    public long HandID { get; set; }
    public string TableName { get; set; } = null!;
    public List<string> Players { get; set; } = null!;
    public List<string> Winners { get; set; } = null!;
    public string WinAmount { get; set; } = null!;
}
