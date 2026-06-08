using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class Edge
{
	[DataMember]
	public ulong ActorId { get; set; }

	[DataMember]
	public ulong ObjectId { get; set; }

	[DataMember]
	public EdgeProperties Properties { get; set; }
}
