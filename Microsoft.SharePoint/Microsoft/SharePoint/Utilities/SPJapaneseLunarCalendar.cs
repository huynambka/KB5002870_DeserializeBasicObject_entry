using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A3 RID: 8611
	internal class SPJapaneseLunarCalendar : SPFarEastLunarCalendar, ISPCalendar
	{
		// Token: 0x060152BA RID: 86714 RVA: 0x00825566 File Offset: 0x00823766
		internal SPJapaneseLunarCalendar()
			: base(new JapaneseLunarCalendarImpl())
		{
		}
	}
}
