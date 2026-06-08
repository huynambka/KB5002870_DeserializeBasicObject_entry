using System;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class SPTeamChanneLEventReceiver : SPItemEventReceiver
{
	private const string s_teamDevAppId = "1fad979e-7ec8-496d-8aac-f29723d29d61";

	private static readonly Regex TeamUserAgentRegex = new Regex("/Teams\\/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+)).* Electron\\/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+))/");

	private static Guid s_guidPreventModifyTeamChannelKillSwitch = new Guid("{662D7BAF-3D70-41EE-8B6E-4C14313AD628}");

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		PreventModifyTeamChannel(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		PreventModifyTeamChannel(properties);
	}

	private static void PreventModifyTeamChannel(SPItemEventProperties properties)
	{
		if (SPKillSwitch.IsActivated(s_guidPreventModifyTeamChannelKillSwitch, "03/31/2018", "PreventModifyTeamChannelKillSwitch"))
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
			if (!TeamUserAgentRegex.IsMatch(properties.UserAgent) && text2 != "6B4B7FB3-0CD3-406A-85D0-4E4DBB1C4A66" && text2 != "5e3ce6c0-2b1f-4285-8d4b-75ee78787346" && text2 != "1fec8e78-bce4-4aaf-ab1b-5451cc387264" && text2 != "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe" && text2 != "1fad979e-7ec8-496d-8aac-f29723d29d61")
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString("TeamChannel_UpdateDenied");
			}
		}
	}
}
