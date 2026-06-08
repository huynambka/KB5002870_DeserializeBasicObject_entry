using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000796 RID: 1942
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPFarmCertificateCollection : SPPersistedTypeCollection<SPCertificate>
	{
		// Token: 0x06004B86 RID: 19334 RVA: 0x0024C929 File Offset: 0x0024AB29
		public SPFarmCertificateCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
