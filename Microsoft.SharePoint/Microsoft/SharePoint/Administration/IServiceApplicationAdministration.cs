using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AD0 RID: 2768
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IServiceApplicationAdministration
	{
		// Token: 0x06007514 RID: 29972
		void ProvisionLocal(SPServiceInstance serviceInstance);

		// Token: 0x06007515 RID: 29973
		void UnprovisionLocal(SPServiceInstance serviceInstance);

		// Token: 0x06007516 RID: 29974
		void OnDependentProcessIdentityChanged();
	}
}
