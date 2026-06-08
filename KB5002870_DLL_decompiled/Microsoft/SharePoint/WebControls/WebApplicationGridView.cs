using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebApplicationGridView : SPGridView
{
	public WebApplicationGridView()
	{
		((GridView)(object)this).GridLines = GridLines.None;
		((GridView)(object)this).CellSpacing = -1;
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		((WebControl)this).RenderContents(writer);
	}
}
