using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2010/11")]
public enum DiscoveryStatus
{
	[EnumMember]
	CannotHold,
	[EnumMember]
	NotOnHold,
	[EnumMember]
	Pending,
	[EnumMember]
	InProgress,
	[EnumMember]
	OnFilteredHold,
	[EnumMember]
	OnHold,
	[EnumMember]
	PartiallyOnHold,
	[EnumMember]
	Failed,
	[EnumMember]
	TimedOut
}
