using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000F70 RID: 3952
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ActionBar : UserControl
	{
		// Token: 0x17003105 RID: 12549
		// (get) Token: 0x0600A0C3 RID: 41155 RVA: 0x00413D00 File Offset: 0x00411F00
		// (set) Token: 0x0600A0C4 RID: 41156 RVA: 0x00413D29 File Offset: 0x00411F29
		public string HeaderText
		{
			get
			{
				object obj = this.ViewState["HeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return null;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		// Token: 0x17003106 RID: 12550
		// (get) Token: 0x0600A0C5 RID: 41157 RVA: 0x00413D3C File Offset: 0x00411F3C
		// (set) Token: 0x0600A0C6 RID: 41158 RVA: 0x00413D44 File Offset: 0x00411F44
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Links
		{
			get
			{
				return this.template_Links;
			}
			set
			{
				this.template_Links = value;
			}
		}

		// Token: 0x17003107 RID: 12551
		// (get) Token: 0x0600A0C7 RID: 41159 RVA: 0x00413D4D File Offset: 0x00411F4D
		public Control Links
		{
			get
			{
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion < 4)
				{
					return this.LinkControls;
				}
				return this.LinkControlsV4;
			}
		}

		// Token: 0x0600A0C8 RID: 41160 RVA: 0x00413D81 File Offset: 0x00411F81
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Links != null)
			{
				this.Links.Controls.Clear();
				this.Template_Links.InstantiateIn(this.Links);
			}
		}

		// Token: 0x0600A0C9 RID: 41161 RVA: 0x00413DB3 File Offset: 0x00411FB3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.HeaderLabel != null)
			{
				this.HeaderLabel.Text = SPHttpUtility.HtmlEncode(this.HeaderText);
			}
		}

		// Token: 0x04005C85 RID: 23685
		protected Control LinkControls;

		// Token: 0x04005C86 RID: 23686
		protected Control LinkControlsV4;

		// Token: 0x04005C87 RID: 23687
		protected Label HeaderLabel;

		// Token: 0x04005C88 RID: 23688
		private ITemplate template_Links;
	}
}
