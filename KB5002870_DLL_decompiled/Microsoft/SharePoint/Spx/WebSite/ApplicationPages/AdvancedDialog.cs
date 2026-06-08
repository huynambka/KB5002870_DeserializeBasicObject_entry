using System;
using System.Globalization;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class AdvancedDialog : WebHostingDialogBase
{
	protected string memberLoginNodeId;

	protected override void OnInit(EventArgs e)
	{
		SPNavigationNode membersLinkNode = Navigation.GetMembersLinkNode(((SharepointLayoutsPageBase)this).Web);
		if (membersLinkNode != null)
		{
			memberLoginNodeId = AntiXss.JavaScriptEncode(membersLinkNode.Id.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			memberLoginNodeId = "null";
		}
		((AdminPageBase)this).OnInit(e);
	}
}
