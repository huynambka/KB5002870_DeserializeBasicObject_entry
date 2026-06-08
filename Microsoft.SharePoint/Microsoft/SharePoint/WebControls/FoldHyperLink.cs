using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C0 RID: 8896
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class FoldHyperLink : UserControl, INamingContainer
	{
		// Token: 0x170067ED RID: 26605
		// (get) Token: 0x06015D63 RID: 89443 RVA: 0x0085D9C1 File Offset: 0x0085BBC1
		public HyperLink MoreDetailsLink
		{
			get
			{
				return this._moreDetailsLink;
			}
		}

		// Token: 0x170067EE RID: 26606
		// (get) Token: 0x06015D64 RID: 89444 RVA: 0x0085D9C9 File Offset: 0x0085BBC9
		// (set) Token: 0x06015D65 RID: 89445 RVA: 0x0085D9E0 File Offset: 0x0085BBE0
		public string CssClass
		{
			get
			{
				return this.ViewState["CssClass"] as string;
			}
			set
			{
				this.ViewState["CssClass"] = value;
			}
		}

		// Token: 0x170067EF RID: 26607
		// (get) Token: 0x06015D66 RID: 89446 RVA: 0x0085D9F3 File Offset: 0x0085BBF3
		// (set) Token: 0x06015D67 RID: 89447 RVA: 0x0085DA0A File Offset: 0x0085BC0A
		public string LinkTitleWhenFoldOpened
		{
			get
			{
				return this.ViewState["LinkTitleWhenFoldOpened"] as string;
			}
			set
			{
				this.ViewState["LinkTitleWhenFoldOpened"] = value;
			}
		}

		// Token: 0x170067F0 RID: 26608
		// (get) Token: 0x06015D68 RID: 89448 RVA: 0x0085DA20 File Offset: 0x0085BC20
		// (set) Token: 0x06015D69 RID: 89449 RVA: 0x0085DA74 File Offset: 0x0085BC74
		public string CustomClientClick
		{
			get
			{
				string text = this.ViewState["CustomClientClick"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					if (text.EndsWith(";", StringComparison.OrdinalIgnoreCase))
					{
						text = text.TrimEnd(new char[] { ';' });
					}
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CustomClientClick"] = value;
			}
		}

		// Token: 0x170067F1 RID: 26609
		// (get) Token: 0x06015D6A RID: 89450 RVA: 0x0085DA87 File Offset: 0x0085BC87
		// (set) Token: 0x06015D6B RID: 89451 RVA: 0x0085DA9E File Offset: 0x0085BC9E
		public string LinkTitleWhenFoldClosed
		{
			get
			{
				return this.ViewState["LinkTitleWhenFoldClosed"] as string;
			}
			set
			{
				this.ViewState["LinkTitleWhenFoldClosed"] = value;
			}
		}

		// Token: 0x06015D6C RID: 89452 RVA: 0x0085DAB4 File Offset: 0x0085BCB4
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (string.IsNullOrEmpty(this.LinkTitleWhenFoldClosed))
			{
				this.LinkTitleWhenFoldClosed = this.LinkTitleWhenFoldOpened;
			}
			this.MoreDetailsLink.Text = this.LinkTitleWhenFoldClosed;
			if (!string.IsNullOrEmpty(this.CssClass))
			{
				this.foldLinkWrapper.CssClass = this.CssClass;
			}
			if (this.LinkTitleWhenFoldOpened == null)
			{
				this.LinkTitleWhenFoldOpened = string.Empty;
			}
			if (this.LinkTitleWhenFoldClosed == null)
			{
				this.LinkTitleWhenFoldClosed = string.Empty;
			}
			if (this.divIdToFold == null)
			{
				this.divIdToFold = Guid.NewGuid().ToString("N");
			}
			string text = "EnsureScriptParams('foldhyperlink.js', 'ToggleFoldText', '{0}', '{1}', '{2}', '{3}');{4};return false;";
			this.foldLinkPanel.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				SPHttpUtility.HtmlEncode(this.divIdToFold),
				SPHttpUtility.HtmlEncode(this.MoreDetailsLink.ClientID),
				SPHttpUtility.HtmlEncode(this.LinkTitleWhenFoldOpened),
				SPHttpUtility.HtmlEncode(this.LinkTitleWhenFoldClosed),
				this.CustomClientClick
			}));
			this.MoreDetailsLink.Attributes.Add("href", "#");
			this.MoreDetailsLink.Attributes.Add("onclick", "PreventDefaultNavigation();");
			ScriptLink.RegisterOnDemand(this.Page, "foldhyperlink.js", false);
		}

		// Token: 0x06015D6D RID: 89453 RVA: 0x0085DC10 File Offset: 0x0085BE10
		protected override void Render(HtmlTextWriter writer)
		{
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.RenderControl(writer);
				if (control.ID == "foldLinkWrapper")
				{
					writer.Write("<div class=\"ms-hide\" id=\"" + this.divIdToFold + "\">");
				}
			}
			writer.Write("</div>");
		}

		// Token: 0x0400E085 RID: 57477
		private string divIdToFold;

		// Token: 0x0400E086 RID: 57478
		protected Panel foldLinkWrapper;

		// Token: 0x0400E087 RID: 57479
		protected Panel foldLinkPanel;

		// Token: 0x0400E088 RID: 57480
		protected HyperLink _moreDetailsLink;
	}
}
