using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
internal struct BestBetData
{
	[DataMember]
	public string Id;

	[DataMember]
	public string Title;

	[DataMember]
	public string Url;

	[DataMember]
	public string Description;

	[DataMember]
	public bool IsVisual;
}
