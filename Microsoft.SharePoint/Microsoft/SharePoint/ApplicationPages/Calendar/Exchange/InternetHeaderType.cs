using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E1A RID: 3610
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class InternetHeaderType
	{
		// Token: 0x17002EE0 RID: 12000
		// (get) Token: 0x06009A72 RID: 39538 RVA: 0x0040A62E File Offset: 0x0040882E
		// (set) Token: 0x06009A73 RID: 39539 RVA: 0x0040A636 File Offset: 0x00408836
		[XmlAttribute]
		public string HeaderName
		{
			get
			{
				return this.headerNameField;
			}
			set
			{
				this.headerNameField = value;
			}
		}

		// Token: 0x17002EE1 RID: 12001
		// (get) Token: 0x06009A74 RID: 39540 RVA: 0x0040A63F File Offset: 0x0040883F
		// (set) Token: 0x06009A75 RID: 39541 RVA: 0x0040A647 File Offset: 0x00408847
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04005776 RID: 22390
		private string headerNameField;

		// Token: 0x04005777 RID: 22391
		private string valueField;
	}
}
