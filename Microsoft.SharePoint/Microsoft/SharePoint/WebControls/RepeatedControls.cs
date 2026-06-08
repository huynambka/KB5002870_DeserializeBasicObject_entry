using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D55 RID: 3413
	[ParseChildren(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class RepeatedControls : Control, INamingContainer
	{
		// Token: 0x17002BEE RID: 11246
		// (get) Token: 0x0600928A RID: 37514 RVA: 0x003F0A35 File Offset: 0x003EEC35
		// (set) Token: 0x0600928B RID: 37515 RVA: 0x003F0A4B File Offset: 0x003EEC4B
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string HeaderHtml
		{
			get
			{
				if (this._headerHtml != null)
				{
					return this._headerHtml;
				}
				return string.Empty;
			}
			set
			{
				this._headerHtml = value;
			}
		}

		// Token: 0x17002BEF RID: 11247
		// (get) Token: 0x0600928C RID: 37516 RVA: 0x003F0A54 File Offset: 0x003EEC54
		// (set) Token: 0x0600928D RID: 37517 RVA: 0x003F0A6A File Offset: 0x003EEC6A
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string FooterHtml
		{
			get
			{
				if (this._footerHtml != null)
				{
					return this._footerHtml;
				}
				return string.Empty;
			}
			set
			{
				this._footerHtml = value;
			}
		}

		// Token: 0x17002BF0 RID: 11248
		// (get) Token: 0x0600928E RID: 37518 RVA: 0x003F0A73 File Offset: 0x003EEC73
		// (set) Token: 0x0600928F RID: 37519 RVA: 0x003F0A89 File Offset: 0x003EEC89
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string SeparatorHtml
		{
			get
			{
				if (this._separatorHtml != null)
				{
					return this._separatorHtml;
				}
				return string.Empty;
			}
			set
			{
				this._separatorHtml = value;
			}
		}

		// Token: 0x17002BF1 RID: 11249
		// (get) Token: 0x06009290 RID: 37520 RVA: 0x003F0A92 File Offset: 0x003EEC92
		// (set) Token: 0x06009291 RID: 37521 RVA: 0x003F0AA8 File Offset: 0x003EECA8
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string BeforeControlHtml
		{
			get
			{
				if (this._beforeControlHtml != null)
				{
					return this._beforeControlHtml;
				}
				return string.Empty;
			}
			set
			{
				this._beforeControlHtml = value;
			}
		}

		// Token: 0x17002BF2 RID: 11250
		// (get) Token: 0x06009292 RID: 37522 RVA: 0x003F0AB1 File Offset: 0x003EECB1
		// (set) Token: 0x06009293 RID: 37523 RVA: 0x003F0AC7 File Offset: 0x003EECC7
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string AfterControlHtml
		{
			get
			{
				if (this._afterControlHtml != null)
				{
					return this._afterControlHtml;
				}
				return string.Empty;
			}
			set
			{
				this._afterControlHtml = value;
			}
		}

		// Token: 0x17002BF3 RID: 11251
		// (get) Token: 0x06009294 RID: 37524 RVA: 0x003F0AD0 File Offset: 0x003EECD0
		// (set) Token: 0x06009295 RID: 37525 RVA: 0x003F0AF9 File Offset: 0x003EECF9
		public bool RenderIfEmpty
		{
			get
			{
				object obj = this.ViewState["RenderIfEmpty"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["RenderIfEmpty"] = value;
			}
		}

		// Token: 0x17002BF4 RID: 11252
		// (get) Token: 0x06009296 RID: 37526 RVA: 0x003F0B14 File Offset: 0x003EED14
		internal bool HasVisibleChildControls
		{
			get
			{
				this.EnsureChildControls();
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					if (control.Visible && !(control is LiteralControl))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17002BF5 RID: 11253
		// (get) Token: 0x06009297 RID: 37527 RVA: 0x003F0B84 File Offset: 0x003EED84
		// (set) Token: 0x06009298 RID: 37528 RVA: 0x003F0B8C File Offset: 0x003EED8C
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Controls
		{
			get
			{
				return this._Template_Controls;
			}
			set
			{
				this._Template_Controls = value;
			}
		}

		// Token: 0x06009299 RID: 37529 RVA: 0x003F0B95 File Offset: 0x003EED95
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Template_Controls != null)
			{
				this.Template_Controls.InstantiateIn(this);
			}
		}

		// Token: 0x0600929A RID: 37530 RVA: 0x003F0BAC File Offset: 0x003EEDAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (!this.Visible)
			{
				return;
			}
			this.EnsureChildControls();
			if (!this.RenderIfEmpty && !this.HasVisibleChildControls)
			{
				return;
			}
			bool flag = true;
			writer.Write(SPHttpUtility.NoEncode(this.HeaderHtml));
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				if (control.Visible && !(control is LiteralControl))
				{
					if (!flag)
					{
						writer.Write(SPHttpUtility.NoEncode(this.SeparatorHtml));
					}
					else
					{
						flag = false;
					}
					writer.Write(SPHttpUtility.NoEncode(this.BeforeControlHtml));
					control.RenderControl(writer);
					writer.Write(SPHttpUtility.NoEncode(this.AfterControlHtml));
				}
			}
			writer.Write(SPHttpUtility.NoEncode(this.FooterHtml));
		}

		// Token: 0x04005184 RID: 20868
		private string _headerHtml;

		// Token: 0x04005185 RID: 20869
		private string _footerHtml;

		// Token: 0x04005186 RID: 20870
		private string _separatorHtml;

		// Token: 0x04005187 RID: 20871
		private string _beforeControlHtml;

		// Token: 0x04005188 RID: 20872
		private string _afterControlHtml;

		// Token: 0x04005189 RID: 20873
		private ITemplate _Template_Controls;
	}
}
