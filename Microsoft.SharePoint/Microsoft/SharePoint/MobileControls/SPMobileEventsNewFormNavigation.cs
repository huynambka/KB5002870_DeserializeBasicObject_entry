using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268D RID: 9869
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileEventsNewFormNavigation : SPMobileNewFormNavigation
	{
		// Token: 0x1700733A RID: 29498
		// (get) Token: 0x06017DCA RID: 97738 RVA: 0x00909180 File Offset: 0x00907380
		public override string Text
		{
			get
			{
				if (this.List.EnablePeopleSelector)
				{
					return SPResource.GetString("MobileNewPersonalScheduleText", new object[0]);
				}
				if (this.List.BaseTemplate != SPListTemplateType.Events && this.View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
				{
					return SPResource.GetString("MobileNewItemText", new object[0]);
				}
				return SPResource.GetString("MobileNewScheduleText", new object[0]);
			}
		}
	}
}
