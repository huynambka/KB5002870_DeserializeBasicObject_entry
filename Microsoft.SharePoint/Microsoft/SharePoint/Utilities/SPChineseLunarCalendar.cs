using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A2 RID: 8610
	internal class SPChineseLunarCalendar : SPFarEastLunarCalendar, ISPCalendar
	{
		// Token: 0x060152B9 RID: 86713 RVA: 0x00825559 File Offset: 0x00823759
		internal SPChineseLunarCalendar()
			: base(new ChineseLunarCalendarImpl())
		{
		}
	}
}
