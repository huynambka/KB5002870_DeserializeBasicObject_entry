using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8F RID: 3471
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PageRenderMode : SPControl
	{
		// Token: 0x17002D00 RID: 11520
		// (get) Token: 0x060095D4 RID: 38356 RVA: 0x00403A5D File Offset: 0x00401C5D
		// (set) Token: 0x060095D5 RID: 38357 RVA: 0x00403A65 File Offset: 0x00401C65
		public PageRenderModeType RenderModeType
		{
			get
			{
				return this.renderModeType;
			}
			set
			{
				this.renderModeType = value;
			}
		}

		// Token: 0x0400536A RID: 21354
		private PageRenderModeType renderModeType = PageRenderModeType.MinimalDownload;
	}
}
