using System;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class UserDefinedHoursToFTECapacityTranslator : TimephasedWorkUnitTranslator
{
	private UserDefinedFTECapacityProvider _capProvider;

	internal UserDefinedHoursToFTECapacityTranslator(CalNode stdCal, decimal fteSetting)
	{
		if (fteSetting < 0m)
		{
			throw new ArgumentException("fteSetting must not be less than zero.");
		}
		_capProvider = new UserDefinedFTECapacityProvider(stdCal, (long)fteSetting);
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		double num = _capProvider.GetCapacity(intervalStart, intervalEnd) / 600.0;
		if (num == 0.0)
		{
			return 0.0;
		}
		return work / num;
	}
}
