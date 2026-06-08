using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ECD RID: 3789
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class GroupByType : BaseGroupByType
	{
		// Token: 0x17003020 RID: 12320
		// (get) Token: 0x06009D8A RID: 40330 RVA: 0x0040C02E File Offset: 0x0040A22E
		// (set) Token: 0x06009D8B RID: 40331 RVA: 0x0040C036 File Offset: 0x0040A236
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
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

		// Token: 0x17003021 RID: 12321
		// (get) Token: 0x06009D8C RID: 40332 RVA: 0x0040C03F File Offset: 0x0040A23F
		// (set) Token: 0x06009D8D RID: 40333 RVA: 0x0040C047 File Offset: 0x0040A247
		[XmlElement(Order = 1)]
		public AggregateOnType AggregateOn
		{
			get
			{
				return this.aggregateOnField;
			}
			set
			{
				this.aggregateOnField = value;
			}
		}

		// Token: 0x04005A24 RID: 23076
		private BasePathToElementType itemField;

		// Token: 0x04005A25 RID: 23077
		private AggregateOnType aggregateOnField;
	}
}
