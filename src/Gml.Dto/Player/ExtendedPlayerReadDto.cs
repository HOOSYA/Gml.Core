using System.Collections.Generic;

namespace Gml.Dto.Player;

public class ExtendedPlayerReadDto : PlayerReadDto
{
    public bool IsBanned { get; set; }
    public bool IsBannedPermanent { get; set; }
    public bool IsLauncherStarted { get; set; }
    public List<AuthUserHistoryDto> AuthHistory { get; set; } = new();
    public List<ServerJoinHistoryDto> ServerJoinHistory { get; set; } = new();

    /// <summary>Other accounts that look like the same person (HWID) or share an address.</summary>
    public List<LinkedAccountDto> LinkedAccounts { get; set; } = new();

    /// <summary>Accounts used from the same machine(s), this one included.</summary>
    public int HwidAccountsCount { get; set; } = 1;

    public bool ExceedsAccountLimit { get; set; }
}
