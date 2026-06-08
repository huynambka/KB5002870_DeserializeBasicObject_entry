using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ArrayOfResponseMessagesType
{
	private ResponseMessageType[] itemsField;

	private ItemsChoiceType3[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("ConvertIdResponseMessage", typeof(ConvertIdResponseMessageType))]
	[XmlElement("CopyFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("CopyItemResponseMessage", typeof(ItemInfoResponseMessageType))]
	[XmlElement("CreateAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType))]
	[XmlElement("CreateFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("CreateItemResponseMessage", typeof(ItemInfoResponseMessageType))]
	[XmlElement("CreateManagedFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("DeleteAttachmentResponseMessage", typeof(DeleteAttachmentResponseMessageType))]
	[XmlElement("DeleteFolderResponseMessage", typeof(ResponseMessageType))]
	[XmlElement("DeleteItemResponseMessage", typeof(ResponseMessageType))]
	[XmlElement("ExpandDLResponseMessage", typeof(ExpandDLResponseMessageType))]
	[XmlElement("FindFolderResponseMessage", typeof(FindFolderResponseMessageType))]
	[XmlElement("FindItemResponseMessage", typeof(FindItemResponseMessageType))]
	[XmlElement("GetAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType))]
	[XmlElement("GetEventsResponseMessage", typeof(GetEventsResponseMessageType))]
	[XmlElement("GetFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("GetItemResponseMessage", typeof(ItemInfoResponseMessageType))]
	[XmlElement("MoveFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("MoveItemResponseMessage", typeof(ItemInfoResponseMessageType))]
	[XmlElement("ResolveNamesResponseMessage", typeof(ResolveNamesResponseMessageType))]
	[XmlElement("SendItemResponseMessage", typeof(ResponseMessageType))]
	[XmlElement("SendNotificationResponseMessage", typeof(SendNotificationResponseMessageType))]
	[XmlElement("SubscribeResponseMessage", typeof(SubscribeResponseMessageType))]
	[XmlElement("SyncFolderHierarchyResponseMessage", typeof(SyncFolderHierarchyResponseMessageType))]
	[XmlElement("SyncFolderItemsResponseMessage", typeof(SyncFolderItemsResponseMessageType))]
	[XmlElement("UnsubscribeResponseMessage", typeof(ResponseMessageType))]
	[XmlElement("UpdateFolderResponseMessage", typeof(FolderInfoResponseMessageType))]
	[XmlElement("UpdateItemResponseMessage", typeof(UpdateItemResponseMessageType))]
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

	[XmlElement("ItemsElementName")]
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
