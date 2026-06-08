using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditProfileButton : WebControl
{
	private string strText;

	private string strNavigateUrl;

	private bool setImage;

	private int m_CompatibilityLevel = 14;

	private int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			CompatibilityLevel = site.CompatibilityLevel;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
		UserProfile userProfile = ((Page is IPersonalPage) ? ((IPersonalPage)Page).MyProfile : profilePropertyLoader?.ProfileCurrentUser);
		if (pageProfile != null)
		{
			if (userProfile == null || !pageProfile.CheckEditPermission(userProfile))
			{
				Visible = false;
			}
			else
			{
				setImage = true;
				strNavigateUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current);
				strNavigateUrl = UrlUtility.SafeAppendQueryStringParameter(strNavigateUrl, "accountname", (string)pageProfile["AccountName"].Value);
			}
		}
		else if (profilePropertyLoader != null && profilePropertyLoader.Type == ProfileType.Organization)
		{
			strNavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(SPServiceContext.Current, profilePropertyLoader.ProfileUserEditUrl);
		}
		if (Visible)
		{
			if (CompatibilityLevel < 15)
			{
				strText = StringResourceManager.GetString((LocStringId)1815);
			}
			else
			{
				strText = SPUtility.GetLocalizedString("$Resources:spscore,ProfilePage_EditProfileLinkText;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (CompatibilityLevel < 15)
		{
			writer.Write("<a id=\"" + ClientID + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(strNavigateUrl)) + "\">");
			if (setImage)
			{
				writer.Write("<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-196px !important;position:absolute;\"  /></span>");
				writer.Write("<span style=\"vertical-align:top; padding: 0px 5px;\">" + SPHttpUtility.HtmlEncode(strText) + "</span>");
			}
			else
			{
				writer.Write(SPHttpUtility.HtmlEncode(strText));
			}
			writer.Write("</a>");
			return;
		}
		string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(string.Format(CultureInfo.InvariantCulture, "/{0}/images/{1}", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			"socialcommon.png"
		}));
		string themedImageUrl = SPUtility.GetThemedImageUrl(imageUrlWithRevision, "socialcommon");
		string attributeToEncode = string.Format(CultureInfo.InvariantCulture, strText, new object[2]
		{
			string.Empty,
			string.Empty
		});
		writer.Write("<span class=\"ms-textXLarge\">");
		writer.Write("<a id=\"" + ClientID + "_image\" class=\"ms-editProfile-editIconLink\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(strNavigateUrl)) + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) + "\" role=\"button\">");
		writer.Write("<img class=\"ms-editProfile-editIcon\" src=\"" + themedImageUrl + "\" />");
		writer.Write("</a>");
		writer.Write(string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncode(strText), new object[2]
		{
			"<a id=\"" + ClientID + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(strNavigateUrl)) + "\" class=\"ms-heroCommandLink\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) + "\">",
			"</a>"
		}));
		writer.Write("</span>");
	}
}
