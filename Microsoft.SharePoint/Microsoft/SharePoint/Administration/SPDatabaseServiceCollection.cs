using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200084C RID: 2124
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseServiceCollection : SPPersistedChildCollection<SPDatabaseService>
	{
		// Token: 0x06005724 RID: 22308 RVA: 0x002A0DE8 File Offset: 0x0029EFE8
		public SPDatabaseServiceCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
