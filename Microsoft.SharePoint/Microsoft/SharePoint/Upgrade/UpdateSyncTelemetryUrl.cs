using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B7 RID: 12983
	[TargetSchemaVersion("16.0.42.0")]
	internal class UpdateSyncTelemetryUrl : SPWebApplicationAction
	{
		// Token: 0x17009E48 RID: 40520
		// (get) Token: 0x0601EA52 RID: 125522 RVA: 0x00A891DE File Offset: 0x00A873DE
		public override string Description
		{
			get
			{
				return "Updates sync TelemetryUrl setting.";
			}
		}

		// Token: 0x0601EA53 RID: 125523 RVA: 0x00A891E5 File Offset: 0x00A873E5
		public override void Upgrade()
		{
		}
	}
}
