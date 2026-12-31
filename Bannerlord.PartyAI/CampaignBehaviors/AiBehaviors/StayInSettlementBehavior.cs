using Bannerlord.PartyAI.Domain.Models;
using Bannerlord.PartyAI.Models;
using System.Diagnostics.CodeAnalysis;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.PartyAI.CampaignBehaviors.AiBehaviors;

public class StayInSettlementBehavior : PartyOrderBehaviorBase
{
    protected override PartyAiOrderType OrderType => PartyAiOrderType.StayInSettlement;

    public override void RegisterEvents()
    {
        CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, OnAiHourlyTick);
    }

    public void HandleStayInSettlement(
        MobileParty party,
        PartyAiEntitySettings settings,
        PartyAiOrder order,
        PartyThinkParams thinkParams)
    {
        if (!ShouldContinueExecutingOrder(party, order, out var targetSettlement))
        {
            settings.ClearOrder();
            return;
        }

        if (targetSettlement.IsUnderSiege)
        {
            Message.OrderStoppedTargetSieged(party, order);
            settings.ClearOrder();
            return;
        }

        if (!TryNavigateToSettlement(
            party,
            targetSettlement,
            AiBehavior.GoToSettlement,
            thinkParams,
            Constants.BehaviorScore * 2))
        {
            Message.OrderStoppedTargetUnreachable(party, order);
            settings.ClearOrder();
            return;
        }

        party.Ai.SetInitiative(0f, 1f, 2f);
    }

    private void OnAiHourlyTick(MobileParty party, PartyThinkParams thinkParams)
    {
        if (!IsPartyOrderRelevant(party, out var settings, out var order))
        {
            return;
        }

        HandleStayInSettlement(party, settings, order, thinkParams);
    }

    private bool ShouldContinueExecutingOrder(
        MobileParty party,
        PartyAiOrder order,
        [NotNullWhen(true)] out Settlement? targetSettlement)
    {
        var target = order.Target as Settlement;

        var canContinue = true;
        if (target is null)
        {
            Message.OrderStoppedTargetInvalid(party, order);
            canContinue = false;
        }
        else if (FactionManager.IsAtWarAgainstFaction(party.MapFaction, target.MapFaction))
        {
            Message.OrderStoppedTargetEnemy(party, order);
            canContinue = false;
        }

        targetSettlement = target;
        return canContinue;
    }
}
