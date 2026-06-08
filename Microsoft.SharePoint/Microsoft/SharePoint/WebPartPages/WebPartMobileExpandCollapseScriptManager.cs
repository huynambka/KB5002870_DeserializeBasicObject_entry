using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB5 RID: 12213
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartMobileExpandCollapseScriptManager : MobileControl
	{
		// Token: 0x0601D92E RID: 121134 RVA: 0x00A307B0 File Offset: 0x00A2E9B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			WebPartMobilePage webPartMobilePage = base.MobilePage as WebPartMobilePage;
			if (webPartMobilePage == null)
			{
				return;
			}
			if (webPartMobilePage.SupportsExpandCollapse)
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
}
