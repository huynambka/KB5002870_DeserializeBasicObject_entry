using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MySiteRedirectionUserControl : UserControl, IFormDelegateControlSource
{
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	private void RedirectIfNecessary(SPListItem user)
	{
		if (user == null || SPRequestParameterUtility.GetValue<string>(Page.Request, "Force") != null)
		{
			return;
		}
		string text = ((SPItem)user)["Name"] as string;
		using (SPSocialPermissionProvider.ElevateSocialPermissions("MySiteRedirectionUserControl::RedirectIfNecessary"))
		{
			if (string.IsNullOrEmpty(text) || SPServiceContext.Current == (SPServiceContext)null || !UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current) || !ProfileLoader.GetProfileLoader().GetUserProfileManager().UserExists(text))
			{
				return;
			}
		}
		string text2 = UserProfileGlobal.GetUserProfileURL(SPServiceContext.Current, "?accountname=", text);
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		string text3 = UrlUtility.EnsureTrailingSlash(web.Url) + "_layouts/userdisp.aspx?Force=1&" + HttpContext.Current.Request.ServerVariables["QUERY_STRING"];
		if (!string.IsNullOrEmpty(text3))
		{
			text2 = text2 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text3);
		}
		string title = SPContext.GetContext(HttpContext.Current).Web.Title;
		if (!string.IsNullOrEmpty(title))
		{
			text2 = text2 + "&Title=" + SPHttpUtility.UrlKeyValueEncode(title);
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			string text4 = ((base.Request.UrlReferrer == null) ? null : base.Request.UrlReferrer.ToString());
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "ReturnUrl")))
			{
				text4 = SPRequestParameterUtility.GetValue<string>(base.Request, "ReturnUrl");
			}
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "Source")))
			{
				text4 = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
			}
			if (!string.IsNullOrEmpty(text4))
			{
				text2 = text2 + "&ReturnUrl=" + SPHttpUtility.UrlKeyValueEncode(text4);
			}
		}
		if (!ServerApplication.IsSPO)
		{
			UserProfile userProfile = null;
			UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
			try
			{
				userProfile = userProfileManager.GetUserProfile(text);
			}
			catch (UserNotFoundException)
			{
				if (SPClaimProviderManager.IsEncodedClaim(text))
				{
					try
					{
						string value = SPClaimProviderManager.Local.DecodeClaim(text).Value;
						userProfile = userProfileManager.GetUserProfile(value);
					}
					catch (UserNotFoundException)
					{
						userProfile = null;
					}
				}
			}
			string text5 = MySitePublicWebPartPage.GenerateHybridRedirectUrl(userProfile, text2);
			if (!string.IsNullOrWhiteSpace(text5))
			{
				SPUtility.Redirect(text5, (SPRedirectFlags)97, HttpContext.Current);
				return;
			}
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)66, HttpContext.Current);
	}

	public void OnFormInit(object objOfInterest)
	{
		SPListItem val = (SPListItem)((objOfInterest is SPListItem) ? objOfInterest : null);
		if (val != null)
		{
			RedirectIfNecessary(val);
		}
	}

	public void OnFormSave(object objOfInterest)
	{
	}
}
