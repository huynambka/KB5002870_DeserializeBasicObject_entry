using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DFB RID: 3579
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class RecurrenceType
	{
		// Token: 0x17002E94 RID: 11924
		// (get) Token: 0x060099C1 RID: 39361 RVA: 0x0040A05A File Offset: 0x0040825A
		// (set) Token: 0x060099C2 RID: 39362 RVA: 0x0040A062 File Offset: 0x00408262
		[XmlElement("AbsoluteYearlyRecurrence", typeof(AbsoluteYearlyRecurrencePatternType), Order = 0)]
		[XmlElement("DailyRecurrence", typeof(DailyRecurrencePatternType), Order = 0)]
		[XmlElement("AbsoluteMonthlyRecurrence", typeof(AbsoluteMonthlyRecurrencePatternType), Order = 0)]
		[XmlElement("WeeklyRecurrence", typeof(WeeklyRecurrencePatternType), Order = 0)]
		[XmlElement("RelativeMonthlyRecurrence", typeof(RelativeMonthlyRecurrencePatternType), Order = 0)]
		[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType), Order = 0)]
		public RecurrencePatternBaseType Item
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

		// Token: 0x17002E95 RID: 11925
		// (get) Token: 0x060099C3 RID: 39363 RVA: 0x0040A06B File Offset: 0x0040826B
		// (set) Token: 0x060099C4 RID: 39364 RVA: 0x0040A073 File Offset: 0x00408273
		[XmlElement("EndDateRecurrence", typeof(EndDateRecurrenceRangeType), Order = 1)]
		[XmlElement("NoEndRecurrence", typeof(NoEndRecurrenceRangeType), Order = 1)]
		[XmlElement("NumberedRecurrence", typeof(NumberedRecurrenceRangeType), Order = 1)]
		public RecurrenceRangeBaseType Item1
		{
			get
			{
				return this.item1Field;
			}
			set
			{
				this.item1Field = value;
			}
		}

		// Token: 0x040056FB RID: 22267
		private RecurrencePatternBaseType itemField;

		// Token: 0x040056FC RID: 22268
		private RecurrenceRangeBaseType item1Field;
	}
}
