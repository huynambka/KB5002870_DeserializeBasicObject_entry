using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DMMeasureCollectionReader : DMMeasureCollectionReaderWriter, IReader<DataModelingMeasureCollection, DataModelingMeasure>
{
	public abstract IEnumerable<DataModelingMeasure> ReadFromServer(DataModelingMeasureCollection measures, DataModelingSandbox sandbox);

	internal static CalculationProperty GetCalculationProperty(MdxScript script, string calculationReference)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (CalculationProperty item in (ModelComponentCollection)script.CalculationProperties)
		{
			CalculationProperty val = item;
			if ((int)val.CalculationType == 0 && string.CompareOrdinal(val.CalculationReference, calculationReference) == 0)
			{
				return val;
			}
		}
		return null;
	}

	protected void SetMeasureTranslations(CalculationProperty calcProperty, DataModelingMeasure measure)
	{
		if (measure != null && calcProperty != null)
		{
			measure.Translations.CopyFrom(calcProperty.Translations);
		}
	}
}
