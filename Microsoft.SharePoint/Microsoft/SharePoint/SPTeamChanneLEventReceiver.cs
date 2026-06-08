using System;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020016AE RID: 5806
	internal class SPTeamChanneLEventReceiver : SPItemEventReceiver
	{
		// Token: 0x0600EC51 RID: 60497 RVA: 0x005C799C File Offset: 0x005C5B9C
		public override void ItemDeleting(SPItemEventProperties properties)
		{
			SPTeamChanneLEventReceiver.PreventModifyTeamChannel(properties);
		}

		// Token: 0x0600EC52 RID: 60498 RVA: 0x005C79A4 File Offset: 0x005C5BA4
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			SPTeamChanneLEventReceiver.PreventModifyTeamChannel(properties);
		}

		// Token: 0x0600EC53 RID: 60499 RVA: 0x005C79AC File Offset: 0x005C5BAC
		private static void PreventModifyTeamChannel(SPItemEventProperties properties)
		{
			if (SPKillSwitch.IsActivated(SPTeamChanneLEventReceiver.s_guidPreventModifyTeamChannelKillSwitch, "03/31/2018", "PreventModifyTeamChannelKillSwitch"))
			{
				return;
			}
			if (properties.BeforeProperties != null)
			{
				string text = properties.BeforeProperties["vti_progid"] as string;
				if (text != SPTeamChannelManager.TeamChannelProgId)
				{
					return;
				}
			}
			SPListItem listItem = properties.ListItem;
			if (listItem != null && listItem.Folder != null && SPTeamChannelManager.IsTeamChannel(listItem.Folder))
			{
				string text2 = string.Empty;
				if (!string.IsNullOrEmpty(properties.AppPrincipalName))
				{
					text2 = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(properties.AppPrincipalName);
				}
				if (!SPTeamChanneLEventReceiver.TeamUserAgentRegex.IsMatch(properties.UserAgent) && text2 != "6B4B7FB3-0CD3-406A-85D0-4E4DBB1C4A66" && text2 != "5e3ce6c0-2b1f-4285-8d4b-75ee78787346" && text2 != "1fec8e78-bce4-4aaf-ab1b-5451cc387264" && text2 != "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe" && text2 != "1fad979e-7ec8-496d-8aac-f29723d29d61")
				{
					properties.Status = SPEventReceiverStatus.CancelWithError;
					properties.ErrorMessage = SPResource.GetString("TeamChannel_UpdateDenied", new object[0]);
				}
			}
		}

		// Token: 0x0400946F RID: 37999
		private const string s_teamDevAppId = "1fad979e-7ec8-496d-8aac-f29723d29d61";

		// Token: 0x04009470 RID: 38000
		private static readonly Regex TeamUserAgentRegex = new Regex("/Teams\\/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+)).* Electron\\/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+))/");

		// Token: 0x04009471 RID: 38001
		private static Guid s_guidPreventModifyTeamChannelKillSwitch = new Guid("{662D7BAF-3D70-41EE-8B6E-4C14313AD628}");
	}
}
