using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CentralAdminMenuPage : GlobalAdminWebPartPageBase
{
	protected AdminControlPanel ControlPanel;

	protected Literal CloudConfig_PageDesc_MoreInfo;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (ControlPanel != null)
		{
			((FeatureLinkSections)ControlPanel).AddLink += UpdateAndTrimMenuLinks;
		}
		if (CloudConfig_PageDesc_MoreInfo != null)
		{
			CloudConfig_PageDesc_MoreInfo.Text = SPHybridUtility.GetHybridContextLink();
		}
	}

	protected void UpdateAndTrimMenuLinks(object sender, AddLinkEventArgs e)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		HyperLink link = e.Link;
		if (link == null)
		{
			return;
		}
		switch (link.ID)
		{
		case "CA_Security_MTFGA":
		case "U_MTFG":
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			SPGroup val = contextWeb.Groups[SPConstants.FarmAdministratorsGroupId];
			if (val != null)
			{
				link.NavigateUrl = string.Format(CultureInfo.CurrentUICulture, "{0}?MembershipGroupId={1}", new object[2]
				{
					link.NavigateUrl,
					((SPMember)val).ID.ToString()
				});
			}
			break;
		}
		case "U_AORDG":
			link.Visible = false;
			try
			{
				SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
				if (contextSite != null)
				{
					string localizedString = SPUtility.GetLocalizedString("$Resources:core,DistributionGroups_Title;", "core", contextSite.RootWeb.Language);
					SPListCollection lists = contextSite.RootWeb.Lists;
					SPList val2 = lists[localizedString];
					if (val2 != null)
					{
						link.NavigateUrl = val2.DefaultViewUrl;
						link.Visible = true;
					}
				}
				break;
			}
			catch
			{
				break;
			}
		case "FarmConfiguration_InitialConfigWizard":
			if ((int)SPServer.LocalServerRole == 3)
			{
				ULS.SendTraceTag(7905482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				link.Visible = false;
			}
			break;
		}
	}
}
