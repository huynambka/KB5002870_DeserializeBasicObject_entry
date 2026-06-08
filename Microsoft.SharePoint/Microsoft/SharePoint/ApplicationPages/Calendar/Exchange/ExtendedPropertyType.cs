using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E28 RID: 3624
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ExtendedPropertyType
	{
		// Token: 0x17002EE4 RID: 12004
		// (get) Token: 0x06009A88 RID: 39560 RVA: 0x0040A6E2 File Offset: 0x004088E2
		// (set) Token: 0x06009A89 RID: 39561 RVA: 0x0040A6EA File Offset: 0x004088EA
		[XmlElement(Order = 0)]
		public PathToExtendedFieldType ExtendedFieldURI
		{
			get
			{
				return this.extendedFieldURIField;
			}
			set
			{
				this.extendedFieldURIField = value;
			}
		}

		// Token: 0x17002EE5 RID: 12005
		// (get) Token: 0x06009A8A RID: 39562 RVA: 0x0040A6F3 File Offset: 0x004088F3
		// (set) Token: 0x06009A8B RID: 39563 RVA: 0x0040A6FB File Offset: 0x004088FB
		[XmlElement("Values", typeof(NonEmptyArrayOfPropertyValuesType), Order = 1)]
		[XmlElement("Value", typeof(string), Order = 1)]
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

		// Token: 0x0400577A RID: 22394
		private PathToExtendedFieldType extendedFieldURIField;

		// Token: 0x0400577B RID: 22395
		private object itemField;
	}
}
