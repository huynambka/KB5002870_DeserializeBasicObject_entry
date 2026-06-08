using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020007EC RID: 2028
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface ISPWorkItemHost
	{
		// Token: 0x06004F95 RID: 20373
		void GetWorkItems(SPWorkItemCollection workItems, out uint columnCount, out uint rowCount, out object variantWorkItems);

		// Token: 0x06004F96 RID: 20374
		void GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint columnCount, out uint rowCount, out object variantWorkItems);

		// Token: 0x06004F97 RID: 20375
		void GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems);

		// Token: 0x06004F98 RID: 20376
		void GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems);
	}
}
