using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000950 RID: 2384
	[Guid("4E68C56F-8A4B-499a-8EF3-DA981579A826")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPOutboundMobileServiceAccountCollection : SPPersistedChildCollection<SPOutboundMobileServiceAccount>
	{
		// Token: 0x060062F2 RID: 25330 RVA: 0x002E756F File Offset: 0x002E576F
		internal SPOutboundMobileServiceAccountCollection(SPWebApplication parent)
			: base(parent)
		{
		}
	}
}
