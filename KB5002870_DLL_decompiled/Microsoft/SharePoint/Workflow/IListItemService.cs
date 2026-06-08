using System;
using System.Collections;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[CorrelationParameter("id")]
[CorrelationParameter("itemId")]
[CorrelationParameter("listId")]
[ExternalDataExchange]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IListItemService
{
	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemCreated;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemChanged;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemDeleted;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemCheckedIn;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemCheckedOut;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemUncheckedOut;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentAdded;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentDeleted;

	[CorrelationAlias("id", "e.id")]
	[CorrelationAlias("itemId", "e.itemId")]
	[CorrelationAlias("listId", "e.listId")]
	event EventHandler<SPListItemServiceEventArgs> OnItemFileMoved;

	[CorrelationInitializer]
	int CreateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties);

	[CorrelationInitializer]
	int CreateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents);

	[CorrelationInitializer]
	void CopyListItem(Guid id, Guid listId, int itemId, Guid toList, bool overwrite);

	[CorrelationInitializer]
	void UpdateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties);

	[CorrelationInitializer]
	void UpdateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents);

	[CorrelationInitializer]
	void DeleteListItem(Guid id, Guid listId, int itemId);

	[CorrelationInitializer]
	void CheckOutListItem(Guid id, Guid listId, int itemId);

	[CorrelationInitializer]
	void CheckInListItem(Guid id, Guid listId, int itemId, string comment);

	[CorrelationInitializer]
	void UndoCheckOutListItem(Guid id, Guid listId, int itemId);

	[CorrelationInitializer]
	void InitializeForEvent(Guid id, Guid listId, int itemId);
}
