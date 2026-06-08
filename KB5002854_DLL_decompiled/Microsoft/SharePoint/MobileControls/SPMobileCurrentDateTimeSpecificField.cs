using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
