using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014A2 RID: 5282
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPMember
	{
		// Token: 0x0600D608 RID: 54792 RVA: 0x0054A3A1 File Offset: 0x005485A1
		internal SPMember()
		{
		}

		// Token: 0x1700416A RID: 16746
		// (get) Token: 0x0600D609 RID: 54793
		public abstract int ID { get; }
	}
}
