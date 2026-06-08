using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C5 RID: 9669
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x17007131 RID: 28977
		// (get) Token: 0x06017957 RID: 96599 RVA: 0x008F9968 File Offset: 0x008F7B68
		protected override bool DisplayNavigation
		{
			get
			{
				if (base.DisplayNavigation)
				{
					return !SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext);
				}
				return base.DisplayNavigation;
			}
		}
	}
}
