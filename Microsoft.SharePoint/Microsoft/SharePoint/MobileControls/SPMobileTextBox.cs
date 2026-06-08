using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FA RID: 9722
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileTextBox : TextBox
	{
		// Token: 0x06017AE3 RID: 96995 RVA: 0x008FF20A File Offset: 0x008FD40A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadPrivateViewState(object state)
		{
			base.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
		}

		// Token: 0x06017AE4 RID: 96996 RVA: 0x008FF21D File Offset: 0x008FD41D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SavePrivateViewState()
		{
			return base.Text;
		}

		// Token: 0x17007205 RID: 29189
		// (get) Token: 0x06017AE5 RID: 96997 RVA: 0x008FF225 File Offset: 0x008FD425
		// (set) Token: 0x06017AE6 RID: 96998 RVA: 0x008FF22D File Offset: 0x008FD42D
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

		// Token: 0x0400F2A6 RID: 62118
		private SPMobileTextDirection m_Direction;
	}
}
