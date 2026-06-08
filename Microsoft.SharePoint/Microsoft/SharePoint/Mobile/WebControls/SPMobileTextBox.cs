using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002542 RID: 9538
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileTextBox : TextBox
	{
		// Token: 0x06017692 RID: 95890 RVA: 0x008EE54A File Offset: 0x008EC74A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object state)
		{
			base.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
		}

		// Token: 0x06017693 RID: 95891 RVA: 0x008EE55D File Offset: 0x008EC75D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveViewState()
		{
			return base.Text;
		}

		// Token: 0x17007012 RID: 28690
		// (get) Token: 0x06017694 RID: 95892 RVA: 0x008EE565 File Offset: 0x008EC765
		// (set) Token: 0x06017695 RID: 95893 RVA: 0x008EE56D File Offset: 0x008EC76D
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

		// Token: 0x0400F1AA RID: 61866
		private SPMobileTextDirection m_Direction;
	}
}
