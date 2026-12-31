using Helpers;
using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.PartyAI.Domain;

public static class Navigation
{
    public static MobileParty.NavigationType SanitizeNavigationType(MobileParty.NavigationType navigationType)
    {
        if (navigationType == MobileParty.NavigationType.None)
        {
            return MobileParty.NavigationType.Default;
        }

        // If the runtime value is outside the defined enum, treat it as Default.
        // This does not guarantee campaign caches support the value, so callers should still use safe wrappers.
        if (!Enum.IsDefined(typeof(MobileParty.NavigationType), navigationType))
        {
            return MobileParty.NavigationType.Default;
        }

        return navigationType;
    }

    public static Settlement? FindNearestSettlement(
        MobileParty mobileParty,
        Func<Settlement, bool>? condition = null)
    {
        return FindNearestSettlement(mobileParty, condition, mobileParty.NavigationCapability);
    }

    private static Settlement? FindNearestSettlement(
        IMapPoint mapPoint,
        Func<Settlement, bool>? condition,
        MobileParty.NavigationType navCapability = MobileParty.NavigationType.Default)
    {
        var sanitizedNavType = SanitizeNavigationType(navCapability);

        var query = Settlement.All.AsEnumerable();

        if (condition is not null)
        {
            query = query.Where(condition);
        }

        var fewClosest = query
            .OrderBy(settlement =>
                DistanceHelper.FindClosestDistanceFromMapPointToSettlement(
                    mapPoint,
                    settlement,
                    sanitizedNavType,
                    out _))
            .Take(5)
            .ToArray();

        if (fewClosest.Length <= 1)
        {
            return fewClosest.FirstOrDefault();
        }

        return fewClosest
            .Skip(fewClosest.Length - 1)
            .FirstOrDefault();
    }
}
