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
public sealed class SPMobilePostsCancelNavigation : SPMobileCancelNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string empty = string.Empty;
			string urlKey = "ID";
			int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(HttpContext.Current, urlKey);
			if (urlKeyValueAsInt == -1)
			{
				string pageFileName = "bloghome.aspx";
				empty = SPMobileUtility.GetPageUrl(pageFileName, Web);
				if (!string.IsNullOrEmpty(empty))
				{
					empty = MoblogUtility.AppendViewType(empty, flipViewType: false);
					empty = MoblogUtility.AppendCategory(empty);
				}
			}
			else
			{
				string pageFileName2 = "disppost.aspx";
				empty = SPMobileUtility.GetUrlWithListId(pageFileName2, List);
				if (!string.IsNullOrEmpty(empty))
				{
					return SPMobileUtility.AppendListItemId(empty, ListItem, SharePointContext);
				}
			}
			return empty;
		}
	}
}
