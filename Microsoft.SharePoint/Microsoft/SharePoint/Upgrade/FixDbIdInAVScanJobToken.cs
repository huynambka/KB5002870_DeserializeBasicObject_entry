using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B5 RID: 12725
	[TargetSchemaVersion("16.0.3.0")]
	internal class FixDbIdInAVScanJobToken : SPContentDatabaseAction2
	{
		// Token: 0x17009D20 RID: 40224
		// (get) Token: 0x0601E6C5 RID: 124613 RVA: 0x00A7A674 File Offset: 0x00A78874
		public override string Description
		{
			get
			{
				return "Fixes the DB Id in the AV Scan job token";
			}
		}

		// Token: 0x0601E6C6 RID: 124614 RVA: 0x00A7A67B File Offset: 0x00A7887B
		public override void Upgrade()
		{
			SPDocumentChangeProcessingJob.FixChangeToken<SPAntivirusScanningChangeJob>(base.ContentDatabase);
		}
	}
}
