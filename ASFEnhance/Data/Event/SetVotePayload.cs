using ProtoBuf;
namespace ASFEnhance.Data.Event;

/// <summary>
/// 冬促投票
/// </summary>
[ProtoContract]
public sealed record SetVotePayload
{
    [ProtoMember(1)]
    public int VoteId { get; set; }
    [ProtoMember(2)]
    public int AppId { get; set; }
    [ProtoMember(3)]
    public uint SaleAppId { get; set; }
}
