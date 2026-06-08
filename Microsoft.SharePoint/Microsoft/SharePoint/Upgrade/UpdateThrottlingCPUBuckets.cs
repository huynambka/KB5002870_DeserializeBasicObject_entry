using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B4 RID: 12980
	[TargetSchemaVersion("16.0.39.0")]
	internal class UpdateThrottlingCPUBuckets : SPWebApplicationAction
	{
		// Token: 0x17009E45 RID: 40517
		// (get) Token: 0x0601EA48 RID: 125512 RVA: 0x00A8919E File Offset: 0x00A8739E
		public override string Description
		{
			get
			{
				return "Update CPU Throttling Buckets";
			}
		}

		// Token: 0x0601EA49 RID: 125513 RVA: 0x00A891A5 File Offset: 0x00A873A5
		public override void Upgrade()
		{
			UpdateThrottlingCPUBuckets.DoUpgrade(base.WssWebApplication);
		}

		// Token: 0x0601EA4A RID: 125514 RVA: 0x00A891B2 File Offset: 0x00A873B2
		public static void DoUpgrade(SPWebApplication wa)
		{
		}
	}
}
