using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("4BADB9EC-142F-4ab8-B794-553A96F9CEE8")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedAccessProviderCollection : SPTrustedProviderCollection<SPTrustedAccessProvider>
{
	internal SPTrustedAccessProviderCollection(SPSecurityTokenServiceManager parent)
		: base(parent)
	{
	}
}
