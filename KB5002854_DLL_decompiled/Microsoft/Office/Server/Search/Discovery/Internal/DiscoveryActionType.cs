using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2010/11")]
public enum DiscoveryActionType
{
	[EnumMember]
	Invalid = -1,
	[EnumMember]
	CreateHold,
	[EnumMember]
	UpdateHold,
	[EnumMember]
	ReleaseHold
}
