using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/05")]
[Flags]
public enum AnalyticsEventTypes
{
	[EnumMember]
	None = 0,
	[EnumMember]
	Standard = 1,
	[EnumMember]
	Custom = 2,
	[EnumMember]
	Internal = 4,
	[EnumMember]
	All = 3,
	[EnumMember]
	AllIncludingInternal = 7
}
