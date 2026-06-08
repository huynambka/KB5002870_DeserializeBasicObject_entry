using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A4 RID: 2212
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFarmCreationEventArgs : EventArgs
	{
		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x06005B32 RID: 23346 RVA: 0x002B9C30 File Offset: 0x002B7E30
		// (set) Token: 0x06005B33 RID: 23347 RVA: 0x002B9C38 File Offset: 0x002B7E38
		public SPFarm Farm { get; private set; }

		// Token: 0x06005B34 RID: 23348 RVA: 0x002B9C41 File Offset: 0x002B7E41
		internal SPFarmCreationEventArgs(SPFarm farm)
		{
			this.Farm = farm;
		}
	}
}
