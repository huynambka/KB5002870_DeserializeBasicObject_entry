using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IServiceApplicationAdministration
{
	void ProvisionLocal(SPServiceInstance serviceInstance);

	void UnprovisionLocal(SPServiceInstance serviceInstance);

	void OnDependentProcessIdentityChanged();
}
