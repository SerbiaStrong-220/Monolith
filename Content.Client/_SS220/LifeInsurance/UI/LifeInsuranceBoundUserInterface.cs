using Content.Shared._SS220.LifeInsurance;
using JetBrains.Annotations;
using Robust.Client.UserInterface;

namespace Content.Client._SS220.LifeInsurance.UI;

[UsedImplicitly]
public sealed class LifeInsuranceBoundUserInterface : BoundUserInterface
{
    [ViewVariables]
    private LifeInsuranceWindow? _window;

    public LifeInsuranceBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();

        _window = this.CreateWindow<LifeInsuranceWindow>();
        _window.OnRecordDna += () => SendMessage(new LifeInsuranceRecordDnaMessage());
        _window.OnBuy += userId => SendMessage(new LifeInsuranceBuyMessage(userId));
        _window.OnDelete += userId => SendMessage(new LifeInsuranceDeleteMessage(userId));
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        if (state is LifeInsuranceConsoleState casted)
            _window?.Populate(casted);
    }
}
