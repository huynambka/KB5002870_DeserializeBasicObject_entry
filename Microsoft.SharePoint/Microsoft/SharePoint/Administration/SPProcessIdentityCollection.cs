using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097C RID: 2428
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProcessIdentityCollection : SPPersistedChildCollection<SPProcessIdentity>
	{
		// Token: 0x06006490 RID: 25744 RVA: 0x002F6898 File Offset: 0x002F4A98
		public SPProcessIdentityCollection(SPPersistedObject persistedObject)
			: base(persistedObject)
		{
		}
	}
}
