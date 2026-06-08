using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E01 RID: 3585
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class RelativeYearlyRecurrencePatternType : RecurrencePatternBaseType
	{
		// Token: 0x17002E9A RID: 11930
		// (get) Token: 0x060099D2 RID: 39378 RVA: 0x0040A0E8 File Offset: 0x004082E8
		// (set) Token: 0x060099D3 RID: 39379 RVA: 0x0040A0F0 File Offset: 0x004082F0
		[XmlElement(Order = 0)]
		public string DaysOfWeek
		{
			get
			{
				return this.daysOfWeekField;
			}
			set
			{
				this.daysOfWeekField = value;
			}
		}

		// Token: 0x17002E9B RID: 11931
		// (get) Token: 0x060099D4 RID: 39380 RVA: 0x0040A0F9 File Offset: 0x004082F9
		// (set) Token: 0x060099D5 RID: 39381 RVA: 0x0040A101 File Offset: 0x00408301
		[XmlElement(Order = 1)]
		public DayOfWeekIndexType DayOfWeekIndex
		{
			get
			{
				return this.dayOfWeekIndexField;
			}
			set
			{
				this.dayOfWeekIndexField = value;
			}
		}

		// Token: 0x17002E9C RID: 11932
		// (get) Token: 0x060099D6 RID: 39382 RVA: 0x0040A10A File Offset: 0x0040830A
		// (set) Token: 0x060099D7 RID: 39383 RVA: 0x0040A112 File Offset: 0x00408312
		[XmlElement(Order = 2)]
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

		// Token: 0x0400570E RID: 22286
		private string daysOfWeekField;

		// Token: 0x0400570F RID: 22287
		private DayOfWeekIndexType dayOfWeekIndexField;

		// Token: 0x04005710 RID: 22288
		private MonthNamesType monthField;
	}
}
