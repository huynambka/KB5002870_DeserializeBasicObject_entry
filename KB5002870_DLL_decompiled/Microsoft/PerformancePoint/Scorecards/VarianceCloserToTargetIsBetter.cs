using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

public class VarianceCloserToTargetIsBetter : AbstractVarianceAlgorithm
{
	protected override decimal GetBandingThreshold(TargetValue targetValue, out bool shouldForcePositive)
	{
		ArrayList customBoundary = targetValue.BaseTarget.Banding.CustomBoundary;
		decimal bandByValue = targetValue.BandByValue;
		shouldForcePositive = false;
		bool flag = customBoundary.Count % 2 == 0;
		BandType type = targetValue.BaseTarget.Banding.Type;
		if (flag)
		{
			decimal num = (decimal)customBoundary[customBoundary.Count / 2 - 1];
			decimal num2 = (decimal)customBoundary[customBoundary.Count / 2];
			if (type == BandType.Normalized || type == BandType.Actual)
			{
				if (bandByValue <= num)
				{
					return num;
				}
				if (bandByValue >= num2)
				{
					return num2;
				}
				return decimal.MinValue;
			}
		}
		else
		{
			decimal num3 = (decimal)customBoundary[(customBoundary.Count + 1) / 2 - 1];
			decimal num = (decimal)customBoundary[(customBoundary.Count - 1) / 2 - 1];
			decimal num2 = (decimal)customBoundary[(customBoundary.Count + 1) / 2];
			if (type == BandType.Normalized || type == BandType.Actual)
			{
				shouldForcePositive = !(bandByValue <= num) && !(bandByValue >= num2);
				return (bandByValue <= num3) ? num : num2;
			}
		}
		return 0m;
	}

	protected override decimal CalculateBasicVarianceFromTarget(decimal target, decimal actual, bool shouldForcePositive)
	{
		if (shouldForcePositive)
		{
			return Math.Max(target, actual) - Math.Min(target, actual);
		}
		if (!(actual < target))
		{
			return target - actual;
		}
		return actual - target;
	}

	protected override decimal GetTheInvert(decimal target, decimal actual, decimal basicVariance)
	{
		if (target == 0m && actual == 0m)
		{
			return -1m;
		}
		if (target == 0m)
		{
			return actual - 1m;
		}
		basicVariance /= Math.Abs(target);
		if (!(actual > target))
		{
			return basicVariance + 1m;
		}
		return 1m - basicVariance;
	}

	protected override void CalculateInfinityVariance(KpiMeasureValue actual, KpiMeasureValue target, Variance variance)
	{
		if (target.IsInfinity != 0 || actual.IsInfinity != 0)
		{
			if (target.IsInfinity != 0 && actual.IsInfinity != 0)
			{
				variance.IsNaN = true;
			}
			else if (target.IsInfinity != 0 && variance.Settings.DisplayType != VarianceDisplayType.ShowValue)
			{
				variance.IsNaN = true;
			}
			else if (variance.Settings.DisplayType == VarianceDisplayType.ShowValue)
			{
				variance.IsInfinity = -1;
			}
			else if (target.CurrentValue == 0m)
			{
				variance.IsInfinity = actual.IsInfinity;
			}
			else
			{
				variance.IsInfinity = -1;
			}
		}
	}

	protected override decimal CalculateVarianceWhenTargetIsZero(decimal actual)
	{
		return actual;
	}
}
