using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "3E303735-6998-4A90-8013-1D54403DDC11", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class MoveFacet
{
	[ClientCallable(Name = "to")]
	public SPResourcePath To { get; internal set; }

	[ClientCallable(Name = "from")]
	public SPResourcePath From { get; internal set; }
}
