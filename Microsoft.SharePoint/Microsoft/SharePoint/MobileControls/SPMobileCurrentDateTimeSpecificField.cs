using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025EE RID: 9710
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCurrentDateTimeSpecificField : SPMobileDateTimeField
	{
		// Token: 0x170071CF RID: 29135
		// (get) Token: 0x06017A8C RID: 96908 RVA: 0x008FDE84 File Offset: 0x008FC084
		// (set) Token: 0x06017A8D RID: 96909 RVA: 0x008FDED2 File Offset: 0x008FC0D2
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
