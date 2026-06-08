using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "4B113A1C-620E-491A-8DFB-882B22516AC1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ActivityClientIdentity
{
	[ClientCallableProperty(Name = "email")]
	[DataMember]
	public string Email { get; set; }

	[ClientCallableProperty(Name = "name")]
	[DataMember]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "provider")]
	[DataMember]
	public string Provider { get; set; }

	[ClientCallableProperty(Name = "id")]
	[DataMember]
	public string ObjectId { get; set; }
}
