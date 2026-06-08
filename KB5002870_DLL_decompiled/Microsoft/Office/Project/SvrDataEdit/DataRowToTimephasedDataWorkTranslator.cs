using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class DataRowToTimephasedDataWorkTranslator : TimephasedWorkUnitTranslator
{
	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		return work * 100.0;
	}
}
