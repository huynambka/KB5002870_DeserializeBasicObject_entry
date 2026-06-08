using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "DrainingState")]
[DataContract]
public enum DrainingState
{
	[EnumMember]
	None,
	[EnumMember]
	PrivateOneDrive,
	[EnumMember]
	PublicOneDrive
}
