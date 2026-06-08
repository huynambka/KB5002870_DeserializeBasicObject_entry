using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A6E RID: 2670
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebApplicationCollection : SPPersistedChildCollection<SPWebApplication>
	{
		// Token: 0x0600715D RID: 29021 RVA: 0x003492BA File Offset: 0x003474BA
		public SPWebApplicationCollection(SPWebService service)
			: base(service)
		{
		}
	}
}
