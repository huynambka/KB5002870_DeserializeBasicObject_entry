using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BC RID: 9660
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileCancelNavigation : SPMobileButtonNavigation
	{
		// Token: 0x17007128 RID: 28968
		// (get) Token: 0x06017939 RID: 96569 RVA: 0x008F9038 File Offset: 0x008F7238
		// (set) Token: 0x0601793A RID: 96570 RVA: 0x008F90CB File Offset: 0x008F72CB
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.PageType == PAGETYPE.PAGE_EDITFORM || this.PageType == PAGETYPE.PAGE_EDITFORMDIALOG)
				{
					base.RedirectUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
				}
				else if (string.IsNullOrEmpty(base.RedirectUrl))
				{
					string text = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
					SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
					if (viewMode != SPMobilePageViewMode.Simple)
					{
						text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
					}
					text = SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(text);
					base.RedirectUrl = text;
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
