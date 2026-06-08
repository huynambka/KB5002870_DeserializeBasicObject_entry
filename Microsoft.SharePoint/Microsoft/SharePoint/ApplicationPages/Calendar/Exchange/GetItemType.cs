using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F08 RID: 3848
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class GetItemType : BaseRequestType
	{
		// Token: 0x17003088 RID: 12424
		// (get) Token: 0x06009E8B RID: 40587 RVA: 0x0040C8A5 File Offset: 0x0040AAA5
		// (set) Token: 0x06009E8C RID: 40588 RVA: 0x0040C8AD File Offset: 0x0040AAAD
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

		// Token: 0x17003089 RID: 12425
		// (get) Token: 0x06009E8D RID: 40589 RVA: 0x0040C8B6 File Offset: 0x0040AAB6
		// (set) Token: 0x06009E8E RID: 40590 RVA: 0x0040C8BE File Offset: 0x0040AABE
		[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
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

		// Token: 0x04005AB4 RID: 23220
		private ItemResponseShapeType itemShapeField;

		// Token: 0x04005AB5 RID: 23221
		private BaseItemIdType[] itemIdsField;
	}
}
