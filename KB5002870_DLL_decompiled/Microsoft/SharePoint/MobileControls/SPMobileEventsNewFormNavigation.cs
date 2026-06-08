using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileEventsNewFormNavigation : SPMobileNewFormNavigation
{
	public override string Text
	{
		get
		{
			if (List.EnablePeopleSelector)
			{
				return SPResource.GetString("MobileNewPersonalScheduleText");
			}
			if (List.BaseTemplate != SPListTemplateType.Events && View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
			{
				return SPResource.GetString("MobileNewItemText");
			}
			return SPResource.GetString("MobileNewScheduleText");
		}
	}
}
