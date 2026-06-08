using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003051 RID: 12369
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IUpgrader
	{
		// Token: 0x170099EF RID: 39407
		// (get) Token: 0x0601DED1 RID: 122577
		bool IsApplicable { get; }

		// Token: 0x170099F0 RID: 39408
		// (get) Token: 0x0601DED2 RID: 122578
		bool ContinueOnFailure { get; }

		// Token: 0x170099F1 RID: 39409
		// (get) Token: 0x0601DED3 RID: 122579
		bool CanUpgrade { get; }

		// Token: 0x170099F2 RID: 39410
		// (get) Token: 0x0601DED4 RID: 122580
		// (set) Token: 0x0601DED5 RID: 122581
		bool NeedsUpgrade { get; set; }

		// Token: 0x0601DED6 RID: 122582
		void PreUpgrade();

		// Token: 0x0601DED7 RID: 122583
		void Upgrade();

		// Token: 0x0601DED8 RID: 122584
		void PostUpgrade();

		// Token: 0x0601DED9 RID: 122585
		void FinalizeUpgrade();
	}
}
