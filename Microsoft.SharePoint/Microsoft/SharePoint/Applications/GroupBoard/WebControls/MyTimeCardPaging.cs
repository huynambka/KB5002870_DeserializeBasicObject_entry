using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358B RID: 13707
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyTimeCardPaging : WebControl
	{
		// Token: 0x1700A3A1 RID: 41889
		// (get) Token: 0x0601FDDF RID: 130527 RVA: 0x00B0B9DC File Offset: 0x00B09BDC
		// (set) Token: 0x0601FDE0 RID: 130528 RVA: 0x00B0B9E4 File Offset: 0x00B09BE4
		[TemplateContainer(typeof(MyTimeCardPagingContainer))]
		public ITemplate Template
		{
			get
			{
				return this.m_itemTemplate;
			}
			set
			{
				this.m_itemTemplate = value;
			}
		}

		// Token: 0x0601FDE1 RID: 130529 RVA: 0x00B0B9ED File Offset: 0x00B09BED
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnInit(e);
		}

		// Token: 0x0601FDE2 RID: 130530 RVA: 0x00B0B9FC File Offset: 0x00B09BFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			ITemplate template = this.Template;
			MyTimeCardPagingContainer myTimeCardPagingContainer = new MyTimeCardPagingContainer(SPAlternateUrl.ContextUri.AbsolutePath, new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString));
			this.Controls.Add(myTimeCardPagingContainer);
			template.InstantiateIn(myTimeCardPagingContainer);
		}

		// Token: 0x04019FD7 RID: 106455
		private ITemplate m_itemTemplate;
	}
}
