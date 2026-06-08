using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyImage : Image
{
	private string m_strDefaultImageUrl;

	private int m_nResizeToFit = 100;

	private bool m_bShowPlaceholder;

	private bool m_bRenderProfileLinks;

	private bool m_bRenderWrapTable;

	[Obsolete]
	protected bool m_bIsPictureUrlSet;

	private Uri m_pictureUrl;

	private bool m_pageProfileSet;

	private UserProfile m_pageProfile;

	private UserProfile m_profileToShow;

	public override Unit BorderWidth
	{
		get
		{
			return Unit.Pixel(0);
		}
		set
		{
		}
	}

	public string DefaultImageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_strDefaultImageUrl))
			{
				return ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM);
			}
			return m_strDefaultImageUrl;
		}
		set
		{
			m_strDefaultImageUrl = value;
		}
	}

	protected UserProfile PageProfile
	{
		get
		{
			if (!m_pageProfileSet)
			{
				m_pageProfile = IdentityControl.GetOwnerProfile(Page, SPControl.GetContextWeb(HttpContext.Current));
				m_pageProfileSet = true;
			}
			return m_pageProfile;
		}
	}

	protected UserProfile ProfileToShow
	{
		get
		{
			m_profileToShow = (fMaintainUserChrome() ? ProfileLoader.GetProfileLoader().GetUserProfile() : PageProfile);
			return m_profileToShow;
		}
	}

	public Uri PictureUrl
	{
		get
		{
			return m_pictureUrl;
		}
		set
		{
			m_bIsPictureUrlSet = true;
			m_pictureUrl = value;
		}
	}

	public bool RenderWrapTable
	{
		get
		{
			return m_bRenderWrapTable;
		}
		set
		{
			m_bRenderWrapTable = value;
		}
	}

	public int ResizeToFit
	{
		get
		{
			return m_nResizeToFit;
		}
		set
		{
			m_nResizeToFit = value;
		}
	}

	public bool ShowPlaceholder
	{
		get
		{
			return m_bShowPlaceholder;
		}
		set
		{
			m_bShowPlaceholder = value;
		}
	}

	public bool RenderProfileLinks
	{
		get
		{
			return m_bRenderProfileLinks;
		}
		set
		{
			m_bRenderProfileLinks = value;
		}
	}

	internal static string ResizeScript()
	{
		return "\r\n<script type=\"text/javascript\">\r\nfunction imgResizeMaxHW(objid, maxwidth, maxheight) {\r\n    var obj = document.getElementById(objid);\r\n    var oldResize=obj.onresize;\r\n    obj.onresize=null;\r\n    if ((obj != null) && (obj.height > 0) && (obj.width > 0)) {\r\n        try {\r\n            var ratiomax = maxheight/maxwidth;\r\n            var ratioobj = obj.height/obj.width;\r\n\r\n            if (ratiomax > ratioobj) { // too wide\r\n                if (obj.width > maxwidth)\r\n                    obj.width = maxwidth;\r\n            }\r\n            else { // too tall\r\n                if (obj.height > maxheight)\r\n                    obj.height = maxheight;\r\n            }\r\n\r\n            imgUndoTrSize(objid);\r\n        }\r\n        catch (e) {\r\n        }\r\n    }\r\n    obj.onresize=oldResize;\r\n}\r\n\r\nfunction imgResizeMax(objid, max) {\r\n    imgResizeMaxHW(objid, max, max);\r\n}\r\n\r\nfunction imgUndoTrSize(objid) {\r\n    if (objid == null)\r\n        return;\r\n\r\n    var obj = document.getElementById(objid + '_TR');\r\n\r\n    if (obj != null) {\r\n        obj.height = null;\r\n    }\r\n}\r\nfunction imgUndoSize(objid) {\r\n    imgUndoTrSize(objid);\r\n    imgResizeTbl(objid);\r\n}\r\n\r\nfunction imgResizeTbl(imgid) {\r\n    if (imgid == null)\r\n        return;\r\n\r\n    var img = document.getElementById(imgid);\r\n    var tbl = document.getElementById('table' + imgid);\r\n    if (tbl != null && img != null) {\r\n        try {\r\n            tbl.width = img.width;\r\n        } \r\n        catch (e) {}\r\n    }\r\n}\r\n</script>\r\n";
	}

	protected static bool fMaintainUserChrome()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MaintainUserChrome))
		{
			return SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "MaintainUserChrome");
		}
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Visible = false;
		if (SPUtility.IsSearchRequest(HttpContext.Current.Request))
		{
			return;
		}
		string text = ((PictureUrl == null) ? null : PictureUrl.AbsoluteUri);
		bool flag = !string.IsNullOrEmpty(text) && SPUrlUtility.IsProtocolAllowed(text);
		if (!flag && m_bShowPlaceholder)
		{
			text = DefaultImageUrl;
		}
		if (flag || m_bShowPlaceholder)
		{
			if (SPUtility.IsCompatibilityLevel15Up && RenderProfileLinks)
			{
				CssRegistration.Register("Themable/portal.css");
			}
			if (string.IsNullOrEmpty(AlternateText))
			{
				AlternateText = StringResourceManager.GetString((LocStringId)7201);
			}
			ImageUrl = text;
			Visible = true;
			if (RenderWrapTable && ResizeToFit > 0)
			{
				if (flag)
				{
					string text2 = "imgResizeMax('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', " + m_nResizeToFit.ToString(CultureInfo.InvariantCulture) + ");imgResizeTbl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');";
					base.Attributes.Add("onload", text2);
					SPPageContentManager.RegisterStartupScript(Page, GetType(), "resizeprofileimg" + ClientID, "setTimeout('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "', 1);");
				}
				else
				{
					SPPageContentManager.RegisterStartupScript(Page, GetType(), "resizeprofileimg" + ClientID, "setTimeout('imgUndoSize(\\'" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID)) + "\\');', 1);");
				}
			}
		}
		ScriptLink.RegisterOnDemand(Page, "portal.js", false);
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (writer == null || !Visible)
		{
			return;
		}
		if (RenderWrapTable)
		{
			writer.Write("<table cellspacing=0 cellpadding=0 style='table-layout: fixed' ");
			if (ResizeToFit > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("width", ResizeToFit.ToString(CultureInfo.InvariantCulture), writer);
			}
			HttpEncodingUtility.HtmlAttributeEncode("id", "table" + ClientID, writer);
			writer.WriteLine(">");
			writer.Write("<tr ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "_TR", writer);
			if (ResizeToFit > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("height", ResizeToFit.ToString(CultureInfo.InvariantCulture), writer);
			}
			writer.WriteLine(">");
			writer.Write("<td ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "_TD", writer);
			HttpEncodingUtility.HtmlAttributeEncode("valign", "top", writer);
			HttpEncodingUtility.HtmlAttributeEncode("align", "center", writer);
			writer.WriteLine(">");
		}
		if (SPUtility.IsCompatibilityLevel15Up && RenderProfileLinks)
		{
			UserProfile profileToShow = ProfileToShow;
			writer.Write("<div class=\"ms-profile-image\" id=\"SkyDriveImageDiv\" ");
			if (profileToShow.IsSelf)
			{
				HttpEncodingUtility.HtmlAttributeEncode("accountName", PageProfile.AccountName, writer);
			}
			writer.Write("><a href=\"" + profileToShow.PublicUrl.AbsoluteUri + "\">");
			base.RenderControl(writer);
			writer.Write("</a>");
			RenderChangePhotoLink(writer);
			writer.Write("<a id=\"" + ClientID + "_NameOverlay\" class=\"ms-textLarge ms-profile-nameOverlay\" href=\"" + HttpEncodingUtility.HtmlAttributeEncode(profileToShow.PublicUrl.AbsoluteUri) + "\">");
			writer.Write(SPHttpUtility.HtmlEncode(profileToShow.DisplayName));
			writer.Write("</a>");
			writer.Write("</div>");
		}
		else
		{
			base.RenderControl(writer);
		}
		if (RenderWrapTable)
		{
			writer.WriteLine("</td></tr></table>");
		}
	}

	internal void RenderChangePhotoLink(HtmlTextWriter writer)
	{
		if (PageProfile.IsSelf && (HttpContext.Current == null || !HttpContext.Current.Request.UserAgent.ToLower(CultureInfo.InvariantCulture).Contains("ipad")))
		{
			string text = SPContext.Current.Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/changephoto.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString());
			string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(string.Format(CultureInfo.InvariantCulture, "/{0}/images/{1}", new object[2]
			{
				SPUtility.ContextLayoutsFolder,
				"socialcommon.png"
			}));
			string themedImageUrl = SPUtility.GetThemedImageUrl(imageUrlWithRevision, "socialcommon");
			writer.Write("<a id=\"" + ClientID + "_ChangeYourPhotoLink\" class=\"ms-uppercase ms-textSmall ms-profile-changeYourPhoto\" href=\"" + text + "\"");
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query);
			string text2 = nameValueCollection["photouploaddlg"];
			bool flag = text2 != null && text2 == "1";
			if (flag)
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "photouploaddlg" + ClientID, UserProfileGlobal.GetPhotoUploadDialogScript());
			}
			if (PageProfile.PictureImportEnabled || flag)
			{
				string value = "if (typeof(document.currentChangeYourPhotoClickInstance) == 'undefined')\r\n                        {\r\n                            document.currentChangeYourPhotoClickInstance = 0;\r\n                        }\r\n                        LogRUMExtendedAction('SPImmersiveProfileChangeYourPhoto', document.currentChangeYourPhotoClickInstance++, null, (new Date()).getTime(), null);";
				writer.Write(" onclick=\"");
				writer.Write(UserProfileGlobal.GetPhotoUploadDialogScript());
				writer.Write(value);
				writer.Write(" return false;\"");
			}
			writer.Write(">");
			writer.Write("<span class=\"ms-profile-changeYourPhotoIconParent\">");
			writer.Write("<img class=\"ms-profile-changeYourPhotoIcon\" src=\"" + themedImageUrl + "\" />");
			writer.Write("</span>");
			writer.Write(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,Profile_ChangePicture_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID))));
			writer.Write("</a>");
		}
	}
}
