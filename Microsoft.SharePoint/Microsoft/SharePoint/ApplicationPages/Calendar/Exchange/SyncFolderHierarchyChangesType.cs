using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3A RID: 3642
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class SyncFolderHierarchyChangesType
	{
		// Token: 0x17002F04 RID: 12036
		// (get) Token: 0x06009AD4 RID: 39636 RVA: 0x0040A962 File Offset: 0x00408B62
		// (set) Token: 0x06009AD5 RID: 39637 RVA: 0x0040A96A File Offset: 0x00408B6A
		[XmlElement("Create", typeof(SyncFolderHierarchyCreateOrUpdateType), Order = 0)]
		[XmlElement("Update", typeof(SyncFolderHierarchyCreateOrUpdateType), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("Delete", typeof(SyncFolderHierarchyDeleteType), Order = 0)]
		public object[] Items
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

		// Token: 0x17002F05 RID: 12037
		// (get) Token: 0x06009AD6 RID: 39638 RVA: 0x0040A973 File Offset: 0x00408B73
		// (set) Token: 0x06009AD7 RID: 39639 RVA: 0x0040A97B File Offset: 0x00408B7B
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public ItemsChoiceType1[] ItemsElementName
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

		// Token: 0x0400587C RID: 22652
		private object[] itemsField;

		// Token: 0x0400587D RID: 22653
		private ItemsChoiceType1[] itemsElementNameField;
	}
}
