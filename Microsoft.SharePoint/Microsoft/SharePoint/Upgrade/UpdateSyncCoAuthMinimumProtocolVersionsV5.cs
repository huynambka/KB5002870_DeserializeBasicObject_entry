using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B8 RID: 12984
	[TargetSchemaVersion("16.0.43.0")]
	internal class UpdateSyncCoAuthMinimumProtocolVersionsV5 : SPWebApplicationAction
	{
		// Token: 0x17009E49 RID: 40521
		// (get) Token: 0x0601EA55 RID: 125525 RVA: 0x00A891EF File Offset: 0x00A873EF
		public override string Description
		{
			get
			{
				return "Updates sync CoAuthMinimumProtocolVersionsV5 setting.";
			}
		}

		// Token: 0x0601EA56 RID: 125526 RVA: 0x00A891F6 File Offset: 0x00A873F6
		public override void Upgrade()
		{
		}
	}
}
