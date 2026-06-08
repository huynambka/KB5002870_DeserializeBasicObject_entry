using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class TranslationEqualityComparer : IEqualityComparer<DataModelingTranslation>
{
	public bool Equals(DataModelingTranslation x, DataModelingTranslation y)
	{
		if (x == null && y == null)
		{
			return true;
		}
		if ((x == null && y != null) || (x != null && y == null))
		{
			return false;
		}
		if (x.OwingCollection != y.OwingCollection)
		{
			return false;
		}
		if (x.Language != y.Language)
		{
			return false;
		}
		return true;
	}

	public int GetHashCode(DataModelingTranslation obj)
	{
		return obj.OwingCollection.GetHashCode() ^ obj.Language.GetHashCode();
	}
}
