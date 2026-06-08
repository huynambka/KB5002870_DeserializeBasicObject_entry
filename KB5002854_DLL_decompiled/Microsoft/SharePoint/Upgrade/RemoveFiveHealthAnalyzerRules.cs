using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.17.0")]
internal class RemoveFiveHealthAnalyzerRules : SPFarmAction
{
	public override string Description => "Remove Health Analyzer Rules with type DatabaseCanBeShrinked, AlternateAccessMappingsHaveNotBeenConfigured, UserProfileLeadersExplicitlyAssignedHealthRule, UserProfileMySiteHostDedicatedWebAppHealthRule, CrawlStoresMayBeFragmented.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		RemoveHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabaseCanBeShrinked", "Microsoft.SharePoint.Health");
		RemoveHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.AlternateAccessMappingsHaveNotBeenConfigured", "Microsoft.SharePoint.Health");
		RemoveHealthAnalyzerRule("Microsoft.Office.Server.Administration.UserProfileLeadersExplicitlyAssignedHealthRule", "Microsoft.Office.Server.UserProfiles");
		RemoveHealthAnalyzerRule("Microsoft.Office.Server.Administration.UserProfileMySiteHostDedicatedWebAppHealthRule", "Microsoft.Office.Server.UserProfiles");
		RemoveHealthAnalyzerRule("Microsoft.Office.Server.Search.Administration.Health.CrawlStoresMayBeFragmented", "Microsoft.Office.Server.Search");
	}

	private void RemoveHealthAnalyzerRule(string className, string dllName)
	{
		base.Log.InfoTag(24757779u, "Remove Health Analyzer Rule with type '{0}' starts", className);
		string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", className, dllName, "16.0.0.0", "71e9bce111e9429c");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
		try
		{
			SPHealthRulesList local = SPHealthRulesList.Local;
			SPListItemCollection items = local.GetItems(sPQuery);
			if (items.Count == 0)
			{
				base.Log.InfoTag(24757780u, "Health Analyzer Rule with type '{0}' does not exist.", className);
				return;
			}
			for (int i = 0; i < items.Count; i++)
			{
				items[i].Delete();
			}
			base.Log.InfoTag(24757781u, "Remove Health Analyzer Rule with type '{0}' succeeds.", className);
		}
		catch (InvalidOperationException ex)
		{
			base.Log.ErrorTag(24757782u, "Can not get Health Analyzer Rule local list. [Exception={0}]", ex.ToString());
			throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotRemoveHealthAnalyzerRulesException"));
		}
	}
}
