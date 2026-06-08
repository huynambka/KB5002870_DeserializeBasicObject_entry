using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.9.0")]
internal sealed class UpgradeSearchAlertTemplate : SPFarmAction
{
	internal static string _searchTemplateName = "OSS.Search";

	public override string Description => "Upgrade the search alert template.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458372u, "Starting UpgradeSearchAlertTemplate Upgrade");
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection(contentService);
			SPAlertTemplate value = sPAlertTemplateCollection.GetValue<SPAlertTemplate>(_searchTemplateName);
			if (value != null)
			{
				base.Log.DebugTag(2458373u, "Updating the search alert template.");
				string text = value.Xml.Replace("$Resources:searchadmin", "$Resources:Microsoft.Office.Server.Search");
				if (string.Compare(value.Xml, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					value.Xml = text;
					value.Update(ensure: true);
				}
			}
		}
		base.Log.DebugTag(2458374u, "Finished UpgradeSearchAlertTemplate Upgrade");
	}
}
