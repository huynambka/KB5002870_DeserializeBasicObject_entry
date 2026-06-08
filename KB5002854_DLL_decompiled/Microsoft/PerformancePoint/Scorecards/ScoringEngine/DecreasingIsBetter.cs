using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

public class DecreasingIsBetter : AbstractScoringAlgorithm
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
		if (targetValue.CurrentValue >= banding.ActualWorst)
		{
			targetValue.BandByValue = ((relatedActual.CurrentValue <= targetValue.CurrentValue) ? 1 : 0);
		}
		else
		{
			targetValue.BandByValue = 1.0m - num / num2;
		}
	}

	public override void ComputeScore(TargetValue targetValue)
	{
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		ComputeBandByValueForAllBandTypes(targetValue);
		Banding banding = targetValue.BaseTarget.Banding;
		ArrayList arrayList = (ArrayList)banding.CustomBoundary.Clone();
		ArrayList arrayList2 = new ArrayList();
		for (int num = arrayList.Count - 1; num >= 0; num--)
		{
			arrayList2.Add(arrayList[num]);
		}
		decimal bandByValue = targetValue.BandByValue;
		if (targetValue.CurrentValue >= banding.ActualWorst && targetValue.BaseTarget.Banding.Type == BandType.Normalized)
		{
			targetValue.InBand = 1;
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = 0m;
			return;
		}
		if (bandByValue <= banding.SpreadMinimum)
		{
			targetValue.InBand = banding.NumberOfBands;
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = AbstractScoringAlgorithm.MaxBandValue;
			return;
		}
		if (bandByValue > banding.SpreadMaximum)
		{
			targetValue.InBand = 1;
			targetValue.StatusInBand = targetValue.InBand;
			targetValue.NormalizedBandValue = 0m;
			return;
		}
		arrayList2.Insert(0, banding.SpreadMaximum);
		arrayList2.Add(banding.SpreadMinimum);
		decimal num2 = 0m;
		decimal num3 = 0m;
		int num4 = banding.NumberOfBands;
		for (int i = 1; i < arrayList2.Count; i++)
		{
			if (bandByValue > (decimal)arrayList2[i])
			{
				decimal num5 = (decimal)arrayList2[i - 1];
				num2 = num5 - (decimal)arrayList2[i];
				if (!(num2 == AbstractScoringAlgorithm.MinBandValue))
				{
					num3 = num5 - bandByValue;
					num4 = i;
					break;
				}
			}
		}
		decimal num6 = num3 / num2;
		decimal num7 = (decimal)num4 / (decimal)banding.NumberOfBands * AbstractScoringAlgorithm.ToPercent;
		decimal num8 = (decimal)(num4 - 1) / (decimal)banding.NumberOfBands * AbstractScoringAlgorithm.ToPercent;
		decimal num9 = (num7 - num8) * num6;
		decimal normalizedBandValue = num8 + num9;
		targetValue.InBand = num4;
		targetValue.StatusInBand = targetValue.InBand;
		targetValue.NormalizedBandValue = normalizedBandValue;
	}
}
