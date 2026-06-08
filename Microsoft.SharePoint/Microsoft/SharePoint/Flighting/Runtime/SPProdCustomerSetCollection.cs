using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB2 RID: 6834
	[Guid("13d34548-3c21-411e-816c-20a63be2cff1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPProdCustomerSetCollection : SPPersistedChildCollection<SPProdCustomerSet>
	{
		// Token: 0x0601111D RID: 69917 RVA: 0x0069C0ED File Offset: 0x0069A2ED
		internal SPProdCustomerSetCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
