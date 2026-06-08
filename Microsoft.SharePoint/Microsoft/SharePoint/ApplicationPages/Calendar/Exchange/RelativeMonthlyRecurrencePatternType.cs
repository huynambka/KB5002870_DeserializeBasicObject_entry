using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E05 RID: 3589
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class RelativeMonthlyRecurrencePatternType : IntervalRecurrencePatternBaseType
	{
		// Token: 0x17002E9E RID: 11934
		// (get) Token: 0x060099DD RID: 39389 RVA: 0x0040A144 File Offset: 0x00408344
		// (set) Token: 0x060099DE RID: 39390 RVA: 0x0040A14C File Offset: 0x0040834C
		[XmlElement(Order = 0)]
		public DayOfWeekType DaysOfWeek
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

		// Token: 0x17002E9F RID: 11935
		// (get) Token: 0x060099DF RID: 39391 RVA: 0x0040A155 File Offset: 0x00408355
		// (set) Token: 0x060099E0 RID: 39392 RVA: 0x0040A15D File Offset: 0x0040835D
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

		// Token: 0x04005718 RID: 22296
		private DayOfWeekType daysOfWeekField;

		// Token: 0x04005719 RID: 22297
		private DayOfWeekIndexType dayOfWeekIndexField;
	}
}
