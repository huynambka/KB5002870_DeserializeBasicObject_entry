using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B1 RID: 12977
	[TargetSchemaVersion("16.0.36.0")]
	internal class UpgradeQosCollectionEnabled : SPWebApplicationAction
	{
		// Token: 0x17009E42 RID: 40514
		// (get) Token: 0x0601EA3F RID: 125503 RVA: 0x00A89139 File Offset: 0x00A87339
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings.";
			}
		}

		// Token: 0x0601EA40 RID: 125504 RVA: 0x00A89140 File Offset: 0x00A87340
		public override void Upgrade()
		{
		}
	}
}
