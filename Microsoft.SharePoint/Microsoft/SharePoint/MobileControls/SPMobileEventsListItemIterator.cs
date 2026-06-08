using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200262A RID: 9770
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x06017C28 RID: 97320 RVA: 0x00904244 File Offset: 0x00902444
		protected override SPListItemCollection QueryListItems()
		{
			SPQuery listItemQuery = this.ListItemQuery;
			if (this.View.RecurrenceRowset)
			{
				listItemQuery.ExpandRecurrence = true;
			}
			if (this.View.Scope == SPViewScope.Recursive)
			{
				listItemQuery.ViewAttributes = "Scope=\"Recursive\"";
			}
			QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(listItemQuery.ViewFields);
			if (queryViewFieldsHandler != null)
			{
				queryViewFieldsHandler.ViewFieldNames.Add("EventType");
				queryViewFieldsHandler.ViewFieldNames.Add("MasterSeriesItemID");
				listItemQuery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
			}
			return this.List.GetItems(listItemQuery);
		}
	}
}
