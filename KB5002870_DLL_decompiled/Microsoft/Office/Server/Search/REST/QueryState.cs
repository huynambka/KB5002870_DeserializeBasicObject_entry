using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryState")]
[DataContract]
public enum QueryState
{
	[EnumMember]
	SharePointOnly,
	[EnumMember]
	OneDriveWeb
}
