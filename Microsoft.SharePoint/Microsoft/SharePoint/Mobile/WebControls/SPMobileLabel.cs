using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258E RID: 9614
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLabel : Label
	{
		// Token: 0x0601786A RID: 96362 RVA: 0x008F63F8 File Offset: 0x008F45F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object state)
		{
			base.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601786B RID: 96363 RVA: 0x008F640B File Offset: 0x008F460B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveViewState()
		{
			return base.Text;
		}

		// Token: 0x170070E1 RID: 28897
		// (get) Token: 0x0601786C RID: 96364 RVA: 0x008F6413 File Offset: 0x008F4613
		// (set) Token: 0x0601786D RID: 96365 RVA: 0x008F641B File Offset: 0x008F461B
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

		// Token: 0x0400F222 RID: 61986
		internal string StyleReference;

		// Token: 0x0400F223 RID: 61987
		private SPMobileTextDirection m_Direction;
	}
}
