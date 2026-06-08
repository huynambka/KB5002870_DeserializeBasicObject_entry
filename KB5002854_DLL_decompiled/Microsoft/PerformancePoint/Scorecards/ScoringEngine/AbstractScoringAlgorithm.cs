using System;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

public abstract class AbstractScoringAlgorithm
{
	protected static readonly decimal MinBandValue = 0m;

	protected static readonly decimal MaxBandValue = 100m;

	protected static readonly decimal ToPercent = 100m;

	public virtual void ComputeBandByValueForNormalizedBandType(TargetValue targetValue)
	{
	}

	public abstract void ComputeScore(TargetValue targetValue);

	public virtual void ComputeBandByValueForAllBandTypes(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		Banding banding = targetValue.BaseTarget.Banding;
		KpiMeasureValue relatedActual = targetValue.RelatedActual;
		switch (banding.Type)
		{
		case BandType.Actual:
			targetValue.BandByValue = relatedActual.CurrentValue;
			break;
		case BandType.StatedScore:
			targetValue.BandByValue = targetValue.StatedScoreValue;
			break;
		default:
			ComputeBandByValueForNormalizedBandType(targetValue);
			break;
		}
	}
}
