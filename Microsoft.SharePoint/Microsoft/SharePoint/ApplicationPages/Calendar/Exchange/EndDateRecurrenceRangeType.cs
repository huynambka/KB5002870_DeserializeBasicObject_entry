using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E0D RID: 3597
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class EndDateRecurrenceRangeType : RecurrenceRangeBaseType
	{
		// Token: 0x17002EA1 RID: 11937
		// (get) Token: 0x060099EA RID: 39402 RVA: 0x0040A1AF File Offset: 0x004083AF
		// (set) Token: 0x060099EB RID: 39403 RVA: 0x0040A1B7 File Offset: 0x004083B7
		[XmlElement(DataType = "date", Order = 0)]
		public DateTime EndDate
		{
			get
			{
				return this.endDateField;
			}
			set
			{
				this.endDateField = value;
			}
		}

		// Token: 0x04005726 RID: 22310
		private DateTime endDateField;
	}
}
