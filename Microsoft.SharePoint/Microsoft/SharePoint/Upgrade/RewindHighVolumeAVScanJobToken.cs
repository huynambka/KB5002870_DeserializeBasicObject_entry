using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B9 RID: 12729
	[TargetSchemaVersion("16.0.7.0")]
	internal class RewindHighVolumeAVScanJobToken : SPContentDatabaseAction2
	{
		// Token: 0x17009D24 RID: 40228
		// (get) Token: 0x0601E6D2 RID: 124626 RVA: 0x00A7A936 File Offset: 0x00A78B36
		public override string Description
		{
			get
			{
				return "Rewinds the HighVolume AV Scan job token";
			}
		}

		// Token: 0x0601E6D3 RID: 124627 RVA: 0x00A7A93D File Offset: 0x00A78B3D
		public override void Upgrade()
		{
			SPDocumentChangeProcessingJob.RewindJobProgress(base.ContentDatabase, SPDocumentChangeProcessingJob.GetUniqueTokenName<SPHighVolumeWriteAntivirusIncJob>(), SPDocumentChangeProcessingJob.GetUniqueTokenName<SPAntivirusScanningChangeJob>());
		}
	}
}
