using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC4 RID: 3780
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class AttachmentResponseShapeType
	{
		// Token: 0x17003015 RID: 12309
		// (get) Token: 0x06009D6F RID: 40303 RVA: 0x0040BF4B File Offset: 0x0040A14B
		// (set) Token: 0x06009D70 RID: 40304 RVA: 0x0040BF53 File Offset: 0x0040A153
		[XmlElement(Order = 0)]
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

		// Token: 0x17003016 RID: 12310
		// (get) Token: 0x06009D71 RID: 40305 RVA: 0x0040BF5C File Offset: 0x0040A15C
		// (set) Token: 0x06009D72 RID: 40306 RVA: 0x0040BF64 File Offset: 0x0040A164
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

		// Token: 0x17003017 RID: 12311
		// (get) Token: 0x06009D73 RID: 40307 RVA: 0x0040BF6D File Offset: 0x0040A16D
		// (set) Token: 0x06009D74 RID: 40308 RVA: 0x0040BF75 File Offset: 0x0040A175
		[XmlElement(Order = 1)]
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

		// Token: 0x17003018 RID: 12312
		// (get) Token: 0x06009D75 RID: 40309 RVA: 0x0040BF7E File Offset: 0x0040A17E
		// (set) Token: 0x06009D76 RID: 40310 RVA: 0x0040BF86 File Offset: 0x0040A186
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

		// Token: 0x17003019 RID: 12313
		// (get) Token: 0x06009D77 RID: 40311 RVA: 0x0040BF8F File Offset: 0x0040A18F
		// (set) Token: 0x06009D78 RID: 40312 RVA: 0x0040BF97 File Offset: 0x0040A197
		[XmlArray(Order = 2)]
		[XmlArrayItem("ExtendedFieldURI", typeof(PathToExtendedFieldType), IsNullable = false)]
		[XmlArrayItem("Path", IsNullable = false)]
		[XmlArrayItem("IndexedFieldURI", typeof(PathToIndexedFieldType), IsNullable = false)]
		[XmlArrayItem("FieldURI", typeof(PathToUnindexedFieldType), IsNullable = false)]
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

		// Token: 0x04005A0D RID: 23053
		private bool includeMimeContentField;

		// Token: 0x04005A0E RID: 23054
		private bool includeMimeContentFieldSpecified;

		// Token: 0x04005A0F RID: 23055
		private BodyTypeResponseType bodyTypeField;

		// Token: 0x04005A10 RID: 23056
		private bool bodyTypeFieldSpecified;

		// Token: 0x04005A11 RID: 23057
		private BasePathToElementType[] additionalPropertiesField;
	}
}
