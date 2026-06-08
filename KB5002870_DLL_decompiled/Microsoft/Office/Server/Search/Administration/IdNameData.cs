using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
internal struct IdNameData
{
	[DataMember]
	public string Id;

	[DataMember]
	public string Name;
}
