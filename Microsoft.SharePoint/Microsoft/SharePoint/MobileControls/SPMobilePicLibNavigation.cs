using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268A RID: 9866
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePicLibNavigation : SPMobileComponent
	{
		// Token: 0x17007334 RID: 29492
		// (get) Token: 0x06017DBC RID: 97724 RVA: 0x00908FD3 File Offset: 0x009071D3
		// (set) Token: 0x06017DBD RID: 97725 RVA: 0x00908FDB File Offset: 0x009071DB
		public string FirstAccessKey { get; set; }

		// Token: 0x17007335 RID: 29493
		// (get) Token: 0x06017DBE RID: 97726 RVA: 0x00908FE4 File Offset: 0x009071E4
		// (set) Token: 0x06017DBF RID: 97727 RVA: 0x00908FEC File Offset: 0x009071EC
		public string SecondAccessKey { get; set; }

		// Token: 0x06017DC0 RID: 97728 RVA: 0x00908FF8 File Offset: 0x009071F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPMobileSwitchPageViewNavigation spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Simple;
				spmobileSwitchPageViewNavigation.AccessKey = this.FirstAccessKey;
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
			spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Detail;
				if (SPMobileUtility.GetViewMode() == SPMobilePageViewMode.Thumbnail)
				{
					spmobileSwitchPageViewNavigation.AccessKey = this.SecondAccessKey;
				}
				else
				{
					spmobileSwitchPageViewNavigation.AccessKey = this.FirstAccessKey;
				}
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
			spmobileSwitchPageViewNavigation = new SPMobileSwitchPageViewNavigation();
			if (spmobileSwitchPageViewNavigation != null)
			{
				spmobileSwitchPageViewNavigation.ViewMode = SPMobilePageViewMode.Thumbnail;
				spmobileSwitchPageViewNavigation.AccessKey = this.SecondAccessKey;
				this.Controls.Add(spmobileSwitchPageViewNavigation);
			}
		}
	}
}
