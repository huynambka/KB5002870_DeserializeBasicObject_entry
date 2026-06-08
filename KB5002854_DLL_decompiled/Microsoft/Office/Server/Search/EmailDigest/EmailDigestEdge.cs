using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class EmailDigestEdge
{
	[DataMember]
	public long ActorId { get; set; }

	[DataMember]
	public long ObjectId { get; set; }

	[DataMember]
	public Properties Properties { get; set; }
}
