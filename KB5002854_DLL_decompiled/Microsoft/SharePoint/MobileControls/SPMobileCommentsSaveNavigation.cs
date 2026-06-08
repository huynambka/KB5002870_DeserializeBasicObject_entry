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
public sealed class SPMobileCommentsSaveNavigation : SPMobileSaveNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string pageFileName = "viewcomment.aspx";
			string text = SPMobileUtility.GetUrlWithListId(pageFileName, List);
			if (!string.IsNullOrEmpty(text))
			{
				text = MoblogUtility.AppendPostId(text);
				text = SPMobileUtility.AppendViewModeQueryString(text, SPMobilePageViewMode.Detail);
			}
			return text;
		}
	}

	public override bool TrySaveItem()
	{
		int postId = MoblogUtility.GetPostId();
		if (postId != -1 || ListItem != null)
		{
			ListItem["PostTitle"] = postId;
		}
		return base.TrySaveItem();
	}
}
