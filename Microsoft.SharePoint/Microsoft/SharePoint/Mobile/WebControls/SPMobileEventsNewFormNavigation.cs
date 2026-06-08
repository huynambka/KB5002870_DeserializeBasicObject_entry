using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C3 RID: 9667
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileEventsNewFormNavigation : SPMobileNewFormNavigation
	{
		// Token: 0x1700712E RID: 28974
		// (get) Token: 0x06017951 RID: 96593 RVA: 0x008F9704 File Offset: 0x008F7904
		public override string Text
		{
			get
			{
				if (this.List.EnablePeopleSelector)
				{
					return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewPersonalScheduleText", new object[0]);
				}
				if (this.List.BaseTemplate != SPListTemplateType.Events && this.View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
				{
					return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewItemText", new object[0]);
				}
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNewScheduleText", new object[0]);
			}
		}
	}
}
