using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class RewordHARuleSummary : SPFarmAction
{
	public override string Description => "Reword the summary of Health Analyzer Rules with type HealthRulesHaveNoMatchingTimerJob and DatabasesAreOnAppServers.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		ChangeSummary("Microsoft.SharePoint.Administration.Health.HealthRulesHaveNoMatchingTimerJob", "Microsoft.SharePoint.Health", SPResource.GetString("HealthRule_Summary_HealthRulesDoNotHaveMatchingTimerJobs"));
		ChangeSummary("Microsoft.SharePoint.Administration.Health.DatabasesAreOnAppServers", "Microsoft.SharePoint.Health", SPResource.GetString("HealthRule_Summary_DatabasesAreOnAppServers"));
	}

	private void ChangeSummary(string className, string dllName, string summary)
	{
		base.Log.InfoTag(24679010u, "Reword Health Analyzer Rule summary with type '{0}' starts", className);
		string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", className, dllName, "16.0.0.0", "71e9bce111e9429c");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
		try
		{
			SPHealthRulesList local = SPHealthRulesList.Local;
			SPListItemCollection items = local.GetItems(sPQuery);
			if (items.Count == 0)
			{
				base.Log.InfoTag(24679011u, "Health Analyzer Rule with type '{0}' does not exist.", className);
				return;
			}
			SPListItem sPListItem = items[0];
			sPListItem["Title"] = summary;
			sPListItem.Update();
			base.Log.InfoTag(24679040u, "Reword Health Analyzer Rule summary with type '{0}' succeeds.", className);
		}
		catch (InvalidOperationException ex)
		{
			base.Log.ErrorTag(24679041u, "Can not get Health Analyzer Rule local list. [Exception={0}]", ex.ToString());
			throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotChangeHealthAnalyzerRulesSummaryException"));
		}
	}
}
