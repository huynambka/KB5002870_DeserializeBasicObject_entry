using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal abstract class TimephasedWorkUnitTranslator : ITimephasedWorkUnitTranslator
{
	public double Translate(double work, ITimephasedInterval interval)
	{
		return Translate(work, interval.Start, interval.End);
	}

	public abstract double Translate(double work, DateTime intervalStart, DateTime intervalEnd);
}
