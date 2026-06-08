using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartMobileExpandCollapseScriptManager : MobileControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (base.MobilePage is WebPartMobilePage { SupportsExpandCollapse: not false })
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("<script type=\"text/javascript\">");
			stringBuilder.AppendLine("// <![CDATA[");
			stringBuilder.Append("function ");
			stringBuilder.Append(WebPartMobileUtility.ExpandCollapseFunctionName);
			stringBuilder.AppendLine("(container){");
			stringBuilder.AppendLine("  if (container.style.display != 'none'){");
			stringBuilder.AppendLine("    container.style.display = 'none';}");
			stringBuilder.AppendLine("  else {");
			stringBuilder.AppendLine("    container.style.display = '';}");
			stringBuilder.AppendLine("}");
			stringBuilder.AppendLine("// ]]>");
			stringBuilder.AppendLine("</script>");
			stringBuilder.AppendLine();
			writer.Write(stringBuilder.ToString());
		}
	}
}
