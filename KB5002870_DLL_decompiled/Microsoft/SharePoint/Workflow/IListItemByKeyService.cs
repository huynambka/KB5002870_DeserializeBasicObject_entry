using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[CorrelationParameter("id")]
[CorrelationParameter("itemKey")]
[CorrelationParameter("listId")]
[ExternalDataExchange]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IListItemByKeyService
{
	[CorrelationInitializer]
	SPItemKey CreateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties);

	[CorrelationInitializer]
	void UpdateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties);

	[CorrelationInitializer]
	void DeleteListItem(Guid id, Guid listId, SPItemKey itemKey);

	[CorrelationInitializer]
	void UpdateListItemPermissions(Guid id, Guid listId, SPItemKey itemKey, HybridDictionary addedPermissions, HybridDictionary removedPermissions);

	[CorrelationInitializer]
	void ResetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey);

	[CorrelationInitializer]
	HybridDictionary GetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey);

	[CorrelationInitializer]
	void UpdateModerationStatus(Guid id, Guid listId, SPItemKey itemKey, SPModerationStatusType newModerationStatus, string comments);
}
