using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewPersonalScheduleText");
			}
			if (List.BaseTemplate != SPListTemplateType.Events && View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewItemText");
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewScheduleText");
		}
	}
}
