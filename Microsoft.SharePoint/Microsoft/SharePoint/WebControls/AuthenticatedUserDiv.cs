using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222D RID: 8749
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AuthenticatedUserDiv : SPControl
	{
		// Token: 0x17006608 RID: 26120
		// (get) Token: 0x06015796 RID: 87958 RVA: 0x00840956 File Offset: 0x0083EB56
		// (set) Token: 0x06015797 RID: 87959 RVA: 0x0084095E File Offset: 0x0083EB5E
		public string AuthenticatedStyle
		{
			get
			{
				return this.authenticatedStyle;
			}
			set
			{
				this.authenticatedStyle = value;
			}
		}

		// Token: 0x06015798 RID: 87960 RVA: 0x00840968 File Offset: 0x0083EB68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (DeltaPage.IsRenderingDelta(this.Page))
			{
				if (SPContext.Current != null && SPUtilityInternal.IsUserAuthenticated)
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(Page), "cssUpdate", string.Concat(new string[] { "SetElementStyle('", this.ClientID, "', '", this.AuthenticatedStyle, "');" }));
				}
				else
				{
					SPPageContentManager.RegisterStartupScript(this, typeof(CssLink), "cssUpdate", "SetElementStyle('" + this.ClientID + "', '');");
				}
			}
			base.OnPreRender(e);
		}

		// Token: 0x06015799 RID: 87961 RVA: 0x00840A18 File Offset: 0x0083EC18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("AuthenticatedUserDiv Control Render"))
			{
				writer.Write("<div id=\"" + this.ClientID + "\" class=\"");
				if (SPContext.Current != null && SPUtilityInternal.IsUserAuthenticated)
				{
					writer.Write(this.AuthenticatedStyle);
				}
				writer.Write("\">");
				base.Render(writer);
				writer.Write("</div>");
			}
		}

		// Token: 0x0400DE65 RID: 56933
		internal string authenticatedStyle;
	}
}
