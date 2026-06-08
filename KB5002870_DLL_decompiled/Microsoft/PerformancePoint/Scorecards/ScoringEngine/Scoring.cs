using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

public sealed class Scoring
{
	public const int InvalidIndicator = -2;

	public const int NoData = -1;

	private static Dictionary<KpiPattern, AbstractScoringAlgorithm> algorithmLookupTable;

	public static AbstractScoringAlgorithm GetScoringAlgorithm(KpiPattern pattern)
	{
		AbstractScoringAlgorithm abstractScoringAlgorithm = algorithmLookupTable[pattern];
		if (abstractScoringAlgorithm == null)
		{
			throw new ScoringException(string.Concat("Scoring Algorithm {", pattern, "} does not exist."), ErrorCode.ScoringAlgorithmNotFound);
		}
		return abstractScoringAlgorithm;
	}

	static Scoring()
	{
		algorithmLookupTable = new Dictionary<KpiPattern, AbstractScoringAlgorithm>();
		algorithmLookupTable.Add(KpiPattern.CloserToTargetIsBetter, new CloserToTargetIsBetter());
		algorithmLookupTable.Add(KpiPattern.DecreasingIsBetter, new DecreasingIsBetter());
		algorithmLookupTable.Add(KpiPattern.IncreasingIsBetter, new IncreasingIsBetter());
	}

	private Scoring()
	{
	}

	public static void ComputeScore(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		Banding banding = targetValue.BaseTarget.Banding;
		if (banding.NumberOfBands < 1)
		{
			targetValue.InBand = -2;
			return;
		}
		if ((banding.Type == BandType.Actual && (targetValue.RelatedActual.IsInError || targetValue.RelatedActual.IsNull || targetValue.RelatedActual.CurrentValue == decimal.MinValue)) || (banding.Type == BandType.Normalized && (targetValue.RelatedActual.IsInError || targetValue.RelatedActual.IsNull || targetValue.RelatedActual.CurrentValue == decimal.MinValue || targetValue.IsInError || targetValue.IsNull || targetValue.CurrentValue == decimal.MinValue)) || (banding.Type == BandType.StatedScore && (targetValue.IsStatedScoreInError || targetValue.IsStatedScoreNull || targetValue.StatedScoreValue == decimal.MinValue)))
		{
			targetValue.InBand = -1;
			return;
		}
		AbstractScoringAlgorithm scoringAlgorithm = GetScoringAlgorithm(targetValue.BaseTarget.Pattern);
		scoringAlgorithm.ComputeScore(targetValue);
	}

	public static void ComputeScores(TargetValueCollection targetValueCollection)
	{
		if (targetValueCollection == null)
		{
			return;
		}
		foreach (TargetValue item in targetValueCollection)
		{
			ComputeScore(item);
		}
	}
}
