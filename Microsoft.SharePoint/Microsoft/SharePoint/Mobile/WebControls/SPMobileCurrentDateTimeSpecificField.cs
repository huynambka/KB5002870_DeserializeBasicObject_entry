using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002538 RID: 9528
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCurrentDateTimeSpecificField : SPMobileDateTimeField
	{
		// Token: 0x17007001 RID: 28673
		// (get) Token: 0x06017666 RID: 95846 RVA: 0x008EDCA4 File Offset: 0x008EBEA4
		// (set) Token: 0x06017667 RID: 95847 RVA: 0x008EDCF2 File Offset: 0x008EBEF2
		public override object ItemFieldValue
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_NEWFORM && this.RegionalSettings != null && this.RegionalSettings.TimeZone != null)
				{
					SPTimeZone timeZone = this.RegionalSettings.TimeZone;
					return timeZone.UTCToLocalTime(DateTime.UtcNow);
				}
				return base.ItemFieldValue;
			}
			set
			{
				base.ItemFieldValue = value;
			}
		}
	}
}
