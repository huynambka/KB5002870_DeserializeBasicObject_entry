using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPWorkItemHost
{
	void GetWorkItems(SPWorkItemCollection workItems, out uint columnCount, out uint rowCount, out object variantWorkItems);

	void GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint columnCount, out uint rowCount, out object variantWorkItems);

	void GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems);

	void GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems);
}
