using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003359 RID: 13145
	[Guid("929A0A87-4357-4055-B98A-0CA8C9BCDE0B")]
	[TargetUpgradableObject(typeof(SPUsageApplication))]
	internal sealed class SPUsageApplicationSequence : SPSequence
	{
		// Token: 0x17009F4F RID: 40783
		// (get) Token: 0x0601ED3F RID: 126271 RVA: 0x00A9D1C2 File Offset: 0x00A9B3C2
		private SPUsageApplication UsageApplication
		{
			get
			{
				if (this.m_serviceApp == null)
				{
					this.m_serviceApp = base.UpgradableObject as SPUsageApplication;
				}
				return this.m_serviceApp;
			}
		}

		// Token: 0x0601ED40 RID: 126272 RVA: 0x00A9D1E9 File Offset: 0x00A9B3E9
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			if (null != this.UsageApplication.UsageDatabase)
			{
				base.HierarchyManager.AddNextLevelObject(this.UsageApplication, this.UsageApplication.UsageDatabase);
			}
		}

		// Token: 0x040195DA RID: 103898
		private SPUsageApplication m_serviceApp;
	}
}
