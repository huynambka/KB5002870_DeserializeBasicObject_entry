using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D4 RID: 12756
	[TargetSchemaVersion("16.0.15.0")]
	internal class TurnOffHealthAnalyzerRules : SPFarmAction
	{
		// Token: 0x17009D4A RID: 40266
		// (get) Token: 0x0601E735 RID: 124725 RVA: 0x00A7CD47 File Offset: 0x00A7AF47
		public override string Description
		{
			get
			{
				return "Turn off Health Analyzer Rules with type DatabaseUpgradeRecommended, AdminAccountsUsedAsProcessIdentities and DatabasesAreOnAppServers";
			}
		}

		// Token: 0x0601E736 RID: 124726 RVA: 0x00A7CD50 File Offset: 0x00A7AF50
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			base.Log.InfoTag(24515015U, "Turn off Health Analyzer Rules with type DatabaseUpgradeRecommended, AdminAccountsUsedAsProcessIdentities and DatabasesAreOnAppServers starts");
			this.TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabaseUpgradeRecommended", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Daily, SPHealthCheckScope.Any, false);
			this.TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.AdminAccountsUsedAsProcessIdentities", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Daily, SPHealthCheckScope.All, false);
			this.TurnOffHealthAnalyzerRule("Microsoft.SharePoint.Administration.Health.DatabasesAreOnAppServers", "Microsoft.SharePoint.Health", SPHealthCheckSchedule.Weekly, SPHealthCheckScope.All, false);
		}

		// Token: 0x0601E737 RID: 124727 RVA: 0x00A7CDC4 File Offset: 0x00A7AFC4
		private void TurnOffHealthAnalyzerRule(string className, string dllName, SPHealthCheckSchedule schedule, SPHealthCheckScope scope, bool autoRepair)
		{
			base.Log.InfoTag(24515016U, "Turn off Health Analyzer Rule summary with type '{0}' starts", new object[] { className });
			string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", new object[] { className, dllName, "16.0.0.0", "71e9bce111e9429c" });
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
			try
			{
				SPHealthRulesList local = SPHealthRulesList.Local;
				SPListItemCollection items = local.GetItems(spquery);
				if (items.Count == 0)
				{
					base.Log.InfoTag(24515017U, "Health Analyzer Rule with type {0} does not exist.", new object[] { className });
				}
				else
				{
					SPListItem splistItem = items[0];
					if ((string)splistItem["HealthRuleSchedule"] == SPHealthAnalyzer.GetLocalizedSchedule(schedule) && (string)splistItem["HealthRuleScope"] == SPHealthAnalyzer.GetLocalizedScope(scope) && (bool)splistItem["HealthRuleAutoRepairEnabled"] == autoRepair)
					{
						splistItem["HealthRuleCheckEnabled"] = false;
					}
					splistItem.Update();
					base.Log.InfoTag(24515018U, "Turn off Health Analyzer Rule with type {0} succeeds.", new object[] { className });
				}
			}
			catch (InvalidOperationException ex)
			{
				base.Log.ErrorTag(24515019U, "Can not get Health Analyzer Rule local list. [Exception={0}]", new object[] { ex.ToString() });
				throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotTurnOffHARulesException", new object[0]));
			}
		}
	}
}
