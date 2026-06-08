using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CE RID: 12750
	[TargetSchemaVersion("16.0.9.0")]
	internal class RunRoleComplianceHealthRule : SPFarmAction
	{
		// Token: 0x17009D40 RID: 40256
		// (get) Token: 0x0601E721 RID: 124705 RVA: 0x00A7CAE2 File Offset: 0x00A7ACE2
		public override string Description
		{
			get
			{
				return "Run ServerRoleComplianceHealthRule check.";
			}
		}

		// Token: 0x0601E722 RID: 124706 RVA: 0x00A7CAEC File Offset: 0x00A7ACEC
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				SPIncomingEmailService value = base.Farm.Services.GetValue<SPIncomingEmailService>();
				value.AutoProvision = true;
				value.Update();
				string text = "Microsoft.SharePoint.Administration.Health.ServerRoleCompliance, Microsoft.SharePoint.Health, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				SPQuery spquery = new SPQuery();
				spquery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
				using (SPHealthRulesList local = SPHealthRulesList.Local)
				{
					SPListItemCollection items = local.GetItems(spquery);
					int count = items.Count;
					if (count == 0)
					{
						base.Log.ErrorTag(18940576U, string.Format(CultureInfo.InvariantCulture, "The Health Analysis Rule with type ServerRoleCompliance is not found.", new object[0]));
					}
					else if (count > 1)
					{
						base.Log.ErrorTag(18940577U, string.Format(CultureInfo.InvariantCulture, "There are multiple Health Analysis Rules with type ServerRoleCompliance.", new object[0]));
					}
					else
					{
						SPListItem splistItem = items[0];
						if ((bool)splistItem["HealthRuleCheckEnabled"] && (bool)splistItem["HealthRuleAutoRepairEnabled"])
						{
							SPHealthAnalyzerSingleRuleJobDefinition.Ensure(new RuleExecutionParameters
							{
								ClassName = text,
								RepairErrorsAutomatically = true,
								RuleListItemUrl = local.GenerateDisplayFormUrlForItem(splistItem.ID)
							}, SPHealthCheckScope.All, typeof(SPTimerService));
						}
						base.Log.InfoTag(18940578U, "Run the ServerRoleCompliance health rule successfully");
					}
				}
			}
		}
	}
}
