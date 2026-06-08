using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IServiceAdministration
{
	Type[] GetApplicationTypes();

	SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType);

	SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext);

	SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext);

	SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType);

	SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType);
}
