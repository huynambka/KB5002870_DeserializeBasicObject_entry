using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public enum KeywordView
{
	[EnumMember]
	AllKeywords,
	[EnumMember]
	ExpiredKeywords,
	[EnumMember]
	ReviewKeywords
}
