using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public enum BestBetFilter
{
	[EnumMember]
	BestBetTitle,
	[EnumMember]
	BestBetUrl,
	[EnumMember]
	Both,
	[EnumMember]
	None
}
