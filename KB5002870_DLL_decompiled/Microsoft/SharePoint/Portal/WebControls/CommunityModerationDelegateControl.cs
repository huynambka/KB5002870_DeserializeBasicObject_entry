using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommunityModerationDelegateControl : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null)
		{
			return;
		}
		SPContext current2 = SPContext.Current;
		if (current2 == null)
		{
			return;
		}
		if (current2.List != null && current2.List.TemplateFeatureId == CommunitiesConstants.MembersList_FeatureId)
		{
			((Ribbon)(object)current).TrimById("Ribbon.ListItem");
			if (current2.ViewContext != null && current2.ViewContext.View != null && current2.ViewContext.View.BaseViewID == "4")
			{
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.ManageMembersTab");
			}
		}
		SPWeb web = current2.Web;
		if (current2.List != null && (int)current2.List.BaseTemplate == 108 && CommunityUtils.HasModeratorRights() && CommunityUtils.IsAbuseReportsView(SPContext.Current) && CommunityUtils.IsReportAbuseEnabled(web))
		{
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.CommunityModerationTab");
			ScriptLink.RegisterOnDemand(Page, "sp.ui.communitymoderation.js", false);
			string text = "\r\n                            function communityModerationRibbonInit()\r\n                            {\r\n                                SP.SOD.executeFunc('sp.ui.communitymoderation.js', 'SP.UI.CommunityModeration.CommunityModerationPageComponent.initialize', function () \r\n                                {\r\n                                    SP.UI.CommunityModeration.CommunityModerationPageComponent.initialize();\r\n                                });\r\n                            }\r\n                            SP.SOD.executeOrDelayUntilScriptLoaded(communityModerationRibbonInit, \"sp.ribbon.js\");";
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CommunityModerationPageComponentStartupScript", text);
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, CommunitiesConstants.ShowModerationTabQueryString);
			if (!string.IsNullOrEmpty(value) && value.Equals(CommunitiesConstants.ShowModerationTabQueryStringValue))
			{
				((Ribbon)(object)current).TrimById("Ribbon.ListItem");
				((Ribbon)(object)current).TrimById("Ribbon.List");
				((Ribbon)(object)current).SetInitialTabId("Ribbon.CommunityModerationTab", "WSSPageStateVisibilityContext");
				((Ribbon)(object)current).Minimized = false;
			}
		}
	}
}
