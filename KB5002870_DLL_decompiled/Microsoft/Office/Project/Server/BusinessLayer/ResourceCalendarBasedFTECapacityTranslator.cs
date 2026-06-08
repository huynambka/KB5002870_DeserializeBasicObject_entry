using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceCalendarBasedFTECapacityTranslator : TimephasedWorkUnitTranslator
{
	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		if (!(work <= 0.0))
		{
			return 1.0;
		}
		return 0.0;
	}
}
