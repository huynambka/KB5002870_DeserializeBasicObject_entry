using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002205 RID: 8709
	[ParseChildren(ChildrenAsProperties = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AjaxDelta : WebControl
	{
		// Token: 0x0601563D RID: 87613 RVA: 0x0083AB00 File Offset: 0x00838D00
		public AjaxDelta()
		{
			this._container = true;
		}

		// Token: 0x170065B5 RID: 26037
		// (get) Token: 0x0601563E RID: 87614 RVA: 0x0083AB0F File Offset: 0x00838D0F
		// (set) Token: 0x0601563F RID: 87615 RVA: 0x0083AB17 File Offset: 0x00838D17
		public bool Container
		{
			get
			{
				return this._container;
			}
			set
			{
				this._container = value;
			}
		}

		// Token: 0x170065B6 RID: 26038
		// (get) Token: 0x06015640 RID: 87616 RVA: 0x0083AB20 File Offset: 0x00838D20
		// (set) Token: 0x06015641 RID: 87617 RVA: 0x0083AB28 File Offset: 0x00838D28
		public bool IsMainContent
		{
			get
			{
				return this._isMainContent;
			}
			set
			{
				this._isMainContent = value;
			}
		}

		// Token: 0x170065B7 RID: 26039
		// (get) Token: 0x06015642 RID: 87618 RVA: 0x0083AB31 File Offset: 0x00838D31
		// (set) Token: 0x06015643 RID: 87619 RVA: 0x0083AB39 File Offset: 0x00838D39
		public bool BlockElement { get; set; }

		// Token: 0x170065B8 RID: 26040
		// (get) Token: 0x06015644 RID: 87620 RVA: 0x0083AB42 File Offset: 0x00838D42
		// (set) Token: 0x06015645 RID: 87621 RVA: 0x0083AB4A File Offset: 0x00838D4A
		[Category("Important")]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x170065B9 RID: 26041
		// (get) Token: 0x06015646 RID: 87622 RVA: 0x0083AB53 File Offset: 0x00838D53
		protected override HtmlTextWriterTag TagKey
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.BlockElement)
				{
					return HtmlTextWriterTag.Span;
				}
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x06015647 RID: 87623 RVA: 0x0083AB62 File Offset: 0x00838D62
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!DeltaPage.IsStartPage)
			{
				base.OnLoad(e);
			}
		}

		// Token: 0x06015648 RID: 87624 RVA: 0x0083AB72 File Offset: 0x00838D72
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (DeltaPage.IsStartPage)
			{
				this.Controls.Clear();
				return;
			}
			base.OnInit(e);
		}

		// Token: 0x06015649 RID: 87625 RVA: 0x0083AB90 File Offset: 0x00838D90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.ClientIDMode = ClientIDMode.Static;
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (deltaPage != null && !deltaPage.RenderDelta && DeltaPage.IsStartPage)
			{
				if (this.IsMainContent)
				{
					SPPageContentManager.RegisterStartupScript(this, typeof(AjaxDelta), "phMain", "var phMain = '" + this.ClientID + "';");
				}
				deltaPage.RegisterAjaxDelta(this);
			}
			if (!DeltaPage.IsStartPage)
			{
				base.OnPreRender(e);
			}
		}

		// Token: 0x0601564A RID: 87626 RVA: 0x0083AC09 File Offset: 0x00838E09
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderChildren(HtmlTextWriter output)
		{
			if (!DeltaPage.IsStartPage)
			{
				base.RenderChildren(output);
			}
		}

		// Token: 0x0601564B RID: 87627 RVA: 0x0083AC1C File Offset: 0x00838E1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				TextWriter output = deltaPage.Output;
				deltaPage.Output = deltaPage.DirectOutput;
				this.RenderChildren(deltaPage.DirectOutput);
				DeltaPage.EncodeString(deltaPage.DeltaOutput, "controlDelta", this.ClientID, deltaPage.CurrentID.ToString("D", CultureInfo.InvariantCulture));
				deltaPage.DirectOutput.Write(deltaPage.DeltaBoundary);
				deltaPage.Output = output;
				return;
			}
			if (this.Container)
			{
				base.Render(writer);
				return;
			}
			base.RenderChildren(writer);
		}

		// Token: 0x0400DDF3 RID: 56819
		private bool _container;

		// Token: 0x0400DDF4 RID: 56820
		private bool _isMainContent;
	}
}
