using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D8 RID: 9432
	[CorrelationParameter("listId")]
	[CorrelationParameter("itemKey")]
	[CorrelationParameter("id")]
	[ExternalDataExchange]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IListItemByKeyService
	{
		// Token: 0x060170F2 RID: 94450
		[CorrelationInitializer]
		SPItemKey CreateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties);

		// Token: 0x060170F3 RID: 94451
		[CorrelationInitializer]
		void UpdateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties);

		// Token: 0x060170F4 RID: 94452
		[CorrelationInitializer]
		void DeleteListItem(Guid id, Guid listId, SPItemKey itemKey);

		// Token: 0x060170F5 RID: 94453
		[CorrelationInitializer]
		void UpdateListItemPermissions(Guid id, Guid listId, SPItemKey itemKey, HybridDictionary addedPermissions, HybridDictionary removedPermissions);

		// Token: 0x060170F6 RID: 94454
		[CorrelationInitializer]
		void ResetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey);

		// Token: 0x060170F7 RID: 94455
		[CorrelationInitializer]
		HybridDictionary GetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey);

		// Token: 0x060170F8 RID: 94456
		[CorrelationInitializer]
		void UpdateModerationStatus(Guid id, Guid listId, SPItemKey itemKey, SPModerationStatusType newModerationStatus, string comments);
	}
}
