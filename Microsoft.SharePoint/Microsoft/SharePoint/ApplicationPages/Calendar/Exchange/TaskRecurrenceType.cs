using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E17 RID: 3607
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class TaskRecurrenceType
	{
		// Token: 0x17002EDE RID: 11998
		// (get) Token: 0x06009A6D RID: 39533 RVA: 0x0040A604 File Offset: 0x00408804
		// (set) Token: 0x06009A6E RID: 39534 RVA: 0x0040A60C File Offset: 0x0040880C
		[XmlElement("DailyRecurrence", typeof(DailyRecurrencePatternType), Order = 0)]
		[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType), Order = 0)]
		[XmlElement("WeeklyRecurrence", typeof(WeeklyRecurrencePatternType), Order = 0)]
		[XmlElement("WeeklyRegeneration", typeof(WeeklyRegeneratingPatternType), Order = 0)]
		[XmlElement("YearlyRegeneration", typeof(YearlyRegeneratingPatternType), Order = 0)]
		[XmlElement("DailyRegeneration", typeof(DailyRegeneratingPatternType), Order = 0)]
		[XmlElement("MonthlyRegeneration", typeof(MonthlyRegeneratingPatternType), Order = 0)]
		[XmlElement("RelativeMonthlyRecurrence", typeof(RelativeMonthlyRecurrencePatternType), Order = 0)]
		[XmlElement("AbsoluteMonthlyRecurrence", typeof(AbsoluteMonthlyRecurrencePatternType), Order = 0)]
		[XmlElement("AbsoluteYearlyRecurrence", typeof(AbsoluteYearlyRecurrencePatternType), Order = 0)]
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

		// Token: 0x17002EDF RID: 11999
		// (get) Token: 0x06009A6F RID: 39535 RVA: 0x0040A615 File Offset: 0x00408815
		// (set) Token: 0x06009A70 RID: 39536 RVA: 0x0040A61D File Offset: 0x0040881D
		[XmlElement("NoEndRecurrence", typeof(NoEndRecurrenceRangeType), Order = 1)]
		[XmlElement("EndDateRecurrence", typeof(EndDateRecurrenceRangeType), Order = 1)]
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

		// Token: 0x0400576A RID: 22378
		private RecurrencePatternBaseType itemField;

		// Token: 0x0400576B RID: 22379
		private RecurrenceRangeBaseType item1Field;
	}
}
