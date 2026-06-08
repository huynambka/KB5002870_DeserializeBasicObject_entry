using System;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

public class CloserToTargetIsBetter : AbstractScoringAlgorithm
{
	public override void ComputeBandByValueForNormalizedBandType(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		Banding banding = targetValue.BaseTarget.Banding;
		KpiMeasureValue relatedActual = targetValue.RelatedActual;
		decimal num = relatedActual.CurrentValue - banding.ActualWorst;
		decimal num2 = targetValue.CurrentValue - banding.ActualWorst;
		if (targetValue.CurrentValue == banding.ActualWorst)
		{
			targetValue.BandByValue = ((relatedActual.CurrentValue == targetValue.CurrentValue) ? 1 : 0);
		}
		else
		{
			targetValue.BandByValue = num / num2;
		}
	}

	public override void ComputeScore(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		ComputeBandByValueForAllBandTypes(targetValue);
		IncreasingIsBetter increasingIsBetter = (IncreasingIsBetter)Scoring.GetScoringAlgorithm(KpiPattern.IncreasingIsBetter);
		increasingIsBetter.ComputeNBVandInBand(targetValue);
		Banding banding = targetValue.BaseTarget.Banding;
		if (targetValue.InBand <= banding.NumberOfBands / 2)
		{
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = 2m * targetValue.NormalizedBandValue;
		}
		else
		{
			targetValue.StatusInBand = banding.NumberOfBands + 1 - targetValue.InBand;
			targetValue.NormalizedBandValue = 2m * (100m - targetValue.NormalizedBandValue);
		}
	}
}
