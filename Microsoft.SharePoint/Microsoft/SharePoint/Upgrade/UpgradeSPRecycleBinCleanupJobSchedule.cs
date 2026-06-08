using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A4 RID: 12964
	[TargetSchemaVersion("16.0.23.0")]
	internal class UpgradeSPRecycleBinCleanupJobSchedule : SPWebApplicationAction
	{
		// Token: 0x17009E35 RID: 40501
		// (get) Token: 0x0601EA18 RID: 125464 RVA: 0x00A88F47 File Offset: 0x00A87147
		public override string Description
		{
			get
			{
				return "Upgrade SPRecycleBinCleanupJob Schedule to daily.";
			}
		}

		// Token: 0x0601EA19 RID: 125465 RVA: 0x00A88F50 File Offset: 0x00A87150
		public override void Upgrade()
		{
			if (SPGlobal.IsSPO)
			{
				return;
			}
			SPRecycleBinCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPRecycleBinCleanupJobDefinition>("job-recycle-bin-cleanup");
			if (value != null)
			{
				string text = "daily at 00:00:00";
				value.Schedule = SPSchedule.FromString(text);
				value.Update();
			}
		}
	}
}
