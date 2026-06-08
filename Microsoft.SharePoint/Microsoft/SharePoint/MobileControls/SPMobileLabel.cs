using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002633 RID: 9779
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLabel : Label
	{
		// Token: 0x170072A4 RID: 29348
		// (get) Token: 0x06017C4B RID: 97355 RVA: 0x009049B8 File Offset: 0x00902BB8
		public override int VisibleWeight
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Weightless)
				{
					return 0;
				}
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (contextWeb == null)
				{
					ULS.SendTraceTag(1664431987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileLabel.VisibleWeight: {0} is null.", new object[] { contextWeb });
				}
				return SPMobileUtility.GetMobileConfigValueAsInt(contextWeb, "mobile_paginationweight");
			}
		}

		// Token: 0x170072A5 RID: 29349
		// (get) Token: 0x06017C4C RID: 97356 RVA: 0x00904A0A File Offset: 0x00902C0A
		// (set) Token: 0x06017C4D RID: 97357 RVA: 0x00904A12 File Offset: 0x00902C12
		public bool Weightless { get; set; }

		// Token: 0x06017C4E RID: 97358 RVA: 0x00904A1B File Offset: 0x00902C1B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadPrivateViewState(object state)
		{
			base.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
		}

		// Token: 0x06017C4F RID: 97359 RVA: 0x00904A2E File Offset: 0x00902C2E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SavePrivateViewState()
		{
			return base.Text;
		}

		// Token: 0x170072A6 RID: 29350
		// (get) Token: 0x06017C50 RID: 97360 RVA: 0x00904A36 File Offset: 0x00902C36
		// (set) Token: 0x06017C51 RID: 97361 RVA: 0x00904A3E File Offset: 0x00902C3E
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

		// Token: 0x0400F2E7 RID: 62183
		private SPMobileTextDirection m_Direction;
	}
}
