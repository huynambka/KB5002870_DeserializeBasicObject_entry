using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IServiceProxyAdministration
{
	Type[] GetProxyTypes();

	SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType);

	SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext);

	SPAdministrationLink GetCreateProxyLink(Type serviceApplicationProxyType);
}
