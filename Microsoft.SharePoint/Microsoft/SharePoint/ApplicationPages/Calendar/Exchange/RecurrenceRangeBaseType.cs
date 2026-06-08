using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E0C RID: 3596
	[XmlInclude(typeof(EndDateRecurrenceRangeType))]
	[XmlInclude(typeof(NoEndRecurrenceRangeType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(NumberedRecurrenceRangeType))]
	[Serializable]
	public abstract class RecurrenceRangeBaseType
	{
		// Token: 0x17002EA0 RID: 11936
		// (get) Token: 0x060099E7 RID: 39399 RVA: 0x0040A196 File Offset: 0x00408396
		// (set) Token: 0x060099E8 RID: 39400 RVA: 0x0040A19E File Offset: 0x0040839E
		[XmlElement(DataType = "date", Order = 0)]
		public DateTime StartDate
		{
			get
			{
				return this.startDateField;
			}
			set
			{
				this.startDateField = value;
			}
		}

		// Token: 0x04005725 RID: 22309
		private DateTime startDateField;
	}
}
