using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[ToolboxData("<{0}:SiteMapControl runat=server />")]
public class SiteMapControl : WebControl
{
	private const string ClassName = "SiteMapControl";

	public SiteMapControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		base.AddAttributesToRender(writer);
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		try
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				string siteMapHtml = PublicSite.GetSiteMapHtml(web);
				if (!string.IsNullOrEmpty(siteMapHtml))
				{
					output.Write(siteMapHtml);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606890u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("SiteMapControl", "RenderContents", "Exception details: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
	}
}
