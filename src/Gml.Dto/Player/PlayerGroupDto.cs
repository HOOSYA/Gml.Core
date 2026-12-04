using System;
using System.Collections.Generic;

namespace Gml.Dto.Player;

/// <summary>Accounts sharing a machine or an address.</summary>
public class PlayerGroupDto
{
    public string Key { get; set; } = null!;
    public List<string> Hwids { get; set; } = new();
    public List<string> Addresses { get; set; } = new();
    public int AccountsCount { get; set; }
    public bool ExceedsLimit { get; set; }
    public DateTime? LastAuth { get; set; }
    public List<PlayerGroupMemberDto> Accounts { get; set; } = new();
}

public class PlayerGroupMemberDto
{
    public string Uuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsBanned { get; set; }
    public bool IsBannedPermanent { get; set; }
    public DateTime? LastAuth { get; set; }
}
