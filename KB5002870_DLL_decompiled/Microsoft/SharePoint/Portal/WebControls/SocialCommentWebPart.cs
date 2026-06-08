using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("9FA7A793-2558-4b0b-A655-CA92084CDDB7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:socialcommentwebpart")]
public sealed class SocialCommentWebPart : WebPartLoc, IDesignTimeHtmlProvider, INamingContainer
{
	private string m_strUserSpecifiedURL;

	private int m_cDisplayItems = 3;

	private bool m_fAllowNewComment = true;

	private SocialCommentControl m_comment;

	[DefaultValue(3)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SocialComment_DisplayCount", "Webpart__Custome_Property_Text", "SocialComment_DisplayCount")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int WebPartPropertyDisplayItems
	{
		get
		{
			return m_cDisplayItems;
		}
		set
		{
			m_cDisplayItems = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SocialComment_Allow_NewComment", "Webpart__Custome_Property_Text", "SocialComment_Allow_NewComment")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool WebPartPropertyAllowNewComment
	{
		get
		{
			return m_fAllowNewComment;
		}
		set
		{
			m_fAllowNewComment = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SocialComment_UserSpecifiedURL", "Webpart__Custome_Property_Text", "SocialComment_UserSpecifiedURL")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string WebPartPropertySpecifiedAddress
	{
		get
		{
			return m_strUserSpecifiedURL;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					Uri uri = new Uri(value);
					m_strUserSpecifiedURL = uri.AbsoluteUri;
					return;
				}
				catch (UriFormatException)
				{
					return;
				}
			}
			m_strUserSpecifiedURL = null;
		}
	}

	private bool IsDeprecateTagsAndNotesUIFlightingOn
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesUI);
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (((Control)(object)this).Parent is WebPartPreview || !((WebControl)(object)this).Enabled)
		{
			return;
		}
		if (IsDeprecateTagsAndNotesUIFlightingOn)
		{
			ULS.SendTraceTag(6354140u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "Deprecating the Tags and Notes UI is ON.");
			((Part)(object)this).ChromeType = PartChromeType.None;
			return;
		}
		m_comment = new SocialCommentControl();
		m_comment.IsInWebPart = true;
		m_comment.AllowNewComment = m_fAllowNewComment;
		m_comment.DisplayItems = m_cDisplayItems;
		if (!string.IsNullOrEmpty(m_strUserSpecifiedURL))
		{
			m_comment.m_url = m_strUserSpecifiedURL;
		}
		if (m_comment.IsInWebPart && string.IsNullOrEmpty(m_strUserSpecifiedURL))
		{
			m_comment.NeverSecurityTrim = true;
		}
		if (!string.IsNullOrEmpty(((WebPart)this).Width))
		{
			m_comment.ContentWidth = ((WebPart)this).Width;
		}
		((Control)(object)this).Controls.Add(m_comment);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter htw)
	{
		if (!IsDeprecateTagsAndNotesUIFlightingOn)
		{
			if (((Control)(object)this).Parent is WebPartPreview)
			{
				htw.Write(GetDesignTimeHtml());
			}
			base.RenderWebPart(htw);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <div class=\"socialcomment-edit\">\r\n                    <table style=\"width:100%\">\r\n                        <tr>\r\n                            <td>\r\n                                <textarea rows=\"5\" style=\"width:100%;\"></textarea>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <span class=\"ms-errorinl\" />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <div class=\"ms-socialcommentLoading\" style=\"width:100%;\">\r\n                                    <input disabled=true type=\"button\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7625)) + "\" />\r\n                                </div>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </div>");
		stringBuilder.Append("\r\n                <div>\r\n                    <div>                                       \r\n                        <table style=\"width:100%;\">\r\n                            <tr>\r\n                                <td rowSpan=\"4\" valign=\"top\" style=\"width:55px;\">\r\n                                    <img alt=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7201)) + "\" src=\"/_layouts/images/no_picsm.gif\" style=\"width:40px;\" />\r\n                                </td>\r\n                                <td>\r\n                                    <span><img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(((Control)(object)this).ResolveClientUrl("/_layouts/images/imnhdr.gif"))) + "\" />&nbsp;" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7632)) + "</span>\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td>\r\n                                    <span>" + SPHttpUtility.HtmlEncode(DateTime.Now.ToString(CultureInfo.CurrentCulture.DateTimeFormat)) + "</span>\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td>\r\n                                    <span>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7633)) + "</span>\r\n                                </td>\r\n                            </tr><tr><td style=\"align:right;\">\r\n                            </td></tr></table></div></div>");
		return stringBuilder.ToString();
	}
}
