using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A7 RID: 12967
	[TargetSchemaVersion("16.0.26.0")]
	internal class UpgradeBandwidthAutoManagedSettings2 : SPWebApplicationAction
	{
		// Token: 0x17009E38 RID: 40504
		// (get) Token: 0x0601EA21 RID: 125473 RVA: 0x00A88FC6 File Offset: 0x00A871C6
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings for bandwidth.";
			}
		}

		// Token: 0x0601EA22 RID: 125474 RVA: 0x00A88FCD File Offset: 0x00A871CD
		public override void Upgrade()
		{
		}
	}
}
