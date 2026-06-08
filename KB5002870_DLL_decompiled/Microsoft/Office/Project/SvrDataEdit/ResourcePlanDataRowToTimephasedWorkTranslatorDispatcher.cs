using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class ResourcePlanDataRowToTimephasedWorkTranslatorDispatcher : ResourcePlanWorkTranslatorDispatcher
{
	internal ResourcePlanDataRowToTimephasedWorkTranslatorDispatcher(IPlatformContext context, SvrDoc doc, bool isFTE)
		: base(context, doc, isFTE)
	{
	}

	protected override ITimephasedWorkUnitTranslator GetTranslatorForFTE(IFTEConverter converter)
	{
		ResourcePlanFTEToWorkTranslator resourcePlanFTEToWorkTranslator = new ResourcePlanFTEToWorkTranslator(converter);
		ITimephasedWorkUnitTranslator translatorForNonFTE = GetTranslatorForNonFTE();
		return new CompoundWorkTranslator(resourcePlanFTEToWorkTranslator, translatorForNonFTE);
	}

	protected override ITimephasedWorkUnitTranslator GetTranslatorForNonFTE()
	{
		return new DataRowToTimephasedDataWorkTranslator();
	}
}
