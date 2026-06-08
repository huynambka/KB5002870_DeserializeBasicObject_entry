using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class NameSimilarityLocalPruner : ILocalPruner
{
	private double _minNameSimilarityForIntColumn;

	public double MinNameSimilarityForIntegerColumn
	{
		get
		{
			return _minNameSimilarityForIntColumn;
		}
		set
		{
			_minNameSimilarityForIntColumn = value;
		}
	}

	public bool ShouldPrune(RelationshipCandidate candidate)
	{
		if (candidate == null)
		{
			throw new ArgumentNullException("candidate");
		}
		if (candidate.FromColumn.DataTypeClass == DataTypeClass.Integer && !candidate.IsDataContainmentSufficient)
		{
			LocalFeatures features = candidate.Features;
			if (features != null)
			{
				double num = Math.Max(features.FromColumnNameToColumnNameSimilarity, features.FromColumnNameToTableNameSimilarity);
				return num < MinNameSimilarityForIntegerColumn;
			}
		}
		return false;
	}
}
