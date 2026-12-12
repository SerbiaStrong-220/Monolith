// SS220 BanChat adapted to the existing ban schema, without changing role ban storage.
using System.ComponentModel.DataAnnotations.Schema;
using Content.Shared.Database._SS220.Chat;

namespace Content.Server.Database._SS220.Chat;

public sealed class BanChat
{
    public int Id { get; set; }
    public BannableChats Chat { get; set; }

    [ForeignKey(nameof(Ban))]
    public int BanId { get; set; }

    public Ban? Ban { get; set; }
}
