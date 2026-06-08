using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C7 RID: 12743
	[TargetSchemaVersion("15.0.1.0")]
	internal sealed class UpgradeO15SearchAlertTemplate : SPFarmAction
	{
		// Token: 0x17009D33 RID: 40243
		// (get) Token: 0x0601E706 RID: 124678 RVA: 0x00A7C0BF File Offset: 0x00A7A2BF
		public override string Description
		{
			get
			{
				return "Upgrade the search alert template used in O15 wave.";
			}
		}

		// Token: 0x0601E707 RID: 124679 RVA: 0x00A7C0C8 File Offset: 0x00A7A2C8
		public override void Upgrade()
		{
			base.Log.DebugTag(2458401U, "Starting UpgradeO15SearchAlertTemplate upgrade action");
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(contentService);
				SPAlertTemplate value = spalertTemplateCollection.GetValue<SPAlertTemplate>(UpgradeO15SearchAlertTemplate._searchTemplateName);
				if (value != null)
				{
					base.Log.DebugTag(2458402U, "Updating the search alert template.");
					string text = value.Xml.Replace("0x3", "0xFFFFFFFF");
					if (!text.Contains(UpgradeO15SearchAlertTemplate._strDeliveryChannelsXml))
					{
						text = text.Replace("</EventTypes>", UpgradeO15SearchAlertTemplate._strDeliveryChannelsXml);
					}
					if (string.Compare(value.Xml, text, StringComparison.OrdinalIgnoreCase) != 0)
					{
						value.Xml = text;
						value.Update(true);
					}
				}
			}
			base.Log.DebugTag(2458403U, "Finished UpgradeO15SearchAlertTemplate Upgrade");
		}

		// Token: 0x04019313 RID: 103187
		internal static string _searchTemplateName = "OSS.Search";

		// Token: 0x04019314 RID: 103188
		internal static string _strDeliveryChannelsXml = "\r\n                </EventTypes>\r\n                <DeliveryChannels VisibleChannels=\"0x1\" SelectedChannel=\"0x1\"/>";
	}
}
