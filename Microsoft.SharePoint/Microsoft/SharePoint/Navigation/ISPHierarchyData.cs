using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2D RID: 7469
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISPHierarchyData
	{
		// Token: 0x170059AF RID: 22959
		// (get) Token: 0x060127A8 RID: 75688
		string Name { get; }

		// Token: 0x170059B0 RID: 22960
		// (get) Token: 0x060127A9 RID: 75689
		string EncodedName { get; }

		// Token: 0x170059B1 RID: 22961
		// (get) Token: 0x060127AA RID: 75690
		string ImageUrl { get; }

		// Token: 0x170059B2 RID: 22962
		// (get) Token: 0x060127AB RID: 75691
		string NavigateUrl { get; }

		// Token: 0x170059B3 RID: 22963
		// (get) Token: 0x060127AC RID: 75692
		string ServerRelativeUrl { get; }

		// Token: 0x170059B4 RID: 22964
		// (get) Token: 0x060127AD RID: 75693
		bool IsContextListNode { get; }
	}
}
