using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F78 RID: 3960
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ViewHeader : UserControl
	{
		// Token: 0x17003135 RID: 12597
		// (get) Token: 0x0600A14D RID: 41293 RVA: 0x00416678 File Offset: 0x00414878
		// (set) Token: 0x0600A14E RID: 41294 RVA: 0x004166A5 File Offset: 0x004148A5
		public string HeaderText
		{
			get
			{
				string text = this.ViewState["HeaderText"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		// Token: 0x17003136 RID: 12598
		// (get) Token: 0x0600A14F RID: 41295 RVA: 0x004166B8 File Offset: 0x004148B8
		// (set) Token: 0x0600A150 RID: 41296 RVA: 0x004166E1 File Offset: 0x004148E1
		public bool UseFullWidth
		{
			get
			{
				object obj = this.ViewState["UseFullWidth"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["UseFullWidth"] = value;
			}
		}

		// Token: 0x17003137 RID: 12599
		// (get) Token: 0x0600A151 RID: 41297 RVA: 0x004166F9 File Offset: 0x004148F9
		// (set) Token: 0x0600A152 RID: 41298 RVA: 0x00416710 File Offset: 0x00414910
		public string InlineStyle
		{
			get
			{
				return this.ViewState["ViewHeaderInlineStyle"] as string;
			}
			set
			{
				this.ViewState["ViewHeaderInlineStyle"] = value;
			}
		}

		// Token: 0x17003138 RID: 12600
		// (get) Token: 0x0600A153 RID: 41299 RVA: 0x00416724 File Offset: 0x00414924
		protected string ExtraAttributesToRender
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.UseFullWidth)
				{
					stringBuilder.Append(" width=\"100%\" ");
				}
				if (!string.IsNullOrEmpty(this.InlineStyle))
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "style=\"{0}\"", new object[] { this.InlineStyle });
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17003139 RID: 12601
		// (get) Token: 0x0600A154 RID: 41300 RVA: 0x00416780 File Offset: 0x00414980
		// (set) Token: 0x0600A155 RID: 41301 RVA: 0x004167A9 File Offset: 0x004149A9
		public bool AutoFitWidthToContents
		{
			get
			{
				object obj = this.ViewState["AutoFitWidthToContents"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoFitWidthToContents"] = value;
			}
		}

		// Token: 0x1700313A RID: 12602
		// (get) Token: 0x0600A156 RID: 41302 RVA: 0x004167C1 File Offset: 0x004149C1
		// (set) Token: 0x0600A157 RID: 41303 RVA: 0x004167C9 File Offset: 0x004149C9
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Left
		{
			get
			{
				return this._Template_Left;
			}
			set
			{
				this._Template_Left = value;
			}
		}

		// Token: 0x1700313B RID: 12603
		// (get) Token: 0x0600A158 RID: 41304 RVA: 0x004167D2 File Offset: 0x004149D2
		// (set) Token: 0x0600A159 RID: 41305 RVA: 0x004167DA File Offset: 0x004149DA
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Center
		{
			get
			{
				return this._Template_Center;
			}
			set
			{
				this._Template_Center = value;
			}
		}

		// Token: 0x1700313C RID: 12604
		// (get) Token: 0x0600A15A RID: 41306 RVA: 0x004167E3 File Offset: 0x004149E3
		// (set) Token: 0x0600A15B RID: 41307 RVA: 0x004167EB File Offset: 0x004149EB
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate Template_Right
		{
			get
			{
				return this._Template_Right;
			}
			set
			{
				this._Template_Right = value;
			}
		}

		// Token: 0x0600A15C RID: 41308 RVA: 0x004167F4 File Offset: 0x004149F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Left != null)
			{
				this.LeftPlaceHolder.Controls.Clear();
				this.Template_Left.InstantiateIn(this.LeftPlaceHolder);
			}
			if (this.Template_Center != null)
			{
				this.CenterPlaceHolder.Controls.Clear();
				this.Template_Center.InstantiateIn(this.CenterPlaceHolder);
			}
			if (this.Template_Right != null)
			{
				this.RightPlaceHolder.Controls.Clear();
				this.Template_Right.InstantiateIn(this.RightPlaceHolder);
			}
		}

		// Token: 0x0600A15D RID: 41309 RVA: 0x00416884 File Offset: 0x00414A84
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Template_Left == null)
			{
				this.HeaderTextLiteral.Text = SPHttpUtility.HtmlEncode(this.HeaderText);
			}
			if (this.AutoFitWidthToContents)
			{
				Unit unit = new Unit(1.0, UnitType.Percentage);
				if (this.Cell1 != null)
				{
					this.Cell1.Width = unit;
				}
				if (this.Cell2 != null)
				{
					this.Cell2.Width = unit;
				}
			}
		}

		// Token: 0x04005CC7 RID: 23751
		private ITemplate _Template_Left;

		// Token: 0x04005CC8 RID: 23752
		private ITemplate _Template_Center;

		// Token: 0x04005CC9 RID: 23753
		private ITemplate _Template_Right;

		// Token: 0x04005CCA RID: 23754
		protected PlaceHolder LeftPlaceHolder;

		// Token: 0x04005CCB RID: 23755
		protected Literal HeaderTextLiteral;

		// Token: 0x04005CCC RID: 23756
		protected PlaceHolder CenterPlaceHolder;

		// Token: 0x04005CCD RID: 23757
		protected PlaceHolder RightPlaceHolder;

		// Token: 0x04005CCE RID: 23758
		protected TableCell Cell1;

		// Token: 0x04005CCF RID: 23759
		protected TableCell Cell2;
	}
}
