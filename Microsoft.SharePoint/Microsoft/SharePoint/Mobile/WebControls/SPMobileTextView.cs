using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002590 RID: 9616
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileTextView : Literal
	{
		// Token: 0x170070E3 RID: 28899
		// (get) Token: 0x06017872 RID: 96370 RVA: 0x008F6445 File Offset: 0x008F4645
		// (set) Token: 0x06017873 RID: 96371 RVA: 0x008F644D File Offset: 0x008F464D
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

		// Token: 0x0400F225 RID: 61989
		private SPMobileTextDirection m_Direction;
	}
}
