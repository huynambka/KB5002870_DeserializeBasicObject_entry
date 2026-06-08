using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EFC RID: 3836
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[XmlInclude(typeof(MoveItemType))]
	[XmlInclude(typeof(CopyItemType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class BaseMoveCopyItemType : BaseRequestType
	{
		// Token: 0x17003073 RID: 12403
		// (get) Token: 0x06009E5B RID: 40539 RVA: 0x0040C710 File Offset: 0x0040A910
		// (set) Token: 0x06009E5C RID: 40540 RVA: 0x0040C718 File Offset: 0x0040A918
		[XmlElement(Order = 0)]
		public TargetFolderIdType ToFolderId
		{
			get
			{
				return this.toFolderIdField;
			}
			set
			{
				this.toFolderIdField = value;
			}
		}

		// Token: 0x17003074 RID: 12404
		// (get) Token: 0x06009E5D RID: 40541 RVA: 0x0040C721 File Offset: 0x0040A921
		// (set) Token: 0x06009E5E RID: 40542 RVA: 0x0040C729 File Offset: 0x0040A929
		[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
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

		// Token: 0x04005A86 RID: 23174
		private TargetFolderIdType toFolderIdField;

		// Token: 0x04005A87 RID: 23175
		private BaseItemIdType[] itemIdsField;
	}
}
