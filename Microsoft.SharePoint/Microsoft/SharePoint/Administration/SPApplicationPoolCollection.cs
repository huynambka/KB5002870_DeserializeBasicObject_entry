using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000730 RID: 1840
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPApplicationPoolCollection : SPPersistedChildCollection<SPApplicationPool>
	{
		// Token: 0x060047E6 RID: 18406 RVA: 0x00235B54 File Offset: 0x00233D54
		internal SPApplicationPoolCollection(SPWebService service)
			: base(service)
		{
		}
	}
}
