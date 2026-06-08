using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E11 RID: 3601
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class DeletedOccurrenceInfoType
	{
		// Token: 0x17002EA7 RID: 11943
		// (get) Token: 0x060099FA RID: 39418 RVA: 0x0040A235 File Offset: 0x00408435
		// (set) Token: 0x060099FB RID: 39419 RVA: 0x0040A23D File Offset: 0x0040843D
		[XmlElement(Order = 0)]
		public DateTime Start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x0400572C RID: 22316
		private DateTime startField;
	}
}
