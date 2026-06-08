using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "7FF155A1-B124-4E27-A0BE-F96AAF7AB861", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[DataContract]
[Guid("c9ed538a-ab88-48c5-b8c5-c15ea8668281")]
internal sealed class UserDirectoryInfo
{
	[ClientCallableProperty(Name = "NetId")]
	[DataMember(Name = "NetId")]
	public string NetId { get; set; }

	[ClientCallableProperty(Name = "Name")]
	[DataMember(Name = "Name")]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "PrincipalName")]
	[DataMember(Name = "PrincipalName")]
	public string PrincipalName { get; set; }

	[ClientCallableProperty(Name = "PrimaryEmail")]
	[DataMember(Name = "PrimaryEmail")]
	public string PrimaryEmail { get; set; }
}
