using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E9C RID: 3740
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class ArrayOfResponseMessagesType
	{
		// Token: 0x17002FF2 RID: 12274
		// (get) Token: 0x06009D04 RID: 40196 RVA: 0x0040BBD0 File Offset: 0x00409DD0
		// (set) Token: 0x06009D05 RID: 40197 RVA: 0x0040BBD8 File Offset: 0x00409DD8
		[XmlElement("ResolveNamesResponseMessage", typeof(ResolveNamesResponseMessageType), Order = 0)]
		[XmlElement("DeleteAttachmentResponseMessage", typeof(DeleteAttachmentResponseMessageType), Order = 0)]
		[XmlElement("ExpandDLResponseMessage", typeof(ExpandDLResponseMessageType), Order = 0)]
		[XmlElement("FindFolderResponseMessage", typeof(FindFolderResponseMessageType), Order = 0)]
		[XmlElement("FindItemResponseMessage", typeof(FindItemResponseMessageType), Order = 0)]
		[XmlElement("GetAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType), Order = 0)]
		[XmlElement("GetEventsResponseMessage", typeof(GetEventsResponseMessageType), Order = 0)]
		[XmlElement("CreateManagedFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("GetItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
		[XmlElement("MoveFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("MoveItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
		[XmlElement("SendItemResponseMessage", typeof(ResponseMessageType), Order = 0)]
		[XmlElement("SendNotificationResponseMessage", typeof(SendNotificationResponseMessageType), Order = 0)]
		[XmlElement("SubscribeResponseMessage", typeof(SubscribeResponseMessageType), Order = 0)]
		[XmlElement("SyncFolderHierarchyResponseMessage", typeof(SyncFolderHierarchyResponseMessageType), Order = 0)]
		[XmlElement("SyncFolderItemsResponseMessage", typeof(SyncFolderItemsResponseMessageType), Order = 0)]
		[XmlElement("UnsubscribeResponseMessage", typeof(ResponseMessageType), Order = 0)]
		[XmlElement("UpdateFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("UpdateItemResponseMessage", typeof(UpdateItemResponseMessageType), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("GetFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("DeleteFolderResponseMessage", typeof(ResponseMessageType), Order = 0)]
		[XmlElement("DeleteItemResponseMessage", typeof(ResponseMessageType), Order = 0)]
		[XmlElement("ConvertIdResponseMessage", typeof(ConvertIdResponseMessageType), Order = 0)]
		[XmlElement("CopyFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("CopyItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
		[XmlElement("CreateAttachmentResponseMessage", typeof(AttachmentInfoResponseMessageType), Order = 0)]
		[XmlElement("CreateFolderResponseMessage", typeof(FolderInfoResponseMessageType), Order = 0)]
		[XmlElement("CreateItemResponseMessage", typeof(ItemInfoResponseMessageType), Order = 0)]
		public ResponseMessageType[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17002FF3 RID: 12275
		// (get) Token: 0x06009D06 RID: 40198 RVA: 0x0040BBE1 File Offset: 0x00409DE1
		// (set) Token: 0x06009D07 RID: 40199 RVA: 0x0040BBE9 File Offset: 0x00409DE9
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public ItemsChoiceType3[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x040059C0 RID: 22976
		private ResponseMessageType[] itemsField;

		// Token: 0x040059C1 RID: 22977
		private ItemsChoiceType3[] itemsElementNameField;
	}
}
