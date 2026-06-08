using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("AFA9216F-DC95-4ECC-AF7B-274B99F5F952")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFlightCollection : SPPersistedChildCollection<SPFlight>
{
	internal SPFlightCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
