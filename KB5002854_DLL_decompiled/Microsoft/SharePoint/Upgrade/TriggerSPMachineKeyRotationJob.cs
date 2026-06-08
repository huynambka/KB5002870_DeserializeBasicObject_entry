using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.6", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class TriggerSPMachineKeyRotationJob : SPFarmAction
{
	public override string Description => "Trigger Machine Key Rotation Job to rotate machine key every time when running PSConfig";

	public override void Upgrade()
	{
		try
		{
			SPJobDefinition sPJobDefinition = (SPJobDefinition)base.Farm.TimerService.JobDefinitions.GetValue(typeof(SPMachineKeyRotationJobDefinition), "job-config-machine-key-rotation");
			if (sPJobDefinition != null)
			{
				sPJobDefinition.RunNow();
				base.Log.InfoTag(504965085u, "Trigger Machine Key Rotation Job successfully");
			}
			else
			{
				base.Log.InfoTag(504965084u, "Can not find existing Machine Key Rotation Job. Please check and trigger this job manully");
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(504965083u, "Can not trigger Machine Key Rotation Job. [Exception={0}]", ex.ToString());
		}
	}
}
