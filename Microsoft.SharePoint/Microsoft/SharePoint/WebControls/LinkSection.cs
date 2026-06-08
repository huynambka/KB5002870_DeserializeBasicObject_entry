using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F69 RID: 3945
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class LinkSection : UserControl
	{
		// Token: 0x170030EB RID: 12523
		// (get) Token: 0x0600A07E RID: 41086 RVA: 0x00412E9C File Offset: 0x0041109C
		// (set) Token: 0x0600A07F RID: 41087 RVA: 0x00412EC9 File Offset: 0x004110C9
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

		// Token: 0x170030EC RID: 12524
		// (get) Token: 0x0600A080 RID: 41088 RVA: 0x00412EDC File Offset: 0x004110DC
		// (set) Token: 0x0600A081 RID: 41089 RVA: 0x00412F09 File Offset: 0x00411109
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

		// Token: 0x170030ED RID: 12525
		// (get) Token: 0x0600A082 RID: 41090 RVA: 0x00412F1C File Offset: 0x0041111C
		// (set) Token: 0x0600A083 RID: 41091 RVA: 0x00412F24 File Offset: 0x00411124
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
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

		// Token: 0x170030EE RID: 12526
		// (get) Token: 0x0600A084 RID: 41092 RVA: 0x00412F2D File Offset: 0x0041112D
		// (set) Token: 0x0600A085 RID: 41093 RVA: 0x00412F35 File Offset: 0x00411135
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate Template_Image
		{
			get
			{
				return this._Template_Image;
			}
			set
			{
				this._Template_Image = value;
			}
		}

		// Token: 0x170030EF RID: 12527
		// (get) Token: 0x0600A086 RID: 41094 RVA: 0x00412F3E File Offset: 0x0041113E
		// (set) Token: 0x0600A087 RID: 41095 RVA: 0x00412F46 File Offset: 0x00411146
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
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

		// Token: 0x170030F0 RID: 12528
		// (get) Token: 0x0600A088 RID: 41096 RVA: 0x00412F4F File Offset: 0x0041114F
		// (set) Token: 0x0600A089 RID: 41097 RVA: 0x00412F57 File Offset: 0x00411157
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Links
		{
			get
			{
				return this._Template_Links;
			}
			set
			{
				this._Template_Links = value;
			}
		}

		// Token: 0x170030F1 RID: 12529
		// (get) Token: 0x0600A08A RID: 41098 RVA: 0x00412F60 File Offset: 0x00411160
		// (set) Token: 0x0600A08B RID: 41099 RVA: 0x00412F68 File Offset: 0x00411168
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_OtherControls
		{
			get
			{
				return this._Template_OtherControls;
			}
			set
			{
				this._Template_OtherControls = value;
			}
		}

		// Token: 0x170030F2 RID: 12530
		// (get) Token: 0x0600A08C RID: 41100 RVA: 0x00412F71 File Offset: 0x00411171
		public Control Links
		{
			get
			{
				return this.RptControls;
			}
		}

		// Token: 0x0600A08D RID: 41101 RVA: 0x00412F7C File Offset: 0x0041117C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Title != null && this.PlaceHolderTitle != null)
			{
				this.PlaceHolderTitle.Controls.Clear();
				this.Template_Title.InstantiateIn(this.PlaceHolderTitle);
			}
			if (this.Template_Image != null && this.PlaceHolderImage != null)
			{
				this.PlaceHolderImage.Controls.Clear();
				this.Template_Image.InstantiateIn(this.PlaceHolderImage);
			}
			if (this.Template_Description != null && this.PlaceHolderDescription != null)
			{
				this.PlaceHolderDescription.Controls.Clear();
				this.Template_Description.InstantiateIn(this.PlaceHolderDescription);
			}
			if (this.Template_Links != null && this.RptControls != null)
			{
				this.RptControls.Controls.Clear();
				this.Template_Links.InstantiateIn(this.RptControls);
			}
			if (this.Template_OtherControls != null && this.PlaceHolderOtherControls != null)
			{
				this.PlaceHolderOtherControls.Controls.Clear();
				this.Template_OtherControls.InstantiateIn(this.PlaceHolderOtherControls);
			}
		}

		// Token: 0x0600A08E RID: 41102 RVA: 0x00413088 File Offset: 0x00411288
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Template_Title == null && this.LiteralTitle != null)
			{
				this.LiteralTitle.Text = SPHttpUtility.HtmlEncode(this.Title);
			}
			if (this.Template_Description == null)
			{
				if (string.IsNullOrEmpty(this.Description) && this.PlaceHolderDescriptionRow != null)
				{
					this.PlaceHolderDescriptionRow.Visible = false;
					return;
				}
				if (this.LiteralDescription != null)
				{
					this.LiteralDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Description);
				}
			}
		}

		// Token: 0x04005C3D RID: 23613
		private ITemplate _Template_Title;

		// Token: 0x04005C3E RID: 23614
		private ITemplate _Template_Image;

		// Token: 0x04005C3F RID: 23615
		private ITemplate _Template_Description;

		// Token: 0x04005C40 RID: 23616
		private ITemplate _Template_Links;

		// Token: 0x04005C41 RID: 23617
		private ITemplate _Template_OtherControls;

		// Token: 0x04005C42 RID: 23618
		protected PlaceHolder PlaceHolderTitle;

		// Token: 0x04005C43 RID: 23619
		protected PlaceHolder PlaceHolderImage;

		// Token: 0x04005C44 RID: 23620
		protected PlaceHolder PlaceHolderDescription;

		// Token: 0x04005C45 RID: 23621
		protected PlaceHolder PlaceHolderDescriptionRow;

		// Token: 0x04005C46 RID: 23622
		protected PlaceHolder PlaceHolderOtherControls;

		// Token: 0x04005C47 RID: 23623
		protected Literal LiteralTitle;

		// Token: 0x04005C48 RID: 23624
		protected Literal LiteralDescription;

		// Token: 0x04005C49 RID: 23625
		protected Control RptControls;
	}
}
