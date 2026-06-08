using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkUnitsToDaysTranslator : TimephasedWorkUnitTranslator
{
	private double _unitsPerDay;

	internal WorkUnitsToDaysTranslator(double workUnitsPerDay)
	{
		if (workUnitsPerDay == 0.0)
		{
			throw new ArgumentException("workUnitsPerDay cannot be zero");
		}
		_unitsPerDay = workUnitsPerDay;
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		return work / _unitsPerDay;
	}
}
