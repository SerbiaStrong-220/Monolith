// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Content.Shared.Eui;
using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Gimmicks.Pheromones.UI;

[Serializable, NetSerializable]
public sealed partial class PheromonesAskEuiConfirmMessage : EuiMessageBase
{
    public string Text;

    public PheromonesAskEuiConfirmMessage(string text)
    {
        Text = text;
    }
}
