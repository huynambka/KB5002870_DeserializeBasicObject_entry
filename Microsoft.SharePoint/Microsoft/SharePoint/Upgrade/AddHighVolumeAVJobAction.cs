using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AD RID: 12973
	[TargetSchemaVersion("16.0.32.0")]
	internal class AddHighVolumeAVJobAction : SPWebApplicationAction
	{
		// Token: 0x17009E3E RID: 40510
		// (get) Token: 0x0601EA33 RID: 125491 RVA: 0x00A890D3 File Offset: 0x00A872D3
		public override string Description
		{
			get
			{
				return "Creates/updates the SPHighVolumeWriteAntivirusJob";
			}
		}

		// Token: 0x0601EA34 RID: 125492 RVA: 0x00A890DA File Offset: 0x00A872DA
		public override void Upgrade()
		{
		}
	}
}
