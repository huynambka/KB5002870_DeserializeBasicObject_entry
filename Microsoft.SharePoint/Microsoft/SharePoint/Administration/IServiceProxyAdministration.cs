using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B26 RID: 2854
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IServiceProxyAdministration
	{
		// Token: 0x06007A50 RID: 31312
		Type[] GetProxyTypes();

		// Token: 0x06007A51 RID: 31313
		SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType);

		// Token: 0x06007A52 RID: 31314
		SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext);

		// Token: 0x06007A53 RID: 31315
		SPAdministrationLink GetCreateProxyLink(Type serviceApplicationProxyType);
	}
}
