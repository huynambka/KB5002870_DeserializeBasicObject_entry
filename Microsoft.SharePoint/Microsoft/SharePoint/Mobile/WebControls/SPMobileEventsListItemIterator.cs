using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002582 RID: 9602
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x0601781F RID: 96287 RVA: 0x008F4AAC File Offset: 0x008F2CAC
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
