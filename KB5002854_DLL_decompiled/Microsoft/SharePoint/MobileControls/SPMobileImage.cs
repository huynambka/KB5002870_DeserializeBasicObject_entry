using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileImage : Image
{
	public override int VisibleWeight
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Weightless)
			{
				return 0;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(1664431989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileImage.VisibleWeight: {0} is null.", contextWeb);
			}
			return SPMobileUtility.GetMobileConfigValueAsInt(contextWeb, "mobile_paginationweight");
		}
	}

	public bool Weightless { get; set; }
}
