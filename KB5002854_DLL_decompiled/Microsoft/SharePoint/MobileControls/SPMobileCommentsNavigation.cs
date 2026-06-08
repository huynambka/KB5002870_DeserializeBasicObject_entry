using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileCommentsNavigation : SPMobileLinkNavigation
{
	public override SPList List => MoblogUtility.GetCommentsList(MobileContext);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string urlWithListId = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		if (!string.IsNullOrEmpty(urlWithListId))
		{
			string text = "PID";
			string itemId = SPMobileUtility.GetItemId(Item, SharePointContext);
			string text2 = urlWithListId;
			return text2 + "&" + text + "=" + itemId;
		}
		return base.GenerateUrl();
	}
}
