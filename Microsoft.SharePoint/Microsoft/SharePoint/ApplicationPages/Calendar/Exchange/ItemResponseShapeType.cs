using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED8 RID: 3800
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ItemResponseShapeType
	{
		// Token: 0x17003029 RID: 12329
		// (get) Token: 0x06009DA7 RID: 40359 RVA: 0x0040C11F File Offset: 0x0040A31F
		// (set) Token: 0x06009DA8 RID: 40360 RVA: 0x0040C127 File Offset: 0x0040A327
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

		// Token: 0x1700302A RID: 12330
		// (get) Token: 0x06009DA9 RID: 40361 RVA: 0x0040C130 File Offset: 0x0040A330
		// (set) Token: 0x06009DAA RID: 40362 RVA: 0x0040C138 File Offset: 0x0040A338
		[XmlElement(Order = 1)]
		public bool IncludeMimeContent
		{
			get
			{
				return this.includeMimeContentField;
			}
			set
			{
				this.includeMimeContentField = value;
			}
		}

		// Token: 0x1700302B RID: 12331
		// (get) Token: 0x06009DAB RID: 40363 RVA: 0x0040C141 File Offset: 0x0040A341
		// (set) Token: 0x06009DAC RID: 40364 RVA: 0x0040C149 File Offset: 0x0040A349
		[XmlIgnore]
		public bool IncludeMimeContentSpecified
		{
			get
			{
				return this.includeMimeContentFieldSpecified;
			}
			set
			{
				this.includeMimeContentFieldSpecified = value;
			}
		}

		// Token: 0x1700302C RID: 12332
		// (get) Token: 0x06009DAD RID: 40365 RVA: 0x0040C152 File Offset: 0x0040A352
		// (set) Token: 0x06009DAE RID: 40366 RVA: 0x0040C15A File Offset: 0x0040A35A
		[XmlElement(Order = 2)]
		public BodyTypeResponseType BodyType
		{
			get
			{
				return this.bodyTypeField;
			}
			set
			{
				this.bodyTypeField = value;
			}
		}

		// Token: 0x1700302D RID: 12333
		// (get) Token: 0x06009DAF RID: 40367 RVA: 0x0040C163 File Offset: 0x0040A363
		// (set) Token: 0x06009DB0 RID: 40368 RVA: 0x0040C16B File Offset: 0x0040A36B
		[XmlIgnore]
		public bool BodyTypeSpecified
		{
			get
			{
				return this.bodyTypeFieldSpecified;
			}
			set
			{
				this.bodyTypeFieldSpecified = value;
			}
		}

		// Token: 0x1700302E RID: 12334
		// (get) Token: 0x06009DB1 RID: 40369 RVA: 0x0040C174 File Offset: 0x0040A374
		// (set) Token: 0x06009DB2 RID: 40370 RVA: 0x0040C17C File Offset: 0x0040A37C
		[XmlArrayItem("FieldURI", typeof(PathToUnindexedFieldType), IsNullable = false)]
		[XmlArrayItem("IndexedFieldURI", typeof(PathToIndexedFieldType), IsNullable = false)]
		[XmlArrayItem("ExtendedFieldURI", typeof(PathToExtendedFieldType), IsNullable = false)]
		[XmlArrayItem("Path", IsNullable = false)]
		[XmlArray(Order = 3)]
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

		// Token: 0x04005A2D RID: 23085
		private DefaultShapeNamesType baseShapeField;

		// Token: 0x04005A2E RID: 23086
		private bool includeMimeContentField;

		// Token: 0x04005A2F RID: 23087
		private bool includeMimeContentFieldSpecified;

		// Token: 0x04005A30 RID: 23088
		private BodyTypeResponseType bodyTypeField;

		// Token: 0x04005A31 RID: 23089
		private bool bodyTypeFieldSpecified;

		// Token: 0x04005A32 RID: 23090
		private BasePathToElementType[] additionalPropertiesField;
	}
}
