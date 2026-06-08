using System;
using System.Collections;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D7 RID: 9431
	[ExternalDataExchange]
	[CorrelationParameter("id")]
	[CorrelationParameter("listId")]
	[CorrelationParameter("itemId")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IListItemService
	{
		// Token: 0x060170D6 RID: 94422
		[CorrelationInitializer]
		int CreateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties);

		// Token: 0x060170D7 RID: 94423
		[CorrelationInitializer]
		int CreateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents);

		// Token: 0x060170D8 RID: 94424
		[CorrelationInitializer]
		void CopyListItem(Guid id, Guid listId, int itemId, Guid toList, bool overwrite);

		// Token: 0x060170D9 RID: 94425
		[CorrelationInitializer]
		void UpdateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties);

		// Token: 0x060170DA RID: 94426
		[CorrelationInitializer]
		void UpdateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents);

		// Token: 0x060170DB RID: 94427
		[CorrelationInitializer]
		void DeleteListItem(Guid id, Guid listId, int itemId);

		// Token: 0x060170DC RID: 94428
		[CorrelationInitializer]
		void CheckOutListItem(Guid id, Guid listId, int itemId);

		// Token: 0x060170DD RID: 94429
		[CorrelationInitializer]
		void CheckInListItem(Guid id, Guid listId, int itemId, string comment);

		// Token: 0x060170DE RID: 94430
		[CorrelationInitializer]
		void UndoCheckOutListItem(Guid id, Guid listId, int itemId);

		// Token: 0x060170DF RID: 94431
		[CorrelationInitializer]
		void InitializeForEvent(Guid id, Guid listId, int itemId);

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x060170E0 RID: 94432
		// (remove) Token: 0x060170E1 RID: 94433
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("id", "e.id")]
		event EventHandler<SPListItemServiceEventArgs> OnItemCreated;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x060170E2 RID: 94434
		// (remove) Token: 0x060170E3 RID: 94435
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("id", "e.id")]
		event EventHandler<SPListItemServiceEventArgs> OnItemChanged;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x060170E4 RID: 94436
		// (remove) Token: 0x060170E5 RID: 94437
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("id", "e.id")]
		event EventHandler<SPListItemServiceEventArgs> OnItemDeleted;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x060170E6 RID: 94438
		// (remove) Token: 0x060170E7 RID: 94439
		[CorrelationAlias("id", "e.id")]
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("itemId", "e.itemId")]
		event EventHandler<SPListItemServiceEventArgs> OnItemCheckedIn;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x060170E8 RID: 94440
		// (remove) Token: 0x060170E9 RID: 94441
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("id", "e.id")]
		[CorrelationAlias("listId", "e.listId")]
		event EventHandler<SPListItemServiceEventArgs> OnItemCheckedOut;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x060170EA RID: 94442
		// (remove) Token: 0x060170EB RID: 94443
		[CorrelationAlias("id", "e.id")]
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("listId", "e.listId")]
		event EventHandler<SPListItemServiceEventArgs> OnItemUncheckedOut;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x060170EC RID: 94444
		// (remove) Token: 0x060170ED RID: 94445
		[CorrelationAlias("id", "e.id")]
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("itemId", "e.itemId")]
		event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentAdded;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x060170EE RID: 94446
		// (remove) Token: 0x060170EF RID: 94447
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("id", "e.id")]
		[CorrelationAlias("listId", "e.listId")]
		event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentDeleted;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x060170F0 RID: 94448
		// (remove) Token: 0x060170F1 RID: 94449
		[CorrelationAlias("listId", "e.listId")]
		[CorrelationAlias("itemId", "e.itemId")]
		[CorrelationAlias("id", "e.id")]
		event EventHandler<SPListItemServiceEventArgs> OnItemFileMoved;
	}
}
