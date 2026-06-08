using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B8 RID: 12728
	[TargetSchemaVersion("16.0.6.0")]
	internal class FixDbIdInHVAVScanJobToken : SPContentDatabaseAction2
	{
		// Token: 0x17009D23 RID: 40227
		// (get) Token: 0x0601E6CF RID: 124623 RVA: 0x00A7A91A File Offset: 0x00A78B1A
		public override string Description
		{
			get
			{
				return "Fixes the DB Id in the HighVolume AV Scan job token";
			}
		}

		// Token: 0x0601E6D0 RID: 124624 RVA: 0x00A7A921 File Offset: 0x00A78B21
		public override void Upgrade()
		{
			SPDocumentChangeProcessingJob.FixChangeToken<SPHighVolumeWriteAntivirusIncJob>(base.ContentDatabase);
		}
	}
}
