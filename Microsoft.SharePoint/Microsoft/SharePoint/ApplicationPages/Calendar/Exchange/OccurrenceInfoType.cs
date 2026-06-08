using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E10 RID: 3600
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class OccurrenceInfoType
	{
		// Token: 0x17002EA3 RID: 11939
		// (get) Token: 0x060099F1 RID: 39409 RVA: 0x0040A1E9 File Offset: 0x004083E9
		// (set) Token: 0x060099F2 RID: 39410 RVA: 0x0040A1F1 File Offset: 0x004083F1
		[XmlElement(Order = 0)]
		public ItemIdType ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x17002EA4 RID: 11940
		// (get) Token: 0x060099F3 RID: 39411 RVA: 0x0040A1FA File Offset: 0x004083FA
		// (set) Token: 0x060099F4 RID: 39412 RVA: 0x0040A202 File Offset: 0x00408402
		[XmlElement(Order = 1)]
		public DateTime Start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17002EA5 RID: 11941
		// (get) Token: 0x060099F5 RID: 39413 RVA: 0x0040A20B File Offset: 0x0040840B
		// (set) Token: 0x060099F6 RID: 39414 RVA: 0x0040A213 File Offset: 0x00408413
		[XmlElement(Order = 2)]
		public DateTime End
		{
			get
			{
				return this.endField;
			}
			set
			{
				this.endField = value;
			}
		}

		// Token: 0x17002EA6 RID: 11942
		// (get) Token: 0x060099F7 RID: 39415 RVA: 0x0040A21C File Offset: 0x0040841C
		// (set) Token: 0x060099F8 RID: 39416 RVA: 0x0040A224 File Offset: 0x00408424
		[XmlElement(Order = 3)]
		public DateTime OriginalStart
		{
			get
			{
				return this.originalStartField;
			}
			set
			{
				this.originalStartField = value;
			}
		}

		// Token: 0x04005728 RID: 22312
		private ItemIdType itemIdField;

		// Token: 0x04005729 RID: 22313
		private DateTime startField;

		// Token: 0x0400572A RID: 22314
		private DateTime endField;

		// Token: 0x0400572B RID: 22315
		private DateTime originalStartField;
	}
}
