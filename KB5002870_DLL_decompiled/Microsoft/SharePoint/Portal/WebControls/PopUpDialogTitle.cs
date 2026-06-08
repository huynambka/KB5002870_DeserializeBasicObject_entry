using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PopUpDialogTitle : Control
{
	public string HelpID;

	public string HelpUrl;

	public string Title
	{
		get
		{
			object obj = ViewState["Title"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public LocStringId TitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TitleLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TitleLocId"] = value;
			Title = StringResourceManager.GetString(value);
		}
	}

	public int TitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TitleLocId;
		}
		set
		{
			TitleLocId = (LocStringId)value;
		}
	}

	public string ImageUrl
	{
		get
		{
			object obj = ViewState["ImageUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				if (PortalLog.ShouldLog(PortalLogLevel.Critical))
				{
					PortalLog.LogString(string.Format(CultureInfo.InvariantCulture, "Throwing exception while trying to Validate URL: {0}: " + ex.ToString(), new object[1] { value }));
				}
			}
			else
			{
				ViewState["ImageUrl"] = value;
			}
		}
	}

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public string HelpLinkText
	{
		get
		{
			object obj = ViewState["HelpLinkText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["HelpLinkText"] = value;
		}
	}

	public LocStringId HelpLinkTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["HelpLinkTextLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["HelpLinkTextLocId"] = value;
			HelpLinkText = StringResourceManager.GetString(value);
		}
	}

	public int HelpLinkTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)HelpLinkTextLocId;
		}
		set
		{
			HelpLinkTextLocId = (LocStringId)value;
		}
	}

	public string HelpLinkAccessKey
	{
		get
		{
			object obj = ViewState["HelpLinkAccessKey"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["HelpLinkAccessKey"] = value;
		}
	}

	public LocStringId HelpLinkAccessKeyLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["HelpLinkAccessKeyLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["HelpLinkAccessKeyLocId"] = value;
			HelpLinkAccessKey = StringResourceManager.GetString(value);
		}
	}

	public int HelpLinkAccessKeyLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)HelpLinkAccessKeyLocId;
		}
		set
		{
			HelpLinkAccessKeyLocId = (LocStringId)value;
		}
	}

	public string Description
	{
		get
		{
			object obj = ViewState["Description"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Description"] = value;
		}
	}

	public LocStringId DescriptionLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["DescriptionLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["DescriptionLocId"] = value;
			Description = StringResourceManager.GetString(value);
		}
	}

	public int DescriptionLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)DescriptionLocId;
		}
		set
		{
			DescriptionLocId = (LocStringId)value;
		}
	}

	public PopUpDialogTitle()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (PageContext.ServerAdminPage != PageInfo.GetPageInfo().PageContext && PortalContext.Current == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)3575));
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		string text = null;
		if (PageContext.ServerAdminPage != PageInfo.GetPageInfo().PageContext)
		{
			SiteInfo siteInfo = SiteInfo.GetSiteInfo();
			if (siteInfo != null)
			{
				text = siteInfo.SiteTitle;
			}
		}
		output.Write("<table border='0' cellpadding='0' cellspacing='0' width=\"100%\"><tr style=\"padding-bottom: 4px;\"><td width='0' style=\"padding-right: 10px\"><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl, output);
		output.Write("/></td><td valign='bottom' width=\"100%\"><table width=\"100%\" cellspacing='0' cellpadding='0'><tr><td class=\"ms-titlearea ms-pageidta\">");
		if (text != null && text.Length > 0)
		{
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
		}
		output.Write("</td></tr><tr><td class=\"ms-pagetitle ms-pageidpt\">");
		if (Title != null && Title.Length > 0)
		{
			SPHttpUtility.HtmlEncode(Title, (TextWriter)output);
		}
		output.Write("</td></tr></table></td><td class='ms-nav' ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetRightAlignValue(), output);
		output.Write("valign='bottom' width='0' nowrap>");
		if (HelpLinkText == null || HelpLinkText.Length == 0)
		{
			HelpLinkText = StringResourceManager.GetString((LocStringId)1734);
		}
		if (SearchCommon.IsIE55Plus(Page.Request.Browser))
		{
			Microsoft.Office.Server.WebControls.WCUtil.WriteHelpLinkIfValid(output, HelpLinkText, HelpLinkAccessKey, HelpID, HelpUrl);
		}
		output.Write("</td></tr><tr><td height='4'></td></tr><tr><td class='ms-sectionline' colspan='3' height='2'><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("empty.gif"), output);
		output.Write("/></td></tr><tr><td colspan='3' class='ms-descriptiontext' style=\"padding-top: 8px; padding-bottom: 12px;\">");
		if (Description != null)
		{
			SPHttpUtility.HtmlEncode(Description, (TextWriter)output);
		}
		output.Write("</td></tr></table>");
	}
}
