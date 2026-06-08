using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.  Please use v3 field controls instead.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:categorydetail")]
public sealed class CategoryDetail : CacheableWebPart, INamingContainer
{
	private string image = string.Empty;

	private string contactName = string.Empty;

	private string contactEmail = string.Empty;

	private string contactPicture = string.Empty;

	private string title = string.Empty;

	private string description = string.Empty;

	private bool error;

	private string contactAccountName = string.Empty;

	private bool m_fShowTitle;

	private uint m_nLargeImageWidth = 50u;

	private uint m_nLargeImageHeight = 50u;

	private bool m_fShowContactPicture = true;

	private Guid m_GuidCurrentID = Guid.Empty;

	protected override string CacheKey => "__SPS_CategoryDetail_HTML_Cache__";

	[DefaultValue(false)]
	[Resources("Webpart_Property_ShowTitle_Text", "Webpart__Custome_Property_Text", "Webpart_Property_ShowTitle_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowTitle
	{
		get
		{
			return m_fShowTitle;
		}
		set
		{
			m_fShowTitle = value;
		}
	}

	[DefaultValue(50)]
	[Resources("Webpart_Property_ImageWidth_Text", "Webpart__Custome_Property_Text", "Webpart_Property_ImageWidth_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public uint LargeImageWidth
	{
		get
		{
			return m_nLargeImageWidth;
		}
		set
		{
			m_nLargeImageWidth = value;
		}
	}

	[DefaultValue(50)]
	[Resources("Webpart_Property_ImageHeight_Text", "Webpart__Custome_Property_Text", "Webpart_Property_ImageHeight_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public uint LargeImageHeight
	{
		get
		{
			return m_nLargeImageHeight;
		}
		set
		{
			m_nLargeImageHeight = value;
		}
	}

	[DefaultValue(true)]
	[Resources("Webpart_Property_ShowContactPicture_Text", "Webpart__Custome_Property_Text", "Webpart_Property_ShowContactPicture_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowContactPicture
	{
		get
		{
			return m_fShowContactPicture;
		}
		set
		{
			m_fShowContactPicture = value;
		}
	}

	[DefaultValue(null)]
	[Resources("Webpart_Property_CurID_Text", "Webpart__Custome_Property_Text", "Webpart_Property_CurID_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string CategoryID
	{
		get
		{
			return m_GuidCurrentID.ToString();
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_GuidCurrentID = Guid.Empty;
				return;
			}
			try
			{
				m_GuidCurrentID = new Guid(value);
			}
			catch (FormatException)
			{
				m_GuidCurrentID = Guid.Empty;
			}
		}
	}

	public CategoryDetail()
	{
		base.CacheTimeout = 600;
	}

	private void RenderTopLevel(HtmlTextWriter HtwWriter)
	{
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-catdesc");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		if (m_fShowTitle)
		{
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-sectionheader");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Colspan, "3");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			SPHttpUtility.HtmlEncode(title, (TextWriter)HtwWriter);
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-catdescline");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Colspan, "3");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
		}
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(image))
		{
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-catdescicon");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			CategoryUtil.RenderLargeCatIcon(image, HtwWriter, null, m_nLargeImageWidth, m_nLargeImageHeight, null);
			HtwWriter.RenderEndTag();
		}
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext ms-catdesctext");
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		string text = description;
		if (!string.IsNullOrEmpty(text))
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text, (TextWriter)HtwWriter);
		}
		HtwWriter.RenderEndTag();
		bool flag = false;
		bool flag2 = false;
		if (m_fShowContactPicture && !string.IsNullOrEmpty(contactPicture))
		{
			flag = true;
		}
		if (!string.IsNullOrEmpty(contactName))
		{
			flag2 = true;
		}
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactbox");
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		if (flag || flag2)
		{
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactboxbg");
		}
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (flag)
		{
			string text2 = ((Control)(object)this).ID + "_contactimg";
			string text3 = "imgResizeMaxHW('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "', " + m_nLargeImageWidth.ToString(CultureInfo.InvariantCulture) + ", " + m_nLargeImageHeight.ToString(CultureInfo.InvariantCulture) + ");";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "resizeprofileimg" + text2, "setTimeout('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-catdescimage");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Width, m_nLargeImageWidth.ToString(CultureInfo.InvariantCulture));
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Table);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Id, text2 + "_TR");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Height, m_nLargeImageHeight.ToString(CultureInfo.InvariantCulture));
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			CategoryUtil.RenderLargeCatIcon(contactPicture, HtwWriter, null, m_nLargeImageWidth, m_nLargeImageHeight, text2);
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
		}
		if (flag2)
		{
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-catdesccontact");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Table);
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)56), (TextWriter)HtwWriter);
			HtwWriter.RenderEndTag();
			HtwWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-propertysheet");
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			HtwWriter.RenderBeginTag(HtmlTextWriterTag.Span);
			if (!string.IsNullOrEmpty(contactAccountName))
			{
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(UserProfileGlobal.GetUserProfileURL("?accountname=", contactAccountName)), fEncode: false);
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Id, HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).UniqueID + "_profilelink_" + contactName), fEncode: false);
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(contactName), fEncode: false);
				HtwWriter.RenderBeginTag(HtmlTextWriterTag.A);
				SPHttpUtility.HtmlEncode(contactName, (TextWriter)HtwWriter);
				HtwWriter.RenderEndTag();
				if (!string.IsNullOrEmpty(contactEmail))
				{
					HtwWriter.Write("&nbsp;");
					AdminUIGlobal.RenderIMPawn(HtwWriter, ((Control)(object)this).UniqueID + contactName, contactEmail, contactEmail, fShowOfflinePawn: true);
				}
			}
			else if (!string.IsNullOrEmpty(contactEmail))
			{
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode("mailto:" + contactEmail), fEncode: false);
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Id, "owneremail");
				HtwWriter.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(contactEmail), fEncode: false);
				HtwWriter.RenderBeginTag(HtmlTextWriterTag.A);
				SPHttpUtility.HtmlEncode(contactName, (TextWriter)HtwWriter);
				HtwWriter.RenderEndTag();
				HtwWriter.Write("&nbsp;");
				AdminUIGlobal.RenderIMPawn(HtwWriter, ((Control)(object)this).UniqueID + contactName, contactEmail, contactEmail, fShowOfflinePawn: true);
			}
			else
			{
				SPHttpUtility.HtmlEncode(contactName, (TextWriter)HtwWriter);
			}
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
			HtwWriter.RenderEndTag();
		}
		HtwWriter.RenderEndTag();
		HtwWriter.RenderEndTag();
		HtwWriter.RenderEndTag();
		HtwWriter.RenderEndTag();
		HtwWriter.RenderEndTag();
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		if (base.UnderPortalSite)
		{
			base.OnLoad(sender, e);
			((WebPart)this).UseDefaultStyles = false;
			ScriptLink.Register(((Control)(object)this).Page, "portal.js", false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter HtwWriter)
	{
		if (!RenderCachedOutput(ref HtwWriter))
		{
			HtwWriter.Write("\r\n            <style type=\"text/css\">\r\n                .ms-catdesc \r\n                {\r\n\t                WIDTH: 100%;\r\n                }\r\n\r\n                .ms-catdesctext\r\n                {\r\n\t                PADDING-RIGHT: 12px; \r\n\t                PADDING-LEFT: 5px;\r\n\t                PADDING-BOTTOM: 10px; \r\n\t                PADDING-TOP: 10px;\r\n                }\r\n                .ms-catdescicon \r\n                {\r\n\t                PADDING-BOTTOM: 10px; \r\n\t                PADDING-TOP: 10px;\r\n\t                PADDING-RIGHT: 12px;\r\n\t                PADDING-LEFT: 5px;\r\n\t                WIDTH: 1px;\r\n                }\r\n                .ms-contactbox\r\n                {\r\n\t                VERTICAL-ALIGN: top; \r\n\t                WIDTH: 295px;\r\n                }\r\n\r\n                .ms-contactboxbg {\r\n\t                border: solid 1 px #DEDEDE;\r\n\t                BACKGROUND-COLOR: #f3f3f3; \r\n\t                VERTICAL-ALIGN: top; \r\n\t                width: 100%;\r\n\t                height: 100%;\r\n\t                PADDING-TOP: 10px;\r\n\t                PADDING-BOTTOM: 10px; \t\t\r\n                }\r\n                .ms-catdescimage\r\n                {\r\n\t                PADDING-RIGHT: 8px; \r\n\t                PADDING-LEFT: 10px; \r\n\t                WIDTH: 1px;\r\n                }\r\n                .ms-catdesccontact\r\n                {\r\n\t                padding-right: 10px;\r\n\t                padding-left: 6px;\r\n\t                word-wrap:break-word;\r\n                }\r\n\r\n                .ms-ptable1\r\n                {\r\n                 background-color : #f6f6f6;\r\n\t                border: 1px solid #e1e1e1;\r\n\t                padding-top:10px;\r\n\t                padding-bottom: 15px;\r\n\t                padding-left: 12px;\r\n\t                padding-right: 12px;\r\n                }\r\n            </style>");
			if (!base.UnderPortalSite)
			{
				RenderTemplateMode(HtwWriter);
			}
			else if (error)
			{
				HtwWriter.Write("<table width=100% cellpadding=0 cellspacing=0 border=0 class=\"ms-ptable1\"><tr><td valign=top class=\"ms-vb\"><span class=\"ms-black\">");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2654), (TextWriter)HtwWriter);
				HtwWriter.Write("</span></td></tr></table>");
			}
			else
			{
				GetAreaData();
				RenderTopLevel(HtwWriter);
				StoreCachedOutput(ref HtwWriter);
			}
		}
	}

	private void GetAreaData()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		SPWeb val = null;
		PublishingWeb val2 = null;
		try
		{
			val = SPContext.Current.Web;
			val2 = PublishingWeb.GetPublishingWeb(val);
			title = val2.Title;
			description = val2.Description;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946288946u, ULSCat.msoulscat_categorydetail_cs, ULSTraceLevel.Unexpected, "Getting area object failed. {0}", ex);
			error = true;
		}
		if (error || val2 == null)
		{
			return;
		}
		SPListItem val3 = null;
		try
		{
			SPFile file = SPContext.Current.File;
			if (file != null)
			{
				val3 = file.Item;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946288947u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Can not get SPContext.Current.File. {0}", ex2);
		}
		if (val3 == null)
		{
			return;
		}
		ImageFieldValue val4 = null;
		try
		{
			object obj = val3[FieldId.PublishingPageImage];
			val4 = (ImageFieldValue)((obj is ImageFieldValue) ? obj : null);
		}
		catch (ArgumentException)
		{
			val4 = null;
		}
		if (val4 != null)
		{
			image = val4.ImageUrl;
		}
		SPUser val5 = null;
		try
		{
			string text = val3[FieldId.Contact] as string;
			if (!string.IsNullOrEmpty(text) && val != null)
			{
				SPFieldLookupValue val6 = new SPFieldLookupValue(text);
				val5 = val.AllUsers.GetByID(val6.LookupId);
			}
		}
		catch (ArgumentException)
		{
			contactName = string.Empty;
		}
		if (val5 != null && SPServiceContext.Current != (SPServiceContext)null)
		{
			UserProfileManager userProfileManager = new UserProfileManager();
			if (userProfileManager == null)
			{
				throw new ArgumentNullException("userProfileManager");
			}
			UserProfile userProfile = null;
			try
			{
				userProfile = userProfileManager.GetUserProfile(val5.RawSid);
			}
			catch (UserNotFoundException)
			{
				userProfile = null;
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(946288948u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Getting user with sid of \"{0}\" from profile db failed: {1}", val5.Sid, ex6);
			}
			if (userProfile == null)
			{
				ULS.SendTraceTag(946288949u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Can not find user with sid of \"{0}\" in profile db", val5.Sid);
			}
			else
			{
				contactName = userProfile["PreferredName"].Value as string;
				contactEmail = userProfile["WorkEmail"].Value as string;
				contactAccountName = userProfile["AccountName"].Value as string;
				contactPicture = userProfile["PictureURL"].Value as string;
			}
		}
		if (string.IsNullOrEmpty(contactName))
		{
			try
			{
				contactName = val3[FieldId.LocalContactName] as string;
			}
			catch (ArgumentException)
			{
				contactName = string.Empty;
			}
		}
		if (string.IsNullOrEmpty(contactEmail))
		{
			try
			{
				contactEmail = val3[FieldId.LocalContactEmail] as string;
			}
			catch (ArgumentException)
			{
				contactEmail = string.Empty;
			}
		}
		if (string.IsNullOrEmpty(contactPicture))
		{
			string text2 = null;
			try
			{
				text2 = val3[FieldId.LocalContactImage] as string;
			}
			catch (ArgumentException)
			{
				text2 = null;
			}
			if (text2 != null)
			{
				contactPicture = SPSCategoryUtil.GetUrlFromWSSUrlFormat(text2);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 2u);
		((WebPart)this).OnInit(e);
	}
}
