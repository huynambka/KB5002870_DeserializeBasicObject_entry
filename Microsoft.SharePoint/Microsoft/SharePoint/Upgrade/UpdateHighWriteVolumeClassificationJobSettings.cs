using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B6 RID: 12982
	[TargetSchemaVersion("16.0.41.0")]
	internal class UpdateHighWriteVolumeClassificationJobSettings : SPWebApplicationAction
	{
		// Token: 0x17009E47 RID: 40519
		// (get) Token: 0x0601EA4F RID: 125519 RVA: 0x00A891CD File Offset: 0x00A873CD
		public override string Description
		{
			get
			{
				return "Updates the settings for high volume classification job.";
			}
		}

		// Token: 0x0601EA50 RID: 125520 RVA: 0x00A891D4 File Offset: 0x00A873D4
		public override void Upgrade()
		{
		}
	}
}
