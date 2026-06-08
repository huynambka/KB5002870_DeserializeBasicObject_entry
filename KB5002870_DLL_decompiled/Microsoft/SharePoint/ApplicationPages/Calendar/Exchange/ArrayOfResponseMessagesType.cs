using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ArrayOfResponseMessagesType
{
	private ResponseMessageType[] itemsField;

	private ItemsChoiceType3[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("ConvertIdResponseMessage", typeof(ConvertIdResponseMessageType), Order = 0)]
	[XmlElement("CopyFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("CopyItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
	[XmlElement("CreateAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType), Order = 0)]
	[XmlElement("CreateFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("CreateItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
	[XmlElement("CreateManagedFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("DeleteAttachmentResponseMessage", typeof(DeleteAttachmentResponseMessageType), Order = 0)]
	[XmlElement("DeleteFolderResponseMessage", typeof(ResponseMessageType), Order = 0)]
	[XmlElement("DeleteItemResponseMessage", typeof(ResponseMessageType), Order = 0)]
	[XmlElement("ExpandDLResponseMessage", typeof(ExpandDLResponseMessageType), Order = 0)]
	[XmlElement("FindFolderResponseMessage", typeof(FindFolderResponseMessageType), Order = 0)]
	[XmlElement("FindItemResponseMessage", typeof(FindItemResponseMessageType), Order = 0)]
	[XmlElement("GetAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType), Order = 0)]
	[XmlElement("GetEventsResponseMessage", typeof(GetEventsResponseMessageType), Order = 0)]
	[XmlElement("GetFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("GetItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
	[XmlElement("MoveFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("MoveItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
	[XmlElement("ResolveNamesResponseMessage", typeof(ResolveNamesResponseMessageType), Order = 0)]
	[XmlElement("SendItemResponseMessage", typeof(ResponseMessageType), Order = 0)]
	[XmlElement("SendNotificationResponseMessage", typeof(SendNotificationResponseMessageType), Order = 0)]
	[XmlElement("SubscribeResponseMessage", typeof(SubscribeResponseMessageType), Order = 0)]
	[XmlElement("SyncFolderHierarchyResponseMessage", typeof(SyncFolderHierarchyResponseMessageType), Order = 0)]
	[XmlElement("SyncFolderItemsResponseMessage", typeof(SyncFolderItemsResponseMessageType), Order = 0)]
	[XmlElement("UnsubscribeResponseMessage", typeof(ResponseMessageType), Order = 0)]
	[XmlElement("UpdateFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
	[XmlElement("UpdateItemResponseMessage", typeof(UpdateItemResponseMessageType), Order = 0)]
	public ResponseMessageType[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlElement("ItemsElementName", Order = 1)]
	[XmlIgnore]
	public ItemsChoiceType3[] ItemsElementName
	{
		get
		{
			return itemsElementNameField;
		}
		set
		{
			itemsElementNameField = value;
		}
	}
}
