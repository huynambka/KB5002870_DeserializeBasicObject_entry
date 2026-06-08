using Microsoft.Office.Project.DataEdit.Calendars;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class UserDefinedFTECapacityProvider : CompoundResourceCapacityProvider
{
	internal UserDefinedFTECapacityProvider(CalNode stdCal, long defaultCapacityPerDay)
		: base(new StandardCalendarBasedCapacityProvider(stdCal, defaultCapacityPerDay), new AbsoluteDaysBasedCapacityProvider(defaultCapacityPerDay))
	{
	}
}
