using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E5 RID: 12773
	[TargetSchemaVersion("16.0.26.6", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class TriggerSPMachineKeyRotationJob : SPFarmAction
	{
		// Token: 0x17009D5F RID: 40287
		// (get) Token: 0x0601E76E RID: 124782 RVA: 0x00A7D8CD File Offset: 0x00A7BACD
		public override string Description
		{
			get
			{
				return "Trigger Machine Key Rotation Job to rotate machine key every time when running PSConfig";
			}
		}

		// Token: 0x0601E76F RID: 124783 RVA: 0x00A7D8D4 File Offset: 0x00A7BAD4
		public override void Upgrade()
		{
			try
			{
				SPJobDefinition spjobDefinition = (SPJobDefinition)base.Farm.TimerService.JobDefinitions.GetValue(typeof(SPMachineKeyRotationJobDefinition), "job-config-machine-key-rotation");
				if (spjobDefinition != null)
				{
					spjobDefinition.RunNow();
					base.Log.InfoTag(504965085U, "Trigger Machine Key Rotation Job successfully");
				}
				else
				{
					base.Log.InfoTag(504965084U, "Can not find existing Machine Key Rotation Job. Please check and trigger this job manully");
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(504965083U, "Can not trigger Machine Key Rotation Job. [Exception={0}]", new object[] { ex.ToString() });
			}
		}
	}
}
