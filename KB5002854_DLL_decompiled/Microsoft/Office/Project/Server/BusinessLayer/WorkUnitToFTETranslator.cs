using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkUnitToFTETranslator : TimephasedWorkUnitTranslator
{
	private IFTEConverter _fteConverter;

	internal WorkUnitToFTETranslator(IFTEConverter fteConverter)
	{
		_fteConverter = fteConverter;
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		if (work == 0.0)
		{
			return work;
		}
		return _fteConverter.FromWork(work, intervalStart, intervalEnd);
	}
}
