using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E4 RID: 12772
	[TargetSchemaVersion("16.0.26.5")]
	internal class EnsureMachineKeyRotationTimerJob : SPFarmAction
	{
		// Token: 0x17009D5E RID: 40286
		// (get) Token: 0x0601E76B RID: 124779 RVA: 0x00A7D8AC File Offset: 0x00A7BAAC
		public override string Description
		{
			get
			{
				return "Ensure farm level default timer jobs (job-config-machine-key-rotation) have been created.";
			}
		}

		// Token: 0x0601E76C RID: 124780 RVA: 0x00A7D8B3 File Offset: 0x00A7BAB3
		public override void Upgrade()
		{
			base.Farm.TimerService.EnsureDefaultJobs();
		}
	}
}
