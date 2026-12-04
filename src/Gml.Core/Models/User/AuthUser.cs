using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gml.Models.User;

public class AuthUser : User
{
    public List<AuthUserHistory> AuthHistory { get; set; } = new();
    public List<ServerJoinHistory> ServerJoinHistory { get; set; } = new();

    public override async Task Block(bool isPermanent)
    {
        if (isPermanent)
        {
            // an entry without HWID must not turn into an empty ban record
            var hwids = AuthHistory.Select(c => c.Hwid).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct();

            await Manager.Users.BlockHardware(hwids);
        }

        await base.Block(isPermanent);
    }

    public override async Task Unblock(bool isPermanent)
    {
        if (isPermanent)
        {
            var hwids = AuthHistory.Select(c => c.Hwid).Distinct();
            await Manager.Users.UnblockHardware(hwids);
        }

        await base.Unblock(isPermanent);
    }
}
