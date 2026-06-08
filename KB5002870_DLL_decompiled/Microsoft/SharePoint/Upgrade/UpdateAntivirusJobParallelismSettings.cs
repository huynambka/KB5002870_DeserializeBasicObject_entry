using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class UpdateAntivirusJobParallelismSettings : SPWebApplicationAction
{
	public override string Description => "Updates the parallelism related setting of incremental antivirus scanning job";

	public override void Upgrade()
	{
		if (!SPGlobal.IsSPO)
		{
			return;
		}
		IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>.GetJobNames("job-antivirus-scanchange", 1);
		SPWebApplication wssWebApplication = base.WssWebApplication;
		foreach (string item in jobNames)
		{
			SPAntivirusScanningChangeJob value = wssWebApplication.JobDefinitions.GetValue<SPAntivirusScanningChangeJob>(item);
			if (value != null)
			{
				base.Log.DebugTag(8935429u, "Begin updating " + item);
				value.GetSettings(out var isDisabled, out var schedule, out var jobRuntime);
				value.IsDisabled = isDisabled;
				value.Schedule = schedule;
				value.JobRunTime = jobRuntime;
				value.Update();
				base.Log.DebugTag(8935430u, "End updating " + item);
			}
		}
	}
}
