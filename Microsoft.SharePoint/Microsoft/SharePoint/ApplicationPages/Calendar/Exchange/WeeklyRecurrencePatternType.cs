using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E04 RID: 3588
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class WeeklyRecurrencePatternType : IntervalRecurrencePatternBaseType
	{
		// Token: 0x17002E9D RID: 11933
		// (get) Token: 0x060099DA RID: 39386 RVA: 0x0040A12B File Offset: 0x0040832B
		// (set) Token: 0x060099DB RID: 39387 RVA: 0x0040A133 File Offset: 0x00408333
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

		// Token: 0x04005717 RID: 22295
		private string daysOfWeekField;
	}
}
