using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC5 RID: 3525
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SyncFolderItemsChangesType
	{
		// Token: 0x17002D60 RID: 11616
		// (get) Token: 0x06009732 RID: 38706 RVA: 0x00408AAE File Offset: 0x00406CAE
		// (set) Token: 0x06009733 RID: 38707 RVA: 0x00408AB6 File Offset: 0x00406CB6
		[XmlElement("Delete", typeof(SyncFolderItemsDeleteType), Order = 0)]
		[XmlElement("Create", typeof(SyncFolderItemsCreateOrUpdateType), Order = 0)]
		[XmlElement("Update", typeof(SyncFolderItemsCreateOrUpdateType), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("ReadFlagChange", typeof(SyncFolderItemsReadFlagType), Order = 0)]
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

		// Token: 0x17002D61 RID: 11617
		// (get) Token: 0x06009734 RID: 38708 RVA: 0x00408ABF File Offset: 0x00406CBF
		// (set) Token: 0x06009735 RID: 38709 RVA: 0x00408AC7 File Offset: 0x00406CC7
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public ItemsChoiceType2[] ItemsElementName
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

		// Token: 0x04005558 RID: 21848
		private object[] itemsField;

		// Token: 0x04005559 RID: 21849
		private ItemsChoiceType2[] itemsElementNameField;
	}
}
