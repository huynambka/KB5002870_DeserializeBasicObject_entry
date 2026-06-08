using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002227 RID: 8743
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListMenu : Menu
	{
		// Token: 0x170065FE RID: 26110
		// (get) Token: 0x06015763 RID: 87907 RVA: 0x00840163 File Offset: 0x0083E363
		// (set) Token: 0x06015764 RID: 87908 RVA: 0x0084016B File Offset: 0x0083E36B
		public string SelectedCssClass
		{
			get
			{
				return this.m_strSelectedCssClass;
			}
			set
			{
				this.m_strSelectedCssClass = value;
			}
		}

		// Token: 0x170065FF RID: 26111
		// (get) Token: 0x06015765 RID: 87909 RVA: 0x00840174 File Offset: 0x0083E374
		// (set) Token: 0x06015766 RID: 87910 RVA: 0x0084017C File Offset: 0x0083E37C
		public string TextDirection { get; set; }

		// Token: 0x0400DE5E RID: 56926
		private string m_strSelectedCssClass = string.Empty;
	}
}
