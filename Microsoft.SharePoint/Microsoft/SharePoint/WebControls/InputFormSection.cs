using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F68 RID: 3944
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class InputFormSection : UserControl
	{
		// Token: 0x170030DE RID: 12510
		// (get) Token: 0x0600A063 RID: 41059 RVA: 0x00412B1F File Offset: 0x00410D1F
		// (set) Token: 0x0600A064 RID: 41060 RVA: 0x00412B27 File Offset: 0x00410D27
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate Template_Title
		{
			get
			{
				return this._Template_Title;
			}
			set
			{
				this._Template_Title = value;
			}
		}

		// Token: 0x170030DF RID: 12511
		// (get) Token: 0x0600A065 RID: 41061 RVA: 0x00412B30 File Offset: 0x00410D30
		// (set) Token: 0x0600A066 RID: 41062 RVA: 0x00412B38 File Offset: 0x00410D38
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Description
		{
			get
			{
				return this._Template_Description;
			}
			set
			{
				this._Template_Description = value;
			}
		}

		// Token: 0x170030E0 RID: 12512
		// (get) Token: 0x0600A067 RID: 41063 RVA: 0x00412B41 File Offset: 0x00410D41
		// (set) Token: 0x0600A068 RID: 41064 RVA: 0x00412B49 File Offset: 0x00410D49
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_InputFormControls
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

		// Token: 0x170030E1 RID: 12513
		// (get) Token: 0x0600A069 RID: 41065 RVA: 0x00412B54 File Offset: 0x00410D54
		// (set) Token: 0x0600A06A RID: 41066 RVA: 0x00412B81 File Offset: 0x00410D81
		public string Title
		{
			get
			{
				string text = this.ViewState["Title"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x170030E2 RID: 12514
		// (get) Token: 0x0600A06B RID: 41067 RVA: 0x00412B94 File Offset: 0x00410D94
		// (set) Token: 0x0600A06C RID: 41068 RVA: 0x00412BC1 File Offset: 0x00410DC1
		public string Description
		{
			get
			{
				string text = this.ViewState["Description"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Description"] = value;
			}
		}

		// Token: 0x170030E3 RID: 12515
		// (get) Token: 0x0600A06D RID: 41069 RVA: 0x00412BD4 File Offset: 0x00410DD4
		// (set) Token: 0x0600A06E RID: 41070 RVA: 0x00412C00 File Offset: 0x00410E00
		internal bool UseFieldset
		{
			get
			{
				object obj = this.ViewState["InputFormSection_UseFieldset"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["InputFormSection_UseFieldset"] = value;
				if (value)
				{
					base.Attributes["InputFormSection_UseFieldset"] = "1";
					return;
				}
				base.Attributes.Remove("InputFormSection_UseFieldset");
			}
		}

		// Token: 0x170030E4 RID: 12516
		// (get) Token: 0x0600A06F RID: 41071 RVA: 0x00412C4C File Offset: 0x00410E4C
		// (set) Token: 0x0600A070 RID: 41072 RVA: 0x00412C75 File Offset: 0x00410E75
		public bool Collapsible
		{
			get
			{
				object obj = this.ViewState["Collapsible"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Collapsible"] = value;
			}
		}

		// Token: 0x170030E5 RID: 12517
		// (get) Token: 0x0600A071 RID: 41073 RVA: 0x00412C90 File Offset: 0x00410E90
		// (set) Token: 0x0600A072 RID: 41074 RVA: 0x00412CB9 File Offset: 0x00410EB9
		public bool Collapsed
		{
			get
			{
				object obj = this.ViewState["Collapsed"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Collapsed"] = value;
			}
		}

		// Token: 0x170030E6 RID: 12518
		// (get) Token: 0x0600A073 RID: 41075 RVA: 0x00412CD4 File Offset: 0x00410ED4
		// (set) Token: 0x0600A074 RID: 41076 RVA: 0x00412CFD File Offset: 0x00410EFD
		public bool Padding
		{
			get
			{
				object obj = this.ViewState["Padding"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Padding"] = value;
			}
		}

		// Token: 0x170030E7 RID: 12519
		// (get) Token: 0x0600A075 RID: 41077 RVA: 0x00412D18 File Offset: 0x00410F18
		// (set) Token: 0x0600A076 RID: 41078 RVA: 0x00412D41 File Offset: 0x00410F41
		public bool TopBorder
		{
			get
			{
				object obj = this.ViewState["TopBorder"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["TopBorder"] = value;
			}
		}

		// Token: 0x170030E8 RID: 12520
		// (get) Token: 0x0600A077 RID: 41079 RVA: 0x00412D5C File Offset: 0x00410F5C
		// (set) Token: 0x0600A078 RID: 41080 RVA: 0x00412D85 File Offset: 0x00410F85
		public bool TopPadding
		{
			get
			{
				object obj = this.ViewState["TopPadding"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["TopPadding"] = value;
			}
		}

		// Token: 0x170030E9 RID: 12521
		// (get) Token: 0x0600A079 RID: 41081 RVA: 0x00412D9D File Offset: 0x00410F9D
		public string ImageClientId
		{
			get
			{
				return this.ImgHideShow.ClientID;
			}
		}

		// Token: 0x170030EA RID: 12522
		// (get) Token: 0x0600A07A RID: 41082 RVA: 0x00412DAA File Offset: 0x00410FAA
		public Control InputFormControlContainer
		{
			get
			{
				return this.PlaceHolderControls;
			}
		}

		// Token: 0x0600A07B RID: 41083 RVA: 0x00412DB4 File Offset: 0x00410FB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Title != null)
			{
				this.PlaceHolderTitle.Controls.Clear();
				this.Template_Title.InstantiateIn(this.PlaceHolderTitle);
			}
			if (this.Template_Description != null)
			{
				this.PlaceHolderDescription.Controls.Clear();
				this.Template_Description.InstantiateIn(this.PlaceHolderDescription);
			}
			if (this.Template_InputFormControls != null)
			{
				this.PlaceHolderControls.Controls.Clear();
				this.Template_InputFormControls.InstantiateIn(this.PlaceHolderControls);
			}
		}

		// Token: 0x0600A07C RID: 41084 RVA: 0x00412E44 File Offset: 0x00411044
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Template_Title == null)
			{
				this.LiteralTitle.Text = SPHttpUtility.HtmlEncode(this.Title);
			}
			if (this.Template_Description == null)
			{
				this.LiteralDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Description);
			}
		}

		// Token: 0x04005C33 RID: 23603
		private const string c_UserFieldSetSessionName = "InputFormSection_UseFieldset";

		// Token: 0x04005C34 RID: 23604
		private ITemplate _Template_Title;

		// Token: 0x04005C35 RID: 23605
		private ITemplate _Template_Description;

		// Token: 0x04005C36 RID: 23606
		private ITemplate _Template_Controls;

		// Token: 0x04005C37 RID: 23607
		protected PlaceHolder PlaceHolderTitle;

		// Token: 0x04005C38 RID: 23608
		protected PlaceHolder PlaceHolderDescription;

		// Token: 0x04005C39 RID: 23609
		protected PlaceHolder PlaceHolderControls;

		// Token: 0x04005C3A RID: 23610
		protected Literal LiteralTitle;

		// Token: 0x04005C3B RID: 23611
		protected Literal LiteralDescription;

		// Token: 0x04005C3C RID: 23612
		protected Image ImgHideShow;
	}
}
