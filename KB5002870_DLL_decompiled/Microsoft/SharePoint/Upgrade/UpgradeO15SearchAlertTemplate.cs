using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal sealed class UpgradeO15SearchAlertTemplate : SPFarmAction
{
	internal static string _searchTemplateName = "OSS.Search";

	internal static string _strDeliveryChannelsXml = "\r\n                </EventTypes>\r\n                <DeliveryChannels VisibleChannels=\"0x1\" SelectedChannel=\"0x1\"/>";

	public override string Description => "Upgrade the search alert template used in O15 wave.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458401u, "Starting UpgradeO15SearchAlertTemplate upgrade action");
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection(contentService);
			SPAlertTemplate value = sPAlertTemplateCollection.GetValue<SPAlertTemplate>(_searchTemplateName);
			if (value != null)
			{
				base.Log.DebugTag(2458402u, "Updating the search alert template.");
				string text = value.Xml.Replace("0x3", "0xFFFFFFFF");
				if (!text.Contains(_strDeliveryChannelsXml))
				{
					text = text.Replace("</EventTypes>", _strDeliveryChannelsXml);
				}
				if (string.Compare(value.Xml, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					value.Xml = text;
					value.Update(ensure: true);
				}
			}
		}
		base.Log.DebugTag(2458403u, "Finished UpgradeO15SearchAlertTemplate Upgrade");
	}
}
