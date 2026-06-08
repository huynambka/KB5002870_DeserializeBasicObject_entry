using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileEventsSaveNavigation : SPMobileSaveNavigation
{
	private SPTimeZone TimeZone
	{
		get
		{
			if (Web != null && Web.RegionalSettings != null)
			{
				return Web.RegionalSettings.TimeZone;
			}
			return null;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (base.DisplayNavigation)
			{
				return !SPMobileUtility.NeedRecurrenceId(Item, SharePointContext);
			}
			return base.DisplayNavigation;
		}
	}

	public override bool TrySaveItem()
	{
		if (PageType == PAGETYPE.PAGE_DISPLAYFORM)
		{
			return false;
		}
		string fieldName = "fAllDayEvent";
		bool booleanFieldValue = SPMobileUtility.GetBooleanFieldValue(Item, fieldName);
		string fieldName2 = "EventDate";
		string fieldName3 = "EndDate";
		bool flag = SPMobileUtility.IsValidField(Item, fieldName2);
		bool flag2 = SPMobileUtility.IsValidField(Item, fieldName3);
		if (booleanFieldValue && flag && flag2)
		{
			object obj = ListItem[fieldName2];
			object obj2 = ListItem[fieldName3];
			if (obj is DateTime && obj2 is DateTime)
			{
				DateTime date = ((DateTime)obj).Date;
				DateTime date2 = new DateTime(((DateTime)obj2).Year, ((DateTime)obj2).Month, ((DateTime)obj2).Day, 23, 59, 0, new GregorianCalendar());
				ListItem[fieldName2] = TimeZone.UTCToLocalTime(date);
				ListItem[fieldName3] = TimeZone.UTCToLocalTime(date2);
			}
		}
		if (List.ContentTypesEnabled && List.ContentTypes.Count > 0)
		{
			ListItem["ContentTypeId"] = List.ContentTypes[0].Id;
		}
		return base.TrySaveItem();
	}
}
