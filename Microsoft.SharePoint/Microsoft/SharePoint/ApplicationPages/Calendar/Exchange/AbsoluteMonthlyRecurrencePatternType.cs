using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DFE RID: 3582
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class AbsoluteMonthlyRecurrencePatternType : IntervalRecurrencePatternBaseType
	{
		// Token: 0x17002E97 RID: 11927
		// (get) Token: 0x060099CA RID: 39370 RVA: 0x0040A0A5 File Offset: 0x004082A5
		// (set) Token: 0x060099CB RID: 39371 RVA: 0x0040A0AD File Offset: 0x004082AD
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

		// Token: 0x040056FE RID: 22270
		private int dayOfMonthField;
	}
}
