using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileEventsListItemIterator : SPMobileListItemIterator
{
	protected override SPListItemCollection QueryListItems()
	{
		SPQuery listItemQuery = ListItemQuery;
		if (View.RecurrenceRowset)
		{
			listItemQuery.ExpandRecurrence = true;
		}
		if (View.Scope == SPViewScope.Recursive)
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
		return List.GetItems(listItemQuery);
	}
}
