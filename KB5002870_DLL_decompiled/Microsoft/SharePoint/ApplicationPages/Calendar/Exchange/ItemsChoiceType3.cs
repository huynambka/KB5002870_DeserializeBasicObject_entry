using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", IncludeInSchema = false)]
public enum ItemsChoiceType3
{
	ConvertIdResponseMessage,
	CopyFolderResponseMessage,
	CopyItemResponseMessage,
	CreateAttachmentResponseMessage,
	CreateFolderResponseMessage,
	CreateItemResponseMessage,
	CreateManagedFolderResponseMessage,
	DeleteAttachmentResponseMessage,
	DeleteFolderResponseMessage,
	DeleteItemResponseMessage,
	ExpandDLResponseMessage,
	FindFolderResponseMessage,
	FindItemResponseMessage,
	GetAttachmentResponseMessage,
	GetEventsResponseMessage,
	GetFolderResponseMessage,
	GetItemResponseMessage,
	MoveFolderResponseMessage,
	MoveItemResponseMessage,
	ResolveNamesResponseMessage,
	SendItemResponseMessage,
	SendNotificationResponseMessage,
	SubscribeResponseMessage,
	SyncFolderHierarchyResponseMessage,
	SyncFolderItemsResponseMessage,
	UnsubscribeResponseMessage,
	UpdateFolderResponseMessage,
	UpdateItemResponseMessage
}
