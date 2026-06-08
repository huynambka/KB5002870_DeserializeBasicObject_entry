using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCurrentDateTimeSpecificField : SPMobileDateTimeField
{
	public override object ItemFieldValue
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_NEWFORM && RegionalSettings != null && RegionalSettings.TimeZone != null)
			{
				SPTimeZone timeZone = RegionalSettings.TimeZone;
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
