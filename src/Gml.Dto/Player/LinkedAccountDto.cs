namespace Gml.Dto.Player;

public class LinkedAccountDto
{
    public string Uuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool ByHwid { get; set; }
    public bool ByIp { get; set; }
    public bool IsBanned { get; set; }
    public bool IsBannedPermanent { get; set; }
}
