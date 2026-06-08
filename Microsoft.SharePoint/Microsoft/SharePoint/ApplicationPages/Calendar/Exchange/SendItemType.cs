using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EFB RID: 3835
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class SendItemType : BaseRequestType
	{
		// Token: 0x17003070 RID: 12400
		// (get) Token: 0x06009E54 RID: 40532 RVA: 0x0040C6D5 File Offset: 0x0040A8D5
		// (set) Token: 0x06009E55 RID: 40533 RVA: 0x0040C6DD File Offset: 0x0040A8DD
		[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		[XmlArrayItem("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("ItemId", typeof(ItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public BaseItemIdType[] ItemIds
		{
			get
			{
				return this.itemIdsField;
			}
			set
			{
				this.itemIdsField = value;
			}
		}

		// Token: 0x17003071 RID: 12401
		// (get) Token: 0x06009E56 RID: 40534 RVA: 0x0040C6E6 File Offset: 0x0040A8E6
		// (set) Token: 0x06009E57 RID: 40535 RVA: 0x0040C6EE File Offset: 0x0040A8EE
		[XmlElement(Order = 1)]
		public TargetFolderIdType SavedItemFolderId
		{
			get
			{
				return this.savedItemFolderIdField;
			}
			set
			{
				this.savedItemFolderIdField = value;
			}
		}

		// Token: 0x17003072 RID: 12402
		// (get) Token: 0x06009E58 RID: 40536 RVA: 0x0040C6F7 File Offset: 0x0040A8F7
		// (set) Token: 0x06009E59 RID: 40537 RVA: 0x0040C6FF File Offset: 0x0040A8FF
		[XmlAttribute]
		public bool SaveItemToFolder
		{
			get
			{
				return this.saveItemToFolderField;
			}
			set
			{
				this.saveItemToFolderField = value;
			}
		}

		// Token: 0x04005A83 RID: 23171
		private BaseItemIdType[] itemIdsField;

		// Token: 0x04005A84 RID: 23172
		private TargetFolderIdType savedItemFolderIdField;

		// Token: 0x04005A85 RID: 23173
		private bool saveItemToFolderField;
	}
}
