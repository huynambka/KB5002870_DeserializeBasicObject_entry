namespace Microsoft.SharePoint.Utilities;

internal class SPJapaneseLunarCalendar : SPFarEastLunarCalendar, ISPCalendar
{
	internal SPJapaneseLunarCalendar()
		: base(new JapaneseLunarCalendarImpl())
	{
	}
}
