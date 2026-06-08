using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E2D RID: 3629
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class PathToExceptionFieldType : BasePathToElementType
	{
		// Token: 0x17002EEE RID: 12014
		// (get) Token: 0x06009A9F RID: 39583 RVA: 0x0040A7A4 File Offset: 0x004089A4
		// (set) Token: 0x06009AA0 RID: 39584 RVA: 0x0040A7AC File Offset: 0x004089AC
		[XmlAttribute]
		public ExceptionPropertyURIType FieldURI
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

		// Token: 0x040057AA RID: 22442
		private ExceptionPropertyURIType fieldURIField;
	}
}
