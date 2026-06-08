using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class ResourcePlanTimephasedToDataRowWorkTranslatorDispatcher : ResourcePlanWorkTranslatorDispatcher
{
	internal ResourcePlanTimephasedToDataRowWorkTranslatorDispatcher(IPlatformContext context, SvrDoc doc, bool isFTE)
		: base(context, doc, isFTE)
	{
	}

	protected override ITimephasedWorkUnitTranslator GetTranslatorForFTE(IFTEConverter converter)
	{
		ITimephasedWorkUnitTranslator translatorForNonFTE = GetTranslatorForNonFTE();
		ResourcePlanWorkToFTETranslator resourcePlanWorkToFTETranslator = new ResourcePlanWorkToFTETranslator(converter);
		return new CompoundWorkTranslator(translatorForNonFTE, resourcePlanWorkToFTETranslator);
	}

	protected override ITimephasedWorkUnitTranslator GetTranslatorForNonFTE()
	{
		return new TimephasedDataToDataRowWorkTranslator();
	}
}
