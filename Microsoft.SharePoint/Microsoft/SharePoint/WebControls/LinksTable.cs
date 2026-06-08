using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F6D RID: 3949
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class LinksTable : UserControl
	{
		// Token: 0x170030F6 RID: 12534
		// (get) Token: 0x0600A09E RID: 41118 RVA: 0x00413253 File Offset: 0x00411453
		// (set) Token: 0x0600A09F RID: 41119 RVA: 0x0041325B File Offset: 0x0041145B
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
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

		// Token: 0x170030F7 RID: 12535
		// (get) Token: 0x0600A0A0 RID: 41120 RVA: 0x00413264 File Offset: 0x00411464
		public Control Links
		{
			get
			{
				return this.RptControls;
			}
		}

		// Token: 0x0600A0A1 RID: 41121 RVA: 0x0041326C File Offset: 0x0041146C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Links != null)
			{
				this.Template_Links.InstantiateIn(this.RptControls);
			}
		}

		// Token: 0x04005C4E RID: 23630
		private ITemplate _Template_Links;

		// Token: 0x04005C4F RID: 23631
		protected Control RptControls;
	}
}
