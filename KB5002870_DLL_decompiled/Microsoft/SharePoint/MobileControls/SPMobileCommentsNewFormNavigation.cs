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
public sealed class SPMobileCommentsNewFormNavigation : SPMobileCommentsNavigation
{
	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "newcomment.aspx";
		}
	}

	protected override bool DisplayNavigation => AllowNew(List);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		int postId = MoblogUtility.GetPostId();
		if (postId == -1)
		{
			return base.GenerateUrl();
		}
		string urlWithListId = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		urlWithListId = SPMobileUtility.AppendListItemId(urlWithListId, ListItem, SharePointContext);
		return MoblogUtility.AppendPostId(urlWithListId);
	}
}
