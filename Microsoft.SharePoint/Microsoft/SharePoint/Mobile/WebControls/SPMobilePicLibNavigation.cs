using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C1 RID: 9665
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePicLibNavigation : SPMobileComponent
	{
		// Token: 0x06017949 RID: 96585 RVA: 0x008F95FC File Offset: 0x008F77FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPMobileSwitchPageViewNavigation spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Simple;
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
			spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Detail;
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
			spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Thumbnail;
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
		}
	}
}
