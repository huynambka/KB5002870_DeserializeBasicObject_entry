using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E57 RID: 3671
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ExcludesType : SearchExpressionType
	{
		// Token: 0x17002F50 RID: 12112
		// (get) Token: 0x06009B82 RID: 39810 RVA: 0x0040AF1E File Offset: 0x0040911E
		// (set) Token: 0x06009B83 RID: 39811 RVA: 0x0040AF26 File Offset: 0x00409126
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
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

		// Token: 0x17002F51 RID: 12113
		// (get) Token: 0x06009B84 RID: 39812 RVA: 0x0040AF2F File Offset: 0x0040912F
		// (set) Token: 0x06009B85 RID: 39813 RVA: 0x0040AF37 File Offset: 0x00409137
		[XmlElement(Order = 1)]
		public ExcludesValueType Bitmask
		{
			get
			{
				return this.bitmaskField;
			}
			set
			{
				this.bitmaskField = value;
			}
		}

		// Token: 0x040058FB RID: 22779
		private BasePathToElementType itemField;

		// Token: 0x040058FC RID: 22780
		private ExcludesValueType bitmaskField;
	}
}
