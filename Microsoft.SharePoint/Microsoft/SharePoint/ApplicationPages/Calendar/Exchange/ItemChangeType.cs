using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ECE RID: 3790
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ItemChangeType
	{
		// Token: 0x17003022 RID: 12322
		// (get) Token: 0x06009D8F RID: 40335 RVA: 0x0040C058 File Offset: 0x0040A258
		// (set) Token: 0x06009D90 RID: 40336 RVA: 0x0040C060 File Offset: 0x0040A260
		[XmlElement("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Order = 0)]
		[XmlElement("OccurrenceItemId", typeof(OccurrenceItemIdType), Order = 0)]
		[XmlElement("ItemId", typeof(ItemIdType), Order = 0)]
		public BaseItemIdType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17003023 RID: 12323
		// (get) Token: 0x06009D91 RID: 40337 RVA: 0x0040C069 File Offset: 0x0040A269
		// (set) Token: 0x06009D92 RID: 40338 RVA: 0x0040C071 File Offset: 0x0040A271
		[XmlArrayItem("SetItemField", typeof(SetItemFieldType), IsNullable = false)]
		[XmlArray(Order = 1)]
		[XmlArrayItem("AppendToItemField", typeof(AppendToItemFieldType), IsNullable = false)]
		[XmlArrayItem("DeleteItemField", typeof(DeleteItemFieldType), IsNullable = false)]
		public ItemChangeDescriptionType[] Updates
		{
			get
			{
				return this.updatesField;
			}
			set
			{
				this.updatesField = value;
			}
		}

		// Token: 0x04005A26 RID: 23078
		private BaseItemIdType itemField;

		// Token: 0x04005A27 RID: 23079
		private ItemChangeDescriptionType[] updatesField;
	}
}
