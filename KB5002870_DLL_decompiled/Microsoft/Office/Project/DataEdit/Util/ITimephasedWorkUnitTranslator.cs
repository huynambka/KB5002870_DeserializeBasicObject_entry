using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal interface ITimephasedWorkUnitTranslator
{
	double Translate(double work, DateTime intervalStart, DateTime intervalEnd);

	double Translate(double work, ITimephasedInterval interval);
}
