namespace Microsoft.SharePoint.Utilities;

internal class SPChineseLunarCalendar : SPFarEastLunarCalendar, ISPCalendar
{
	internal SPChineseLunarCalendar()
		: base(new ChineseLunarCalendarImpl())
	{
	}
}
