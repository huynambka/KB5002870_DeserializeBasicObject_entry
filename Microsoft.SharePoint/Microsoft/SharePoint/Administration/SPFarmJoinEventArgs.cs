using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A5 RID: 2213
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFarmJoinEventArgs : EventArgs
	{
		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x06005B35 RID: 23349 RVA: 0x002B9C50 File Offset: 0x002B7E50
		// (set) Token: 0x06005B36 RID: 23350 RVA: 0x002B9C58 File Offset: 0x002B7E58
		public SPFarm Farm { get; private set; }

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x06005B37 RID: 23351 RVA: 0x002B9C61 File Offset: 0x002B7E61
		// (set) Token: 0x06005B38 RID: 23352 RVA: 0x002B9C69 File Offset: 0x002B7E69
		public SPServer Server { get; private set; }

		// Token: 0x06005B39 RID: 23353 RVA: 0x002B9C72 File Offset: 0x002B7E72
		internal SPFarmJoinEventArgs(SPFarm farm, SPServer server)
		{
			this.Farm = farm;
			this.Server = server;
		}
	}
}
