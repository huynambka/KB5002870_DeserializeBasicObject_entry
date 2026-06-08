using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public static class DMMeasureReaderWriterFactory
{
	public static IReader<DataModelingMeasureCollection, DataModelingMeasure> GetMeasureCollectionReader(int compatLevel, CompatibilityType compatType)
	{
		return new DMMeasureCollectionO15Reader();
	}

	public static IWriter<ICollection<DataModelingMeasure>, DataModelingMeasure> GetMeasureCollectionWriter(int compatLevel, CompatibilityType compatType)
	{
		return new DMMeasureCollectionO15Writer();
	}

	public static ICleaner<IDataModelingMeasureCollection, DataModelingMeasure> GetMeasureCollectionCleaner(int compatLevel, CompatibilityType compatType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (((int)compatType == 0 && compatLevel >= 100) || ((int)compatType == 1 && compatLevel >= 1050))
		{
			return new DMMeasureCollectionCleanerO15();
		}
		throw new ArgumentException();
	}
}
