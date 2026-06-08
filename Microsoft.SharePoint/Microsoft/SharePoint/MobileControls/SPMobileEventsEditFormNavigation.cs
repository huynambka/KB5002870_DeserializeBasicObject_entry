using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268C RID: 9868
	[Obsolete("Use SPMobileEditFormNavigation class instead.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileEventsEditFormNavigation : SPMobileEditFormNavigation
	{
		// Token: 0x17007339 RID: 29497
		// (get) Token: 0x06017DC8 RID: 97736 RVA: 0x0090913C File Offset: 0x0090733C
		protected override bool DisplayNavigation
		{
			get
			{
				SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(this.Item);
				return recurrenceEventType != SPRecurrenceEventType.Event_Excp_Delete && recurrenceEventType != SPRecurrenceEventType.Event_Recurring && !SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext) && base.DisplayNavigation;
			}
		}
	}
}
