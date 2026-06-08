using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ACD RID: 2765
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IServiceAdministration
	{
		// Token: 0x0600750C RID: 29964
		Type[] GetApplicationTypes();

		// Token: 0x0600750D RID: 29965
		SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType);

		// Token: 0x0600750E RID: 29966
		SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext);

		// Token: 0x0600750F RID: 29967
		SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext);

		// Token: 0x06007510 RID: 29968
		SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType);

		// Token: 0x06007511 RID: 29969
		SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType);
	}
}
