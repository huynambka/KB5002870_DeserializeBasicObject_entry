using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EED RID: 3821
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class SyncFolderItemsType : BaseRequestType
	{
		// Token: 0x17003051 RID: 12369
		// (get) Token: 0x06009E0A RID: 40458 RVA: 0x0040C45F File Offset: 0x0040A65F
		// (set) Token: 0x06009E0B RID: 40459 RVA: 0x0040C467 File Offset: 0x0040A667
		[XmlElement(Order = 0)]
		public ItemResponseShapeType ItemShape
		{
			get
			{
				return this.itemShapeField;
			}
			set
			{
				this.itemShapeField = value;
			}
		}

		// Token: 0x17003052 RID: 12370
		// (get) Token: 0x06009E0C RID: 40460 RVA: 0x0040C470 File Offset: 0x0040A670
		// (set) Token: 0x06009E0D RID: 40461 RVA: 0x0040C478 File Offset: 0x0040A678
		[XmlElement(Order = 1)]
		public TargetFolderIdType SyncFolderId
		{
			get
			{
				return this.syncFolderIdField;
			}
			set
			{
				this.syncFolderIdField = value;
			}
		}

		// Token: 0x17003053 RID: 12371
		// (get) Token: 0x06009E0E RID: 40462 RVA: 0x0040C481 File Offset: 0x0040A681
		// (set) Token: 0x06009E0F RID: 40463 RVA: 0x0040C489 File Offset: 0x0040A689
		[XmlElement(Order = 2)]
		public string SyncState
		{
			get
			{
				return this.syncStateField;
			}
			set
			{
				this.syncStateField = value;
			}
		}

		// Token: 0x17003054 RID: 12372
		// (get) Token: 0x06009E10 RID: 40464 RVA: 0x0040C492 File Offset: 0x0040A692
		// (set) Token: 0x06009E11 RID: 40465 RVA: 0x0040C49A File Offset: 0x0040A69A
		[XmlArrayItem("ItemId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 3)]
		public ItemIdType[] Ignore
		{
			get
			{
				return this.ignoreField;
			}
			set
			{
				this.ignoreField = value;
			}
		}

		// Token: 0x17003055 RID: 12373
		// (get) Token: 0x06009E12 RID: 40466 RVA: 0x0040C4A3 File Offset: 0x0040A6A3
		// (set) Token: 0x06009E13 RID: 40467 RVA: 0x0040C4AB File Offset: 0x0040A6AB
		[XmlElement(Order = 4)]
		public int MaxChangesReturned
		{
			get
			{
				return this.maxChangesReturnedField;
			}
			set
			{
				this.maxChangesReturnedField = value;
			}
		}

		// Token: 0x04005A5C RID: 23132
		private ItemResponseShapeType itemShapeField;

		// Token: 0x04005A5D RID: 23133
		private TargetFolderIdType syncFolderIdField;

		// Token: 0x04005A5E RID: 23134
		private string syncStateField;

		// Token: 0x04005A5F RID: 23135
		private ItemIdType[] ignoreField;

		// Token: 0x04005A60 RID: 23136
		private int maxChangesReturnedField;
	}
}
