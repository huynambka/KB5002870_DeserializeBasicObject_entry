using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class ActivityDataEdge
{
	[DataMember]
	public ulong ActorId { get; set; }

	[DataMember]
	public DateTimeOffset Time { get; set; }

	[DataMember]
	public int Weight { get; set; }

	[DataMember]
	public ulong OtherActorId { get; set; }

	[DataMember]
	public int ViewCount { get; set; }

	[DataMember]
	public EdgeType Action { get; set; }
}
