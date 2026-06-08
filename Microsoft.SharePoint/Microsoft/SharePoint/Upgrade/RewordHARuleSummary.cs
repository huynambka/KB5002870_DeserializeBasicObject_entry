using System;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D5 RID: 12757
	[TargetSchemaVersion("16.0.16.0")]
	internal class RewordHARuleSummary : SPFarmAction
	{
		// Token: 0x17009D4B RID: 40267
		// (get) Token: 0x0601E739 RID: 124729 RVA: 0x00A7CF78 File Offset: 0x00A7B178
		public override string Description
		{
			get
			{
				return "Reword the summary of Health Analyzer Rules with type HealthRulesHaveNoMatchingTimerJob and DatabasesAreOnAppServers.";
			}
		}

		// Token: 0x0601E73A RID: 124730 RVA: 0x00A7CF80 File Offset: 0x00A7B180
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			this.ChangeSummary("Microsoft.SharePoint.Administration.Health.HealthRulesHaveNoMatchingTimerJob", "Microsoft.SharePoint.Health", SPResource.GetString("HealthRule_Summary_HealthRulesDoNotHaveMatchingTimerJobs", new object[0]));
			this.ChangeSummary("Microsoft.SharePoint.Administration.Health.DatabasesAreOnAppServers", "Microsoft.SharePoint.Health", SPResource.GetString("HealthRule_Summary_DatabasesAreOnAppServers", new object[0]));
		}

		// Token: 0x0601E73B RID: 124731 RVA: 0x00A7CFE8 File Offset: 0x00A7B1E8
		private void ChangeSummary(string className, string dllName, string summary)
		{
			base.Log.InfoTag(24679010U, "Reword Health Analyzer Rule summary with type '{0}' starts", new object[] { className });
			string text = string.Format("{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", new object[] { className, dllName, "16.0.0.0", "71e9bce111e9429c" });
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
			try
			{
				SPHealthRulesList local = SPHealthRulesList.Local;
				SPListItemCollection items = local.GetItems(spquery);
				if (items.Count == 0)
				{
					base.Log.InfoTag(24679011U, "Health Analyzer Rule with type '{0}' does not exist.", new object[] { className });
				}
				else
				{
					SPListItem splistItem = items[0];
					splistItem["Title"] = summary;
					splistItem.Update();
					base.Log.InfoTag(24679040U, "Reword Health Analyzer Rule summary with type '{0}' succeeds.", new object[] { className });
				}
			}
			catch (InvalidOperationException ex)
			{
				base.Log.ErrorTag(24679041U, "Can not get Health Analyzer Rule local list. [Exception={0}]", new object[] { ex.ToString() });
				throw new SPUpgradeException(SPResource.GetString("SPUpgradeCannotChangeHealthAnalyzerRulesSummaryException", new object[0]));
			}
		}
	}
}
