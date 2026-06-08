using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.15.0")]
internal class TurnOffHealthAnalyzerRules : SPFarmAction
{
	public override string Description => "Turn off Health Analyzer Rules with type DatabaseUpgradeRecommended, AdminAccountsUsedAsProcessIdentities and DatabasesAreOnAppServers";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		base.Log.InfoTag(24515015u, "Turn off Health Analyzer Rules with type DatabaseUpgradeRecommended, AdminAccountsUsedAsProcessIdentities and DatabasesAreOnAppServers starts");
		TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabaseUpgradeRecommended", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Daily, SPHealthCheckScope.Any, autoRepair: false);
		TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.AdminAccountsUsedAsProcessIdentities", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Daily, SPHealthCheckScope.All, autoRepair: false);
		TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabasesAreOnAppServers", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Weekly, SPHealthCheckScope.All, autoRepair: false);
	}

	private void TurnOffHealthAnalyzerRule(string className, string dllName, SPHealthCheckSchedule schedule, SPHealthCheckScope scope, bool autoRepair)
	{
		base.Log.InfoTag(24515016u, "Turn off Health Analyzer Rule summary with type '{0}' starts", className);
		string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", className, dllName, "16.0.0.0", "71e9bce111e9429c");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
		try
		{
			SPHealthRulesList local = SPHealthRulesList.Local;
			SPListItemCollection items = local.GetItems(sPQuery);
			if (items.Count == 0)
			{
				base.Log.InfoTag(24515017u, "Health Analyzer Rule with type {0} does not exist.", className);
				return;
			}
			SPListItem sPListItem = items[0];
			if ((string)sPListItem["HealthRuleSchedule"] == SPHealthAnalyzer.GetLocalizedSchedule(schedule) && (string)sPListItem["HealthRuleScope"] == SPHealthAnalyzer.GetLocalizedScope(scope) && (bool)sPListItem["HealthRuleAutoRepairEnabled"] == autoRepair)
			{
				sPListItem["HealthRuleCheckEnabled"] = false;
			}
			sPListItem.Update();
			base.Log.InfoTag(24515018u, "Turn off Health Analyzer Rule with type {0} succeeds.", className);
		}
		catch (InvalidOperationException ex)
		{
			base.Log.ErrorTag(24515019u, "Can not get Health Analyzer Rule local list. [Exception={0}]", ex.ToString());
			throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotTurnOffHARulesException"));
		}
	}
}
