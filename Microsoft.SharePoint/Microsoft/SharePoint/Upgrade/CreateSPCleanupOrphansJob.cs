using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A5 RID: 12965
	[TargetSchemaVersion("16.0.24.0")]
	internal class CreateSPCleanupOrphansJob : SPWebApplicationAction
	{
		// Token: 0x17009E36 RID: 40502
		// (get) Token: 0x0601EA1B RID: 125467 RVA: 0x00A88FA4 File Offset: 0x00A871A4
		public override string Description
		{
			get
			{
				return "Create SPCleanupOrphans timer job.";
			}
		}

		// Token: 0x0601EA1C RID: 125468 RVA: 0x00A88FAB File Offset: 0x00A871AB
		public override void Upgrade()
		{
		}
	}
}
