using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8C RID: 3980
	[Designer(typeof(UserControlContainerDesigner))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class Welcome : UserControl
	{
		// Token: 0x17003183 RID: 12675
		// (get) Token: 0x0600A241 RID: 41537 RVA: 0x0041A948 File Offset: 0x00418B48
		// (set) Token: 0x0600A242 RID: 41538 RVA: 0x0041A950 File Offset: 0x00418B50
		public bool RenderDataOnly { get; set; }

		// Token: 0x0600A243 RID: 41539 RVA: 0x0041A95C File Offset: 0x00418B5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (HttpContext.Current.User.Identity.IsAuthenticated)
			{
				this.ExplicitLogout.Visible = true;
				this.ExplicitLogout.MenuControl.Visible = !this.RenderDataOnly;
				return;
			}
			this.ExplicitLogin.Visible = !this.RenderDataOnly;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				this.ExplicitLogin.Attributes.CssStyle.Add("display", "inline-block");
				this.ExplicitLogin.CssClass = "ms-signInLink";
				return;
			}
			this.ExplicitLogin.Attributes.CssStyle.Add("display", "inline");
			this.ExplicitLogin.CssClass = "s4-signInLink";
		}

		// Token: 0x04005D38 RID: 23864
		protected PersonalActions ExplicitLogout;

		// Token: 0x04005D39 RID: 23865
		protected ApplicationPageLink ExplicitLogin;
	}
}
