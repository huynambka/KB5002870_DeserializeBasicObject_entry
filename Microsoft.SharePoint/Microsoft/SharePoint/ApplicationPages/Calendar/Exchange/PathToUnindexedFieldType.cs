using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E31 RID: 3633
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class PathToUnindexedFieldType : BasePathToElementType
	{
		// Token: 0x17002EF1 RID: 12017
		// (get) Token: 0x06009AA7 RID: 39591 RVA: 0x0040A7E7 File Offset: 0x004089E7
		// (set) Token: 0x06009AA8 RID: 39592 RVA: 0x0040A7EF File Offset: 0x004089EF
		[XmlAttribute]
		public UnindexedFieldURIType FieldURI
		{
			get
			{
				return this.fieldURIField;
			}
			set
			{
				this.fieldURIField = value;
			}
		}

		// Token: 0x040057C2 RID: 22466
		private UnindexedFieldURIType fieldURIField;
	}
}
