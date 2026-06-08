using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DE RID: 12766
	[TargetSchemaVersion("16.0.25.0")]
	internal sealed class UpdateHealthRuleContentDatabaseCorruption : SPFarmAction
	{
		// Token: 0x17009D58 RID: 40280
		// (get) Token: 0x0601E758 RID: 124760 RVA: 0x00A7D44F File Offset: 0x00A7B64F
		public override string Description
		{
			get
			{
				return "Update the health rule ContentDatabaseCorruption to run only on servers that host a content Web application.";
			}
		}

		// Token: 0x0601E759 RID: 124761 RVA: 0x00A7D458 File Offset: 0x00A7B658
		public override void Upgrade()
		{
			string text = string.Format("Microsoft.SharePoint.Administration.Health.ContentDatabaseCorruption, Microsoft.SharePoint.Health, Version={0}, Culture=neutral, PublicKeyToken={1}", "16.0.0.0", "71e9bce111e9429c");
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
			using (SPHealthRulesList local = SPHealthRulesList.Local)
			{
				SPListItemCollection items = local.GetItems(spquery);
				int count = items.Count;
				if (count == 0)
				{
					base.Log.InfoTag(39688401U, "The Health Analysis Rule with type ContentDatabaseCorruption is not found.");
				}
				else
				{
					if (count > 1)
					{
						base.Log.InfoTag(39688402U, "Found multiple Health Analysis Rules with type ContentDatabaseCorruption. Only the first one will be upgraded.");
					}
					SPListItem splistItem = items[0];
					splistItem["HealthRuleService"] = typeof(SPWebService);
					splistItem.Update();
					base.Log.InfoTag(39688403U, "Updated health rule ContentDatabaseCorruption.");
				}
			}
		}
	}
}
