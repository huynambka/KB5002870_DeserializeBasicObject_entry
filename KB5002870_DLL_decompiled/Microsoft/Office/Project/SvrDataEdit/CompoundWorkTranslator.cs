using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class CompoundWorkTranslator : TimephasedWorkUnitTranslator
{
	private IEnumerable<ITimephasedWorkUnitTranslator> _translators;

	internal CompoundWorkTranslator(params ITimephasedWorkUnitTranslator[] translators)
	{
		if (translators == null || !translators.Any((ITimephasedWorkUnitTranslator t) => t != null))
		{
			throw new ArgumentException("translators should be non-null and non-empty");
		}
		_translators = translators;
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		foreach (ITimephasedWorkUnitTranslator item in _translators.Where((ITimephasedWorkUnitTranslator t) => t != null))
		{
			work = item.Translate(work, intervalStart, intervalEnd);
		}
		return work;
	}
}
