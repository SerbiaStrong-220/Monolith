using Content.Server.EUI;
using Content.Shared._SS220.LifeInsurance;
using Content.Shared.Eui;

namespace Content.Server._SS220.LifeInsurance;

public sealed class LifeInsuranceWakeUpEui : BaseEui
{
    public override void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);

        if (msg is LifeInsuranceWakeUpClosedMessage)
            Close();
    }
}
