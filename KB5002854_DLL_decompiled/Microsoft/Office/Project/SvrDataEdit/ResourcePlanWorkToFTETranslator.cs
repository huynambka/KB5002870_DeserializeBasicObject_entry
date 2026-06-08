using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class ResourcePlanWorkToFTETranslator : TimephasedWorkUnitTranslator
{
	private IFTEConverter _fteConverter;

	internal ResourcePlanWorkToFTETranslator(IFTEConverter fteConverter)
	{
		_fteConverter = fteConverter;
	}

	public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
	{
		return _fteConverter.FromWork(work, intervalStart, intervalEnd);
	}
}
