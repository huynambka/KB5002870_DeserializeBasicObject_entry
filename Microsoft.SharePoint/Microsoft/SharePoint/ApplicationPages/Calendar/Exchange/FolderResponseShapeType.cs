using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE2 RID: 3810
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class FolderResponseShapeType
	{
		// Token: 0x1700303C RID: 12348
		// (get) Token: 0x06009DD5 RID: 40405 RVA: 0x0040C2A2 File Offset: 0x0040A4A2
		// (set) Token: 0x06009DD6 RID: 40406 RVA: 0x0040C2AA File Offset: 0x0040A4AA
		[XmlElement(Order = 0)]
		public DefaultShapeNamesType BaseShape
		{
			get
			{
				return this.baseShapeField;
			}
			set
			{
				this.baseShapeField = value;
			}
		}

		// Token: 0x1700303D RID: 12349
		// (get) Token: 0x06009DD7 RID: 40407 RVA: 0x0040C2B3 File Offset: 0x0040A4B3
		// (set) Token: 0x06009DD8 RID: 40408 RVA: 0x0040C2BB File Offset: 0x0040A4BB
		[XmlArrayItem("FieldURI", typeof(PathToUnindexedFieldType), IsNullable = false)]
		[XmlArrayItem("Path", IsNullable = false)]
		[XmlArray(Order = 1)]
		[XmlArrayItem("ExtendedFieldURI", typeof(PathToExtendedFieldType), IsNullable = false)]
		[XmlArrayItem("IndexedFieldURI", typeof(PathToIndexedFieldType), IsNullable = false)]
		public BasePathToElementType[] AdditionalProperties
		{
			get
			{
				return this.additionalPropertiesField;
			}
			set
			{
				this.additionalPropertiesField = value;
			}
		}

		// Token: 0x04005A47 RID: 23111
		private DefaultShapeNamesType baseShapeField;

		// Token: 0x04005A48 RID: 23112
		private BasePathToElementType[] additionalPropertiesField;
	}
}
