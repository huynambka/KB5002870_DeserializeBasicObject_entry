using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class RunRoleComplianceHealthRule : SPFarmAction
{
	public override string Description => "Run ServerRoleComplianceHealthRule check.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			return;
		}
		SPIncomingEmailService value = base.Farm.Services.GetValue<SPIncomingEmailService>();
		value.AutoProvision = true;
		value.Update();
		string text = "Microsoft.SharePoint.Administration.Health.ServerRoleCompliance, Microsoft.SharePoint.Health, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
		using SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local;
		SPListItemCollection items = sPHealthRulesList.GetItems(sPQuery);
		int count = items.Count;
		if (count == 0)
		{
			base.Log.ErrorTag(18940576u, string.Format(CultureInfo.InvariantCulture, "The Health Analysis Rule with type ServerRoleCompliance is not found."));
			return;
		}
		if (count > 1)
		{
			base.Log.ErrorTag(18940577u, string.Format(CultureInfo.InvariantCulture, "There are multiple Health Analysis Rules with type ServerRoleCompliance."));
			return;
		}
		SPListItem sPListItem = items[0];
		if ((bool)sPListItem["HealthRuleCheckEnabled"] && (bool)sPListItem["HealthRuleAutoRepairEnabled"])
		{
			RuleExecutionParameters ruleExecutionParameters = new RuleExecutionParameters();
			ruleExecutionParameters.ClassName = text;
			ruleExecutionParameters.RepairErrorsAutomatically = true;
			ruleExecutionParameters.RuleListItemUrl = sPHealthRulesList.GenerateDisplayFormUrlForItem(sPListItem.ID);
			SPHealthAnalyzerSingleRuleJobDefinition.Ensure(ruleExecutionParameters, SPHealthCheckScope.All, typeof(SPTimerService));
		}
		base.Log.InfoTag(18940578u, "Run the ServerRoleCompliance health rule successfully");
	}
}
