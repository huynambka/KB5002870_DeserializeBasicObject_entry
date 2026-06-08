using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "shareAction", RequiredRight = ResourceRight.None, ServerTypeId = "2A9F6968-E7D8-4ED3-84D0-C0FAA3450C45", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class SharingFacet
{
	[ClientCallableProperty(Name = "recipients", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public List<IdentitySet> Recipients { get; internal set; }

	internal SharingFacet()
	{
	}
}
