using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "A0051017-FF99-4BCB-9C8E-E1F9ACE0DA2B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class RenameFacet
{
	[ClientCallable(Name = "oldName")]
	public string OldName { get; internal set; }
}
