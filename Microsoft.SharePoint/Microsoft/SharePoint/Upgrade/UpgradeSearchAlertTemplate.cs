using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C1 RID: 12737
	[TargetSchemaVersion("4.0.9.0")]
	internal sealed class UpgradeSearchAlertTemplate : SPFarmAction
	{
		// Token: 0x17009D2D RID: 40237
		// (get) Token: 0x0601E6F0 RID: 124656 RVA: 0x00A7B73C File Offset: 0x00A7993C
		public override string Description
		{
			get
			{
				return "Upgrade the search alert template.";
			}
		}

		// Token: 0x0601E6F1 RID: 124657 RVA: 0x00A7B744 File Offset: 0x00A79944
		public override void Upgrade()
		{
			base.Log.DebugTag(2458372U, "Starting UpgradeSearchAlertTemplate Upgrade");
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(contentService);
				SPAlertTemplate value = spalertTemplateCollection.GetValue<SPAlertTemplate>(UpgradeSearchAlertTemplate._searchTemplateName);
				if (value != null)
				{
					base.Log.DebugTag(2458373U, "Updating the search alert template.");
					string text = value.Xml.Replace("$Resources:searchadmin", "$Resources:Microsoft.Office.Server.Search");
					if (string.Compare(value.Xml, text, StringComparison.OrdinalIgnoreCase) != 0)
					{
						value.Xml = text;
						value.Update(true);
					}
				}
			}
			base.Log.DebugTag(2458374U, "Finished UpgradeSearchAlertTemplate Upgrade");
		}

		// Token: 0x0401930E RID: 103182
		internal static string _searchTemplateName = "OSS.Search";
	}
}
