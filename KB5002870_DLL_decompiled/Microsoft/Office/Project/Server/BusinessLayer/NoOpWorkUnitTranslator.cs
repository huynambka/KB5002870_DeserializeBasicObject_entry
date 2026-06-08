using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NoOpWorkUnitTranslator : TimephasedWorkUnitTranslator
{
	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		return work;
	}
}
