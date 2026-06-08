using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class ResourcePlanFTEToWorkTranslator : TimephasedWorkUnitTranslator
{
	private IFTEConverter _fteConverter;

	internal ResourcePlanFTEToWorkTranslator(IFTEConverter fteConverter)
	{
		_fteConverter = fteConverter;
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		return _fteConverter.ToWork(work, intervalStart, intervalEnd);
	}
}
