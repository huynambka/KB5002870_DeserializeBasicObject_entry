using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002636 RID: 9782
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLink : Link
	{
		// Token: 0x170072A7 RID: 29351
		// (get) Token: 0x06017C57 RID: 97367 RVA: 0x00904B78 File Offset: 0x00902D78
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
					ULS.SendTraceTag(1664431988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileLink.VisibleWeight: {0} is null.", new object[] { contextWeb });
				}
				return SPMobileUtility.GetMobileConfigValueAsInt(contextWeb, "mobile_paginationweight");
			}
		}

		// Token: 0x170072A8 RID: 29352
		// (get) Token: 0x06017C58 RID: 97368 RVA: 0x00904BCA File Offset: 0x00902DCA
		// (set) Token: 0x06017C59 RID: 97369 RVA: 0x00904BD2 File Offset: 0x00902DD2
		public bool Weightless { get; set; }

		// Token: 0x170072A9 RID: 29353
		// (get) Token: 0x06017C5A RID: 97370 RVA: 0x00904BDB File Offset: 0x00902DDB
		// (set) Token: 0x06017C5B RID: 97371 RVA: 0x00904BE3 File Offset: 0x00902DE3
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

		// Token: 0x0400F2E9 RID: 62185
		private SPMobileTextDirection m_Direction;
	}
}
