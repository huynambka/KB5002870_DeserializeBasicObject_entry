using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PageHeadTags : Control, IDesignTimeHtmlProvider
{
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

	public bool GetTitleFromDataBase
	{
		get
		{
			object obj = ViewState["GetTitleFromDataBase"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["GetTitleFromDataBase"] = value;
		}
	}

	private bool ShowMessageToNonScriptableClients
	{
		get
		{
			object obj = ViewState["ShowMessageToNonScriptableClients"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowMessageToNonScriptableClients"] = value;
		}
	}

	public PageContext PageContext
	{
		get
		{
			PageInfo pageInfo = PageInfo.GetPageInfo();
			return pageInfo.PageContext;
		}
		set
		{
			PageInfo pageInfo = PageInfo.GetPageInfo();
			pageInfo.PageContext = value;
		}
	}

	public PageType PageType
	{
		get
		{
			PageInfo pageInfo = PageInfo.GetPageInfo();
			return pageInfo.PageType;
		}
		set
		{
			PageInfo pageInfo = PageInfo.GetPageInfo();
			pageInfo.PageType = value;
		}
	}

	public string OldExpires
	{
		get
		{
			object obj = ViewState["OldExpires"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["OldExpires"] = value;
		}
	}

	public int RefreshInterval
	{
		get
		{
			object obj = ViewState["RefreshInterval"];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RefreshInterval"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta ");
		HttpEncodingUtility.HtmlAttributeEncode("http-equiv", "content-type", output);
		HttpEncodingUtility.HtmlAttributeEncode("content", "text/html; charset=" + output.Encoding.HeaderName, output);
		output.Write(">");
		if (ShowMessageToNonScriptableClients)
		{
			LocControlsHelper.RenderRedirectMetaTagForNonScriptableClient(output);
		}
		if (OldExpires != null && OldExpires.Length > 0)
		{
			output.Write("<meta ");
			HttpEncodingUtility.HtmlAttributeEncode("http-equiv", "expires", output);
			HttpEncodingUtility.HtmlAttributeEncode("content", OldExpires, output);
			output.Write(">");
		}
		if (RefreshInterval >= 0)
		{
			output.Write("<meta ");
			HttpEncodingUtility.HtmlAttributeEncode("http-equiv", "REFRESH", output);
			HttpEncodingUtility.HtmlAttributeEncode("content", RefreshInterval.ToString(CultureInfo.CurrentCulture), output);
			output.Write(">");
		}
		if (GetTitleFromDataBase)
		{
			PageInfo pageInfo = PageInfo.GetPageInfo();
			Guid categoryId = pageInfo.CategoryId;
			string serverRelativeUrlFromWebId = SPSCategoryUtil.GetServerRelativeUrlFromWebId(categoryId);
			PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
			PortalSiteMapNode val = null;
			val = (PortalSiteMapNode)((serverRelativeUrlFromWebId == null) ? /*isinst with value type is only supported in some contexts*/: /*isinst with value type is only supported in some contexts*/);
			if (val != null)
			{
				Title = ((SiteMapNode)(object)val).Title;
			}
			else
			{
				Title = StringResourceManager.GetString((LocStringId)5447);
			}
		}
		if (Title != null && Title.Length > 0)
		{
			output.Write("<title>");
			SPHttpUtility.HtmlEncode(Title, (TextWriter)output);
			output.Write("</title>");
		}
		if (PageContext == PageContext.ServerAdminPage)
		{
			LocControlsHelper.RenderStylesheetLink(output, ResourceFilePath.StsGlobalAdminPageUrl("admin.css"));
			LocControlsHelper.RenderStylesheetLink(output, ResourceFilePath.StsGlobalAdminPageUrl("menu.css"));
		}
		else
		{
			LocControlsHelper.RenderStylesheetLink(output, ResourceFilePath.SharedStyleUrl("core.css"));
			LocControlsHelper.RenderStylesheetLink(output, ResourceFilePath.SharedStyleUrl("menu.css"));
			if (PageContext == PageContext.SitePage)
			{
				LocControlsHelper.RenderStylesheetLink(output, ResourceFilePath.SharedOrGlobalAdminStyleUrl("sps.css"));
			}
		}
		if (PageContext == PageContext.SitePage || PageContext == PageContext.SiteAdminPage)
		{
			string portalCSSUrl = SiteInfo.GetSiteInfo().PortalCSSUrl;
			if (portalCSSUrl != null && portalCSSUrl.Length > 0)
			{
				LocControlsHelper.RenderStylesheetLink(output, portalCSSUrl);
			}
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			if (PageContext == PageContext.ServerAdminPage)
			{
				LocControlsHelper.RenderIncludedScriptBlock(output, "/_layouts/1033/ows.js");
				LocControlsHelper.RenderIncludedScriptBlock(output, "/_layouts/1033/owsbrows.js");
			}
			else
			{
				LocControlsHelper.RenderIncludedScriptBlock(output, ResourceFilePath.SharedOrSpsGlobalAdminScriptUrl("ows.js"));
				LocControlsHelper.RenderIncludedScriptBlock(output, ResourceFilePath.SharedOrSpsGlobalAdminScriptUrl("owsbrows.js"));
			}
		}
		else
		{
			ScriptLink.Register(Page, "ows.js", false);
			ScriptLink.Register(Page, "owsbrows.js", false);
		}
	}
}
