using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BrowseStyleBlock : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		DeltaPage deltaPage = null;
		if (Page is DeltaPage)
		{
			deltaPage = Page as DeltaPage;
		}
		if (deltaPage != null && deltaPage.RenderDelta)
		{
			TextWriter output = deltaPage.Output;
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			deltaPage.Output = htmlTextWriter.InnerWriter;
			RenderChildren(htmlTextWriter);
			deltaPage.Output = output;
			deltaPage.RegisterStyleBlock(stringWriter.ToString(), ClientID);
			htmlTextWriter.Close();
			stringWriter.Close();
		}
		else
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
			if (currentWebPartManager != null && currentWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
			{
				writer.InnerWriter.Write("<style type=\"text/css\">");
				RenderChildren(writer);
				writer.InnerWriter.Write("</style>");
			}
		}
	}
}
