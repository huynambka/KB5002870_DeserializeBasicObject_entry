using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.12.0")]
internal class RemoveSPUsageSettings : SPWebApplicationAction
{
	public override string Description => "Removes all legacy usage objects/settings from previous version.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458722u, "Getting SPWebApplication object.");
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (null == wssWebApplication)
		{
			throw new SPUpgradeException("Can't ensure removal of usage settings because this.WssWebApplication is null.");
		}
		base.Log.InfoTag(2458723u, "Getting usage analysis job definition...");
		SPUsageAnalysisJobDefinition value = wssWebApplication.JobDefinitions.GetValue<SPUsageAnalysisJobDefinition>("job-usage-analysis");
		if (value != null)
		{
			base.Log.InfoTag(2458752u, "Deleting usage analysis job definition...");
			value.Delete();
			base.Log.InfoTag(2458753u, "Deleted usage analysis job definition successfully.");
		}
		else
		{
			base.Log.InfoTag(2458754u, "Current web application doesn't have usage an analysis job definition.");
		}
	}
}
