using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeviceChannelReorderingSettingsPage : BasePublishingPage
{
	protected HierarchicalListBox deviceChannelsListBox;

	protected Button bottomOKButton;

	protected Button bottomCancelButton;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPUserEngagement.WriteLog("DeviceChannelReodering_OnLoad", (Dictionary<string, object>)null);
		deviceChannelsListBox.RegisterType("Container", "container", "images/itdl.png", "images/itdl.png", childrenAllowed: true, parentRequired: false, canShowHide: false, canDelete: false);
		deviceChannelsListBox.RegisterType("DeviceChannel", "deviceChannel", string.Empty, "images/wp_doc.gif", childrenAllowed: false, parentRequired: true, canShowHide: false, canDelete: false);
		deviceChannelsListBox.AddNode(null, "Root", "RootTitle", "RootUrl", "RootDescription", "Container", "visible");
		SPSite site = SPContext.Current.Site;
		PublishingSite publishingSite = new PublishingSite(site);
		DeviceChannelCollection deviceChannels = publishingSite.DeviceChannels;
		IEnumerable<DeviceChannel> enumerable = from deviceChannel in deviceChannels.Values
			where deviceChannel.ID != DeviceChannel.DefaultChannelId
			orderby deviceChannel.Priority descending, deviceChannel.CreatedDate
			select deviceChannel;
		foreach (DeviceChannel item in enumerable)
		{
			deviceChannelsListBox.AddNode("Root", item.Alias, item.Name, "", "", "DeviceChannel", "visible");
		}
		ConfigureCancelButton(bottomCancelButton);
		bottomOKButton.Focus();
	}

	protected void OKButton_Click(object sender, EventArgs e)
	{
		string text = ((Page)(object)this).Request.Form["nodes"];
		if (!string.IsNullOrEmpty(text) && text != "clean")
		{
			SPUserEngagement.WriteLog("DeviceChannels_ReoderingOKButton", (Dictionary<string, object>)null);
			SimpleTree simpleTree = HierarchicalListBox.DeserializeNodes(text);
			string[][][] children = simpleTree.GetChildren();
			try
			{
				string[] newOrder = children[0].Select((string[] deviceChannelInfo) => deviceChannelInfo[0]).ToArray();
				PublishingSite publishingSite = new PublishingSite(SPContext.Current.Site);
				DeviceChannelCollection deviceChannels = publishingSite.DeviceChannels;
				deviceChannels.ReorderNonDefaultChannels(newOrder);
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException || ex is FormatException || ex is OverflowException)
				{
					ULS.SendTraceTag(104003u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Channel id data is corrupted; {0}", ex);
				}
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(104004u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "No HierarchicalListBox data is found to be processed. Device channels are not reordered.");
		}
		CloseDialogOrRedirectToFinishUrl((SPRedirectFlags)0);
	}
}
