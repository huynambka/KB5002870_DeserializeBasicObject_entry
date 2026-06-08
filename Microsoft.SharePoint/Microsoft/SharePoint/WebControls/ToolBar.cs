using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F73 RID: 3955
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ToolBar : UserControl
	{
		// Token: 0x1700311B RID: 12571
		// (get) Token: 0x0600A0FE RID: 41214 RVA: 0x00415718 File Offset: 0x00413918
		// (set) Token: 0x0600A0FF RID: 41215 RVA: 0x00415720 File Offset: 0x00413920
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Buttons
		{
			get
			{
				return this._Template_Buttons;
			}
			set
			{
				this._Template_Buttons = value;
			}
		}

		// Token: 0x1700311C RID: 12572
		// (get) Token: 0x0600A100 RID: 41216 RVA: 0x00415729 File Offset: 0x00413929
		// (set) Token: 0x0600A101 RID: 41217 RVA: 0x00415731 File Offset: 0x00413931
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_RightButtons
		{
			get
			{
				return this._Template_RightButtons;
			}
			set
			{
				this._Template_RightButtons = value;
			}
		}

		// Token: 0x1700311D RID: 12573
		// (get) Token: 0x0600A102 RID: 41218 RVA: 0x0041573A File Offset: 0x0041393A
		// (set) Token: 0x0600A103 RID: 41219 RVA: 0x00415750 File Offset: 0x00413950
		public string ButtonSeparator
		{
			get
			{
				if (this._buttonSeparator != null)
				{
					return this._buttonSeparator;
				}
				return string.Empty;
			}
			set
			{
				this._buttonSeparator = value;
			}
		}

		// Token: 0x1700311E RID: 12574
		// (get) Token: 0x0600A104 RID: 41220 RVA: 0x00415759 File Offset: 0x00413959
		// (set) Token: 0x0600A105 RID: 41221 RVA: 0x0041576F File Offset: 0x0041396F
		public string RightButtonSeparator
		{
			get
			{
				if (this._rightButtonSeparator != null)
				{
					return this._rightButtonSeparator;
				}
				return string.Empty;
			}
			set
			{
				this._rightButtonSeparator = value;
			}
		}

		// Token: 0x1700311F RID: 12575
		// (get) Token: 0x0600A106 RID: 41222 RVA: 0x00415778 File Offset: 0x00413978
		public RepeatedControls Buttons
		{
			get
			{
				return this.RptControls;
			}
		}

		// Token: 0x17003120 RID: 12576
		// (get) Token: 0x0600A107 RID: 41223 RVA: 0x00415780 File Offset: 0x00413980
		// (set) Token: 0x0600A108 RID: 41224 RVA: 0x00415788 File Offset: 0x00413988
		public bool FocusOnToolbar
		{
			get
			{
				return this._btoolbarFocus;
			}
			set
			{
				this._btoolbarFocus = value;
			}
		}

		// Token: 0x17003121 RID: 12577
		// (get) Token: 0x0600A109 RID: 41225 RVA: 0x00415791 File Offset: 0x00413991
		public RepeatedControls RightButtons
		{
			get
			{
				return this.RightRptControls;
			}
		}

		// Token: 0x17003122 RID: 12578
		// (get) Token: 0x0600A10A RID: 41226 RVA: 0x0041579C File Offset: 0x0041399C
		// (set) Token: 0x0600A10B RID: 41227 RVA: 0x004157C9 File Offset: 0x004139C9
		public string CssClass
		{
			get
			{
				object obj = this.ViewState["CssClass"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "ms-toolbar";
			}
			set
			{
				this.ViewState["CssClass"] = value;
			}
		}

		// Token: 0x17003123 RID: 12579
		// (get) Token: 0x0600A10C RID: 41228 RVA: 0x004157DC File Offset: 0x004139DC
		// (set) Token: 0x0600A10D RID: 41229 RVA: 0x00415805 File Offset: 0x00413A05
		public bool RenderIfEmpty
		{
			get
			{
				object obj = this.ViewState["RenderIfEmpty"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderIfEmpty"] = value;
			}
		}

		// Token: 0x0600A10E RID: 41230 RVA: 0x0041581D File Offset: 0x00413A1D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x0600A10F RID: 41231 RVA: 0x0041582C File Offset: 0x00413A2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (this.Template_Buttons != null)
			{
				this.RptControls.Controls.Clear();
				if (!string.IsNullOrEmpty(this.ButtonSeparator))
				{
					this.RptControls.SeparatorHtml = string.Format(CultureInfo.InvariantCulture, "<td class='ms-separator'>{0}</td>", new object[] { this.ButtonSeparator });
				}
				this.Template_Buttons.InstantiateIn(this.RptControls);
			}
			if (this.Template_RightButtons != null)
			{
				this.RightRptControls.Controls.Clear();
				if (!string.IsNullOrEmpty(this.RightButtonSeparator))
				{
					this.RightRptControls.SeparatorHtml = string.Format(CultureInfo.InvariantCulture, "<td class='ms-separator'>{0}</td>", new object[] { this.RightButtonSeparator });
				}
				this.Template_RightButtons.InstantiateIn(this.RightRptControls);
			}
		}

		// Token: 0x0600A110 RID: 41232 RVA: 0x00415904 File Offset: 0x00413B04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.FocusOnToolbar && !SPPageContentManager.IsStartupScriptRegistered(this.Page, typeof(ToolBar), "_declareFocusVar"))
			{
				string text = "if(typeof(_spUseDefaultFocus) == \"undefined\") var _spUseDefaultFocus = true;";
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ToolBar), "_declareFocusVar", text);
			}
		}

		// Token: 0x0600A111 RID: 41233 RVA: 0x00415960 File Offset: 0x00413B60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			if (!this.RenderIfEmpty && !this.RptControls.HasVisibleChildControls && !this.RightRptControls.HasVisibleChildControls)
			{
				return;
			}
			if (this.FocusOnToolbar)
			{
				this.RptControls.BeforeControlHtml = "<td class=\"ms-toolbar\" nowrap=\"nowrap\" id = \"_spFocusHere\">";
				this.RightRptControls.BeforeControlHtml = "<td class=\"ms-toolbar\" nowrap=\"nowrap\" id = \"_spFocusHere\">";
			}
			base.Render(output);
		}

		// Token: 0x04005CB1 RID: 23729
		private const string strCssClass = "ms-toolbar";

		// Token: 0x04005CB2 RID: 23730
		private const string strSeparatorHtml = "<td class='ms-separator'>{0}</td>";

		// Token: 0x04005CB3 RID: 23731
		private ITemplate _Template_Buttons;

		// Token: 0x04005CB4 RID: 23732
		private ITemplate _Template_RightButtons;

		// Token: 0x04005CB5 RID: 23733
		private string _buttonSeparator;

		// Token: 0x04005CB6 RID: 23734
		private string _rightButtonSeparator;

		// Token: 0x04005CB7 RID: 23735
		protected RepeatedControls RptControls;

		// Token: 0x04005CB8 RID: 23736
		protected RepeatedControls RightRptControls;

		// Token: 0x04005CB9 RID: 23737
		private bool _btoolbarFocus;
	}
}
