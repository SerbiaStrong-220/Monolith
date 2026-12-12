using Content.Shared.Database._SS220.Chat;
using Robust.Shared.Localization;

namespace Content.Shared._SS220.Chat;

public static class ChatBanNames
{
    public static string Get(BannableChats chat) => Loc.GetString($"chat-ban-channel-{chat.ToString().ToLowerInvariant()}");
}
