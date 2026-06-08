using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("3112EDBE-4CAD-440A-B5DE-952E63FEDD6B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTrustedRootAuthorityCollection : SPPersistedChildCollection<SPTrustedRootAuthority>
{
	internal SPTrustedRootAuthorityCollection(SPTrustedRootAuthorityManager parent)
		: base((SPPersistedObject)parent)
	{
	}
}
