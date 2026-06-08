using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
internal struct UserSegmentTermData
{
	[DataMember]
	public string Id;

	[DataMember]
	public string Name;
}
