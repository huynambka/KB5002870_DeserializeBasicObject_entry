using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DFD RID: 3581
	[XmlInclude(typeof(DailyRecurrencePatternType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(WeeklyRecurrencePatternType))]
	[XmlInclude(typeof(AbsoluteMonthlyRecurrencePatternType))]
	[XmlInclude(typeof(RelativeMonthlyRecurrencePatternType))]
	[XmlInclude(typeof(RegeneratingPatternBaseType))]
	[XmlInclude(typeof(YearlyRegeneratingPatternType))]
	[XmlInclude(typeof(MonthlyRegeneratingPatternType))]
	[XmlInclude(typeof(WeeklyRegeneratingPatternType))]
	[XmlInclude(typeof(DailyRegeneratingPatternType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public abstract class IntervalRecurrencePatternBaseType : RecurrencePatternBaseType
	{
		// Token: 0x17002E96 RID: 11926
		// (get) Token: 0x060099C7 RID: 39367 RVA: 0x0040A08C File Offset: 0x0040828C
		// (set) Token: 0x060099C8 RID: 39368 RVA: 0x0040A094 File Offset: 0x00408294
		[XmlElement(Order = 0)]
		public int Interval
		{
			get
			{
				return this.intervalField;
			}
			set
			{
				this.intervalField = value;
			}
		}

		// Token: 0x040056FD RID: 22269
		private int intervalField;
	}
}
