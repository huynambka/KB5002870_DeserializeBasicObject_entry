using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022ED RID: 8941
	[DefaultProperty("Text")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MenuSeparatorTemplate : Control, IPreRenderOverride
	{
		// Token: 0x170068BD RID: 26813
		// (get) Token: 0x06015F3F RID: 89919 RVA: 0x00866499 File Offset: 0x00864699
		// (set) Token: 0x06015F40 RID: 89920 RVA: 0x008664C8 File Offset: 0x008646C8
		[Category("Appearance")]
		[DefaultValue(2147483647)]
		public int MenuGroupId
		{
			get
			{
				if (this.ViewState["MenuGroupId"] == null)
				{
					return int.MaxValue;
				}
				return (int)this.ViewState["MenuGroupId"];
			}
			set
			{
				this.ViewState["MenuGroupId"] = value;
			}
		}

		// Token: 0x170068BE RID: 26814
		// (get) Token: 0x06015F41 RID: 89921 RVA: 0x008664E0 File Offset: 0x008646E0
		// (set) Token: 0x06015F42 RID: 89922 RVA: 0x0086650F File Offset: 0x0086470F
		[Category("Appearance")]
		[DefaultValue(2147483647)]
		public int Sequence
		{
			get
			{
				if (this.ViewState["Sequence"] == null)
				{
					return int.MaxValue;
				}
				return (int)this.ViewState["Sequence"];
			}
			set
			{
				this.ViewState["Sequence"] = value;
			}
		}

		// Token: 0x170068BF RID: 26815
		// (get) Token: 0x06015F43 RID: 89923 RVA: 0x00866527 File Offset: 0x00864727
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return new ControlCollection(this);
			}
		}

		// Token: 0x06015F44 RID: 89924 RVA: 0x00866530 File Offset: 0x00864730
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.Write("<ie:menuitem id=\"");
			output.Write(HttpUtility.HtmlEncode(this.ClientID));
			output.Write("\" type=\"separator\"");
			if (this.Page.IsCallback)
			{
				output.Write(" callbackitem=\"true\"");
			}
			output.Write("></ie:menuitem>");
		}

		// Token: 0x06015F45 RID: 89925 RVA: 0x00866587 File Offset: 0x00864787
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}
	}
}
