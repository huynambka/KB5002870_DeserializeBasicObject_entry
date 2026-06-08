using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003276 RID: 12918
	[TargetSchemaVersion("16.0.25.0")]
	internal class UpdateMaxScanFileSize : SPWebServiceAction
	{
		// Token: 0x17009E0C RID: 40460
		// (get) Token: 0x0601E992 RID: 125330 RVA: 0x00A87CBF File Offset: 0x00A85EBF
		public override string Description
		{
			get
			{
				return "Update MaxScanFileSize in Antivirus Settings.";
			}
		}

		// Token: 0x0601E993 RID: 125331 RVA: 0x00A87CC6 File Offset: 0x00A85EC6
		public override void Upgrade()
		{
		}
	}
}
