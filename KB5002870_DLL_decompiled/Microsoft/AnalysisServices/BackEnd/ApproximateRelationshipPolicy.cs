using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class ApproximateRelationshipPolicy : IApproximateRelationshipPolicy
{
	private long[] _steps;

	private double[] _ratios;

	internal ApproximateRelationshipPolicy(long[] steps, double[] ratios)
	{
		if (steps == null)
		{
			throw new ArgumentNullException("steps");
		}
		if (ratios == null)
		{
			throw new ArgumentNullException("ratios");
		}
		_steps = new long[steps.Length];
		steps.CopyTo(_steps, 0);
		_ratios = new double[ratios.Length];
		ratios.CopyTo(_ratios, 0);
		if (_steps.Length + 1 != _ratios.Length)
		{
			throw new ArgumentOutOfRangeException("ratios");
		}
		for (int i = 0; i < _steps.Length; i++)
		{
			if (_steps[i] <= 0)
			{
				throw new ArgumentOutOfRangeException("steps");
			}
			if (i > 0 && _steps[i] <= _steps[i - 1])
			{
				throw new ArgumentOutOfRangeException("steps");
			}
		}
		for (int j = 0; j < _ratios.Length; j++)
		{
			if (_ratios[j] < 0.0 || _ratios[j] >= 1.0)
			{
				throw new ArgumentOutOfRangeException("ratios");
			}
		}
	}

	public long GetMaxViolationsAllowed(RelationshipCandidate candidate)
	{
		if (candidate == null)
		{
			throw new ArgumentNullException("candidate");
		}
		ColumnHelperObject fromColumn = candidate.FromColumn;
		if (fromColumn != null && _steps != null)
		{
			long cardinality = fromColumn.Cardinality;
			return GetMaxViolationsAllowed(cardinality);
		}
		return 0L;
	}

	internal long GetMaxViolationsAllowed(long fromColumnCardinality)
	{
		int i = 0;
		for (int num = _steps.Length; i < num; i++)
		{
			if (fromColumnCardinality <= _steps[i])
			{
				return (long)((double)fromColumnCardinality * _ratios[i]);
			}
		}
		return (long)((double)fromColumnCardinality * _ratios[_ratios.Length - 1]);
	}
}
