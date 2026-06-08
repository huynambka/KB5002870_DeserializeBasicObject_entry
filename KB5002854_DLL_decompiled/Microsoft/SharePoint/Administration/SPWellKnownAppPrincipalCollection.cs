using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("A3321D7A-A2DE-4CFD-B82A-22CC13734E5E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWellKnownAppPrincipalCollection : SPPersistedChildCollection<SPWellKnownAppPrincipal>
{
	internal SPWellKnownAppPrincipalCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
