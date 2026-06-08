using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageTitle : HtmlTitle
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (DeltaPage.IsStartPage)
		{
			Controls.Clear();
		}
		else
		{
			base.OnInit(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!DeltaPage.IsStartPage)
		{
			base.OnLoad(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter output)
	{
		if (!DeltaPage.IsStartPage)
		{
			base.RenderChildren(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!DeltaPage.IsStartPage)
		{
			base.OnPreRender(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		DeltaPage deltaPage = Page as DeltaPage;
		if (!DeltaPage.IsStartPage)
		{
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				TextWriter output = deltaPage.Output;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				deltaPage.Output = htmlTextWriter.InnerWriter;
				RenderChildren(htmlTextWriter);
				deltaPage.Output = output;
				deltaPage.ContentTitle = SPHttpUtility.HtmlDecode(stringWriter.ToString());
				htmlTextWriter.Close();
				stringWriter.Close();
			}
			else
			{
				base.Render(writer);
			}
		}
	}
}
