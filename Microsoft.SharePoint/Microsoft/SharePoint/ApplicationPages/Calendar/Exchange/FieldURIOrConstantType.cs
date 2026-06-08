using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E5C RID: 3676
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class FieldURIOrConstantType
	{
		// Token: 0x17002F56 RID: 12118
		// (get) Token: 0x06009B93 RID: 39827 RVA: 0x0040AFAC File Offset: 0x004091AC
		// (set) Token: 0x06009B94 RID: 39828 RVA: 0x0040AFB4 File Offset: 0x004091B4
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		[XmlElement("Path", typeof(BasePathToElementType), Order = 0)]
		[XmlElement("Constant", typeof(ConstantValueType), Order = 0)]
		public object Item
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

		// Token: 0x04005901 RID: 22785
		private object itemField;
	}
}
