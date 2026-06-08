using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class EnableFixSiteStorageMetricsJob : SPWebApplicationAction
{
	public override string Description => "Enable SPFixSiteStorageMetricsJobDefinition timer job.";

	public override void Upgrade()
	{
		SPFixSiteStorageMetricsJobDefinition sPFixSiteStorageMetricsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPFixSiteStorageMetricsJobDefinition>("job-fix-site-storage-metrics");
		if (sPFixSiteStorageMetricsJobDefinition == null)
		{
			sPFixSiteStorageMetricsJobDefinition = new SPFixSiteStorageMetricsJobDefinition("job-fix-site-storage-metrics", base.WssWebApplication);
		}
		sPFixSiteStorageMetricsJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
		sPFixSiteStorageMetricsJobDefinition.IsDisabled = false;
		sPFixSiteStorageMetricsJobDefinition.FetchLimit = 25L;
		sPFixSiteStorageMetricsJobDefinition.Update();
	}
}
