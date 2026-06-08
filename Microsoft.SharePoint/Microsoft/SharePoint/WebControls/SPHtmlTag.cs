using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242D RID: 9261
	[ToolboxData("<{0}:SPHtmlTag runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPHtmlTag : HtmlContainerControl
	{
		// Token: 0x06016C49 RID: 93257 RVA: 0x008B10DE File Offset: 0x008AF2DE
		public SPHtmlTag()
			: base("html")
		{
		}

		// Token: 0x06016C4A RID: 93258 RVA: 0x008B10EC File Offset: 0x008AF2EC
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
					AttributeCollection attributes;
					(attributes = base.Attributes)["class"] = attributes["class"] + " ms-isBot";
				}
			}
			if (string.IsNullOrEmpty(base.Attributes["lang"]))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb != null)
				{
					base.Attributes["lang"] = contextWeb.Locale.ToString();
				}
			}
			base.Attributes.Render(writer);
		}
	}
}
