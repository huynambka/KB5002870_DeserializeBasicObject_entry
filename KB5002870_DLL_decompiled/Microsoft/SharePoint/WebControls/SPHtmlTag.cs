using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:SPHtmlTag runat=\"server\" />")]
public class SPHtmlTag : HtmlContainerControl
{
	public SPHtmlTag()
		: base("html")
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderAttributes(HtmlTextWriter writer)
	{
		if (SPContext.Current != null && SPContext.Current.HttpRequestContext.Request.Browser.Crawler)
		{
			if (string.IsNullOrEmpty(base.Attributes["class"]))
			{
				base.Attributes["class"] = "ms-isBot";
			}
			else
			{
				base.Attributes["class"] += " ms-isBot";
			}
		}
		if (string.IsNullOrEmpty(base.Attributes["lang"]))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (contextWeb != null)
			{
				base.Attributes["lang"] = contextWeb.Locale.ToString();
			}
		}
		base.Attributes.Render(writer);
	}
}
