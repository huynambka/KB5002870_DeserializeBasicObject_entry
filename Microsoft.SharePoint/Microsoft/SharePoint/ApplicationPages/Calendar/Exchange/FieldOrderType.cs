using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC6 RID: 3782
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class FieldOrderType
	{
		// Token: 0x1700301A RID: 12314
		// (get) Token: 0x06009D7A RID: 40314 RVA: 0x0040BFA8 File Offset: 0x0040A1A8
		// (set) Token: 0x06009D7B RID: 40315 RVA: 0x0040BFB0 File Offset: 0x0040A1B0
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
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

		// Token: 0x1700301B RID: 12315
		// (get) Token: 0x06009D7C RID: 40316 RVA: 0x0040BFB9 File Offset: 0x0040A1B9
		// (set) Token: 0x06009D7D RID: 40317 RVA: 0x0040BFC1 File Offset: 0x0040A1C1
		[XmlAttribute]
		public SortDirectionType Order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x04005A16 RID: 23062
		private BasePathToElementType itemField;

		// Token: 0x04005A17 RID: 23063
		private SortDirectionType orderField;
	}
}
