using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258F RID: 9615
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLink : Link
	{
		// Token: 0x170070E2 RID: 28898
		// (get) Token: 0x0601786F RID: 96367 RVA: 0x008F642C File Offset: 0x008F462C
		// (set) Token: 0x06017870 RID: 96368 RVA: 0x008F6434 File Offset: 0x008F4634
		public SPMobileTextDirection Direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value;
			}
		}

		// Token: 0x0400F224 RID: 61988
		private SPMobileTextDirection m_Direction;
	}
}
