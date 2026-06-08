using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteSimpleSiteLink : HyperLink
{
	protected override void OnPreRender(EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			Enabled = false;
			return;
		}
		UserProfile ownerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, SPControl.GetContextWeb(HttpContext.Current));
		if (ownerProfile != null)
		{
			if (!ownerProfile.IsSelf)
			{
				base.NavigateUrl = UrlUtility.SafeAppendQueryStringParameter(UserProfileGlobal.GetMySitePortalUrl(ownerProfile, "Person.aspx", layouts: false), "AccountName", (string)ownerProfile["AccountName"].Value);
			}
			else
			{
				base.NavigateUrl = ownerProfile.UserProfileManager.MySiteHostUrl;
			}
		}
		else
		{
			base.NavigateUrl = SPContext.Current.Web.ServerRelativeUrl;
		}
		if (DeltaPage.IsRenderingDelta(Page))
		{
			base.Attributes["onclick"] = "if (typeof(SPUpdatePage) !== 'undefined') return SPUpdatePage(this.href);";
		}
		string text = "\r\n                function MySiteSimpleSiteLinkUpdate(/*@dynamic*/ ctrl, /*@dynamic*/ data)\r\n                {\r\n                    ctrl.href = data.NavigateUrl;\r\n                }";
		MdsChromeControl.RegisterPageUpdateJson("\r\n                {\r\n                    \"NavigateUrl\" : \"" + base.NavigateUrl + "\" \r\n                }", (Control)this);
		MdsChromeControl.RegisterPageUpdateFunction(text, (Control)this);
		base.OnPreRender(e);
	}
}
