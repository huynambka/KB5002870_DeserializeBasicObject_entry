using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E59 RID: 3673
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ExistsType : SearchExpressionType
	{
		// Token: 0x17002F53 RID: 12115
		// (get) Token: 0x06009B8A RID: 39818 RVA: 0x0040AF61 File Offset: 0x00409161
		// (set) Token: 0x06009B8B RID: 39819 RVA: 0x0040AF69 File Offset: 0x00409169
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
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

		// Token: 0x040058FE RID: 22782
		private BasePathToElementType itemField;
	}
}
