using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HighlightKeyControl : WebControl, IDesignTimeHtmlProvider
{
	public HighlightKeyControl()
	{
		CssRegistration.Register("Themable/portal.css");
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (writer != null && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Highlight") != null)
		{
			writer.Write(RetrieveHtml());
		}
	}

	private static string RetrieveHtml()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<span class='ms-vb ms-diffchange ms-highlight'>&nbsp;&nbsp;&nbsp;&nbsp;</span><span class='ms-vb ms-bold'>&nbsp;&nbsp;");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2061)));
		stringBuilder.Append("</span>");
		return stringBuilder.ToString();
	}

	public string GetDesignTimeHtml()
	{
		return RetrieveHtml();
	}
}
