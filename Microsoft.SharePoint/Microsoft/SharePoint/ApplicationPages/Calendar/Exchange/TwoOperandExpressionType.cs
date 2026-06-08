using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E5A RID: 3674
	[DebuggerStepThrough]
	[XmlInclude(typeof(IsEqualToType))]
	[DesignerCategory("code")]
	[XmlInclude(typeof(IsGreaterThanOrEqualToType))]
	[XmlInclude(typeof(IsGreaterThanType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(IsNotEqualToType))]
	[XmlInclude(typeof(IsLessThanType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(IsLessThanOrEqualToType))]
	[Serializable]
	public abstract class TwoOperandExpressionType : SearchExpressionType
	{
		// Token: 0x17002F54 RID: 12116
		// (get) Token: 0x06009B8D RID: 39821 RVA: 0x0040AF7A File Offset: 0x0040917A
		// (set) Token: 0x06009B8E RID: 39822 RVA: 0x0040AF82 File Offset: 0x00409182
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

		// Token: 0x17002F55 RID: 12117
		// (get) Token: 0x06009B8F RID: 39823 RVA: 0x0040AF8B File Offset: 0x0040918B
		// (set) Token: 0x06009B90 RID: 39824 RVA: 0x0040AF93 File Offset: 0x00409193
		[XmlElement(Order = 1)]
		public FieldURIOrConstantType FieldURIOrConstant
		{
			get
			{
				return this.fieldURIOrConstantField;
			}
			set
			{
				this.fieldURIOrConstantField = value;
			}
		}

		// Token: 0x040058FF RID: 22783
		private BasePathToElementType itemField;

		// Token: 0x04005900 RID: 22784
		private FieldURIOrConstantType fieldURIOrConstantField;
	}
}
