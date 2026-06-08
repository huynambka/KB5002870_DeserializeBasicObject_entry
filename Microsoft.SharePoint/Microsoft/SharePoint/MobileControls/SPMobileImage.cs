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
	// Token: 0x0200263C RID: 9788
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileImage : Image
	{
		// Token: 0x170072AB RID: 29355
		// (get) Token: 0x06017C68 RID: 97384 RVA: 0x00904E5C File Offset: 0x0090305C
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
					ULS.SendTraceTag(1664431989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileImage.VisibleWeight: {0} is null.", new object[] { contextWeb });
				}
				return SPMobileUtility.GetMobileConfigValueAsInt(contextWeb, "mobile_paginationweight");
			}
		}

		// Token: 0x170072AC RID: 29356
		// (get) Token: 0x06017C69 RID: 97385 RVA: 0x00904EAE File Offset: 0x009030AE
		// (set) Token: 0x06017C6A RID: 97386 RVA: 0x00904EB6 File Offset: 0x009030B6
		public bool Weightless { get; set; }
	}
}
