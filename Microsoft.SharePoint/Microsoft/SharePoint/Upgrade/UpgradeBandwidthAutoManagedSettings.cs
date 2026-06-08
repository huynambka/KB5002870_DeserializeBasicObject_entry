using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A2 RID: 12962
	[TargetSchemaVersion("16.0.21.0")]
	internal class UpgradeBandwidthAutoManagedSettings : SPWebApplicationAction
	{
		// Token: 0x17009E33 RID: 40499
		// (get) Token: 0x0601EA12 RID: 125458 RVA: 0x00A88EC5 File Offset: 0x00A870C5
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings for bandwidth.";
			}
		}

		// Token: 0x0601EA13 RID: 125459 RVA: 0x00A88ECC File Offset: 0x00A870CC
		public override void Upgrade()
		{
		}
	}
}
