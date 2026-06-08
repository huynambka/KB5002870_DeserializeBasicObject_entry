using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D6 RID: 12758
	[TargetSchemaVersion("16.0.17.0")]
	internal class RemoveFiveHealthAnalyzerRules : SPFarmAction
	{
		// Token: 0x17009D4C RID: 40268
		// (get) Token: 0x0601E73D RID: 124733 RVA: 0x00A7D144 File Offset: 0x00A7B344
		public override string Description
		{
			get
			{
				return "Remove Health Analyzer Rules with type DatabaseCanBeShrinked, AlternateAccessMappingsHaveNotBeenConfigured, UserProfileLeadersExplicitlyAssignedHealthRule, UserProfileMySiteHostDedicatedWebAppHealthRule, CrawlStoresMayBeFragmented.";
			}
		}

		// Token: 0x0601E73E RID: 124734 RVA: 0x00A7D14C File Offset: 0x00A7B34C
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			this.RemoveHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabaseCanBeShrinked", "Microsoft.SharePoint.Health");
			this.RemoveHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.AlternateAccessMappingsHaveNotBeenConfigured", "Microsoft.SharePoint.Health");
			this.RemoveHealthAnalyzerRule("Microsoft.Office.Server.Administration.UserProfileLeadersExplicitlyAssignedHealthRule", "Microsoft.Office.Server.UserProfiles");
			this.RemoveHealthAnalyzerRule("Microsoft.Office.Server.Administration.UserProfileMySiteHostDedicatedWebAppHealthRule", "Microsoft.Office.Server.UserProfiles");
			this.RemoveHealthAnalyzerRule("Microsoft.Office.Server.Search.Administration.Health.CrawlStoresMayBeFragmented", "Microsoft.Office.Server.Search");
		}

		// Token: 0x0601E73F RID: 124735 RVA: 0x00A7D1C4 File Offset: 0x00A7B3C4
		private void RemoveHealthAnalyzerRule(string className, string dllName)
		{
			base.Log.InfoTag(24757779U, "Remove Health Analyzer Rule with type '{0}' starts", new object[] { className });
			string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", new object[] { className, dllName, "16.0.0.0", "71e9bce111e9429c" });
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
			try
			{
				SPHealthRulesList local = SPHealthRulesList.Local;
				SPListItemCollection items = local.GetItems(spquery);
				if (items.Count == 0)
				{
					base.Log.InfoTag(24757780U, "Health Analyzer Rule with type '{0}' does not exist.", new object[] { className });
				}
				else
				{
					for (int i = 0; i < items.Count; i++)
					{
						items[i].Delete();
					}
					base.Log.InfoTag(24757781U, "Remove Health Analyzer Rule with type '{0}' succeeds.", new object[] { className });
				}
			}
			catch (InvalidOperationException ex)
			{
				base.Log.ErrorTag(24757782U, "Can not get Health Analyzer Rule local list. [Exception={0}]", new object[] { ex.ToString() });
				throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotRemoveHealthAnalyzerRulesException", new object[0]));
			}
		}
	}
}
