using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC8 RID: 3784
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class AggregateOnType
	{
		// Token: 0x1700301C RID: 12316
		// (get) Token: 0x06009D7F RID: 40319 RVA: 0x0040BFD2 File Offset: 0x0040A1D2
		// (set) Token: 0x06009D80 RID: 40320 RVA: 0x0040BFDA File Offset: 0x0040A1DA
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		public BasePathToElementType Item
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

		// Token: 0x1700301D RID: 12317
		// (get) Token: 0x06009D81 RID: 40321 RVA: 0x0040BFE3 File Offset: 0x0040A1E3
		// (set) Token: 0x06009D82 RID: 40322 RVA: 0x0040BFEB File Offset: 0x0040A1EB
		[XmlAttribute]
		public AggregateType Aggregate
		{
			get
			{
				return this.aggregateField;
			}
			set
			{
				this.aggregateField = value;
			}
		}

		// Token: 0x04005A1B RID: 23067
		private BasePathToElementType itemField;

		// Token: 0x04005A1C RID: 23068
		private AggregateType aggregateField;
	}
}
