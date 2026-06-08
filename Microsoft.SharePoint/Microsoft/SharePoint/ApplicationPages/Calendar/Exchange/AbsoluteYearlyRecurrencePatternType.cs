using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DFF RID: 3583
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class AbsoluteYearlyRecurrencePatternType : RecurrencePatternBaseType
	{
		// Token: 0x17002E98 RID: 11928
		// (get) Token: 0x060099CD RID: 39373 RVA: 0x0040A0BE File Offset: 0x004082BE
		// (set) Token: 0x060099CE RID: 39374 RVA: 0x0040A0C6 File Offset: 0x004082C6
		[XmlElement(Order = 0)]
		public int DayOfMonth
		{
			get
			{
				return this.dayOfMonthField;
			}
			set
			{
				this.dayOfMonthField = value;
			}
		}

		// Token: 0x17002E99 RID: 11929
		// (get) Token: 0x060099CF RID: 39375 RVA: 0x0040A0CF File Offset: 0x004082CF
		// (set) Token: 0x060099D0 RID: 39376 RVA: 0x0040A0D7 File Offset: 0x004082D7
		[XmlElement(Order = 1)]
		public MonthNamesType Month
		{
			get
			{
				return this.monthField;
			}
			set
			{
				this.monthField = value;
			}
		}

		// Token: 0x040056FF RID: 22271
		private int dayOfMonthField;

		// Token: 0x04005700 RID: 22272
		private MonthNamesType monthField;
	}
}
