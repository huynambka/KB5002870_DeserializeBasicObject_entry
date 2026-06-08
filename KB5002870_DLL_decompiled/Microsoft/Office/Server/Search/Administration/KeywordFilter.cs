using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public enum KeywordFilter
{
	[EnumMember]
	Keyword,
	[EnumMember]
	Synonyms,
	[EnumMember]
	BestBetTitle,
	[EnumMember]
	BestBetUrl,
	[EnumMember]
	Contact,
	[EnumMember]
	None
}
