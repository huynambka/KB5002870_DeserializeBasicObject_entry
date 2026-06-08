using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F9 RID: 8953
	[DefaultProperty("Text")]
	[ParseChildren(ChildrenAsProperties = false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SubMenuTemplate : Control, IPreRenderOverride
	{
		// Token: 0x170068E2 RID: 26850
		// (get) Token: 0x06015FBD RID: 90045 RVA: 0x00868BEA File Offset: 0x00866DEA
		// (set) Token: 0x06015FBE RID: 90046 RVA: 0x00868BF2 File Offset: 0x00866DF2
		[Category("Appearance")]
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x170068E3 RID: 26851
		// (get) Token: 0x06015FBF RID: 90047 RVA: 0x00868BFB File Offset: 0x00866DFB
		// (set) Token: 0x06015FC0 RID: 90048 RVA: 0x00868C03 File Offset: 0x00866E03
		[Category("Appearance")]
		[DefaultValue("")]
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x170068E4 RID: 26852
		// (get) Token: 0x06015FC1 RID: 90049 RVA: 0x00868C0C File Offset: 0x00866E0C
		// (set) Token: 0x06015FC2 RID: 90050 RVA: 0x00868C14 File Offset: 0x00866E14
		[Category("Appearance")]
		[DefaultValue("")]
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
			set
			{
				this.imageUrl = value;
			}
		}

		// Token: 0x170068E5 RID: 26853
		// (get) Token: 0x06015FC3 RID: 90051 RVA: 0x00868C1D File Offset: 0x00866E1D
		// (set) Token: 0x06015FC4 RID: 90052 RVA: 0x00868C4C File Offset: 0x00866E4C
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

		// Token: 0x170068E6 RID: 26854
		// (get) Token: 0x06015FC5 RID: 90053 RVA: 0x00868C64 File Offset: 0x00866E64
		// (set) Token: 0x06015FC6 RID: 90054 RVA: 0x00868C93 File Offset: 0x00866E93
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

		// Token: 0x06015FC7 RID: 90055 RVA: 0x00868CAC File Offset: 0x00866EAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.Write("<ie:menuitem id=\"");
			output.Write(HttpUtility.HtmlEncode(this.ClientID));
			output.Write("\" type=\"submenu\" text=\"");
			output.Write(HttpUtility.HtmlEncode(this.Text));
			output.Write('"');
			if (!string.IsNullOrEmpty(this.Description))
			{
				output.Write(" description=\"");
				output.Write(HttpUtility.HtmlEncode(this.Description));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.ImageUrl))
			{
				output.Write(" iconSrc=\"");
				output.Write(HttpUtility.HtmlEncode(this.ImageUrl));
				output.Write('"');
			}
			if (this.Page.IsCallback)
			{
				output.Write(" callbackitem=\"true\"");
			}
			output.Write('>');
			output.Write("<ie:menuitem id=\"");
			output.Write(HttpUtility.HtmlEncode(this.ClientID + "_Label"));
			output.Write("\" type=\"label\"");
			output.Write(" menuGroupId=\"");
			output.Write(this.MenuGroupId);
			output.Write("\"></ie:menuitem>");
			this.RenderChildren(output);
			output.Write("</ie:menuitem>");
		}

		// Token: 0x06015FC8 RID: 90056 RVA: 0x00868DE0 File Offset: 0x00866FE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}

		// Token: 0x0400E164 RID: 57700
		private string text = string.Empty;

		// Token: 0x0400E165 RID: 57701
		private string description = string.Empty;

		// Token: 0x0400E166 RID: 57702
		private string imageUrl = string.Empty;
	}
}
