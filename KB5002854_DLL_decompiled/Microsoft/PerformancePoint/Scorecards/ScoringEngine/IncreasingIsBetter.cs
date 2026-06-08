using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

public class IncreasingIsBetter : AbstractScoringAlgorithm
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
		if (targetValue.CurrentValue <= banding.ActualWorst)
		{
			targetValue.BandByValue = ((relatedActual.CurrentValue >= targetValue.CurrentValue) ? 1 : 0);
		}
		else
		{
			targetValue.BandByValue = num / num2;
		}
	}

	public override void ComputeScore(TargetValue targetValue)
	{
		ComputeBandByValueForAllBandTypes(targetValue);
		ComputeNBVandInBand(targetValue);
	}

	public void ComputeNBVandInBand(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		Banding banding = targetValue.BaseTarget.Banding;
		ArrayList arrayList = (ArrayList)banding.CustomBoundary.Clone();
		decimal bandByValue = targetValue.BandByValue;
		if (bandByValue >= banding.SpreadMaximum)
		{
			targetValue.InBand = banding.NumberOfBands;
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = AbstractScoringAlgorithm.MaxBandValue;
			return;
		}
		if (bandByValue < banding.SpreadMinimum)
		{
			targetValue.InBand = 1;
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = 0m;
			return;
		}
		arrayList.Insert(0, banding.SpreadMinimum);
		arrayList.Add(banding.SpreadMaximum);
		decimal num = 0m;
		decimal num2 = 0m;
		int num3 = banding.NumberOfBands;
		for (int i = 1; i < arrayList.Count; i++)
		{
			if (bandByValue < (decimal)arrayList[i])
			{
				decimal num4 = (decimal)arrayList[i - 1];
				num = (decimal)arrayList[i] - num4;
				if (!(num == AbstractScoringAlgorithm.MinBandValue))
				{
					num2 = bandByValue - num4;
					num3 = i;
					break;
				}
			}
		}
		decimal num5 = num2 / num;
		decimal num6 = (decimal)num3 / (decimal)banding.NumberOfBands * AbstractScoringAlgorithm.ToPercent;
		decimal num7 = (decimal)(num3 - 1) / (decimal)banding.NumberOfBands * AbstractScoringAlgorithm.ToPercent;
		decimal num8 = (num6 - num7) * num5;
		decimal normalizedBandValue = num7 + num8;
		targetValue.InBand = num3;
		targetValue.StatusInBand = targetValue.InBand;
		targetValue.NormalizedBandValue = normalizedBandValue;
	}
}
