using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("DDFD10C5-864F-452E-A857-0D002E1C12FF")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPProofKeySetCollection : SPPersistedChildCollection<SPPersistedProofKeySet>
{
	internal SPProofKeySetCollection(SPFileUrlRedirectManager fileUrlRedirectManager)
		: base((SPPersistedObject)fileUrlRedirectManager)
	{
	}
}
