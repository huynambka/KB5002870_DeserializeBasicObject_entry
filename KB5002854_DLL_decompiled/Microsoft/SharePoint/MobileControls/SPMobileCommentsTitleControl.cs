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
public sealed class SPMobileCommentsTitleControl : SPMobileListTitleControl
{
	protected override string Text
	{
		get
		{
			string urlKey = "PID";
			int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(Context, urlKey);
			SPList postsList = MoblogUtility.GetPostsList(MobileContext);
			if (urlKeyValueAsInt != -1 && postsList != null)
			{
				SPListItem itemByIdSelectedFields = postsList.GetItemByIdSelectedFields(urlKeyValueAsInt, "Title");
				string text = itemByIdSelectedFields["Title"] as string;
				if (string.IsNullOrEmpty(text))
				{
					return SPResource.GetString("NoTitle");
				}
				return text;
			}
			return base.Text;
		}
	}
}
