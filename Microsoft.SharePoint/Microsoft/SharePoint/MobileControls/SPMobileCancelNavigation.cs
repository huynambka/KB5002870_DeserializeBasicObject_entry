using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002668 RID: 9832
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileCancelNavigation : SPMobileButtonNavigation
	{
		// Token: 0x170072F1 RID: 29425
		// (get) Token: 0x06017D23 RID: 97571 RVA: 0x0090763C File Offset: 0x0090583C
		// (set) Token: 0x06017D24 RID: 97572 RVA: 0x0090769C File Offset: 0x0090589C
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (string.IsNullOrEmpty(base.RedirectUrl))
				{
					string text = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
					SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
					if (viewMode != SPMobilePageViewMode.Simple)
					{
						text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
					}
					base.RedirectUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(text);
				}
				return base.RedirectUrl;
			}
			set
			{
				base.RedirectUrl = value;
			}
		}
	}
}
