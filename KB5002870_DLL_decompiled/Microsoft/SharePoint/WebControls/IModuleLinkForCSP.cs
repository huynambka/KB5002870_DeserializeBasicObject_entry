using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IModuleLinkForCSP
{
	bool BypassManifestCache { get; }

	string ManifestName { get; set; }

	string CSPNonce { get; set; }
}
