// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Content.Client.Eui;
using Content.Shared._SS220.Gimmicks.Pheromones.UI;

namespace Content.Client._SS220.Gimmicks.Pheromones.UI;

public sealed partial class PheromonesAskEui : BaseEui
{
    private PheromonesAskWindow? _window = null;

    public override void Opened()
    {
        base.Opened();
        Close();

        _window = new PheromonesAskWindow();
        _window.OnPheromonesTextSent += (text) =>
        {
            SendMessage(new PheromonesAskEuiConfirmMessage(text));
        };
        _window.OpenCentered();
    }

    public void Close()
    {
        if (_window != null)
        {
            _window.Close();
            _window = null;
        }
    }

    public override void Closed()
    {
        base.Closed();
        Close();
    }
}
