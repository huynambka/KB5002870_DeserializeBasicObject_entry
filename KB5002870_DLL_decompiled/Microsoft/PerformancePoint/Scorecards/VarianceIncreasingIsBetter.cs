using System;

namespace Microsoft.PerformancePoint.Scorecards;

public class VarianceIncreasingIsBetter : AbstractVarianceAlgorithm
{
	protected override decimal GetBandingThreshold(TargetValue targetValue, out bool shouldForcePositive)
	{
		shouldForcePositive = false;
		return (decimal)targetValue.BaseTarget.Banding.CustomBoundary[targetValue.BaseTarget.Banding.CustomBoundary.Count - 1];
	}

	protected override decimal CalculateBasicVarianceFromTarget(decimal target, decimal actual, bool shouldForcePositive)
	{
		return actual - target;
	}

	protected override decimal GetTheInvert(decimal target, decimal actual, decimal basicVariance)
	{
		if (target == 0m && actual == 0m)
		{
			return 1m;
		}
		if (target == 0m)
		{
			return 1m - actual;
		}
		return basicVariance / Math.Abs(target) + 1m;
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
			else if (variance.Settings.DisplayType == VarianceDisplayType.ShowValue && actual.IsInfinity != 0)
			{
				variance.IsInfinity = actual.IsInfinity;
			}
			else if (variance.Settings.DisplayType == VarianceDisplayType.ShowValue && target.IsInfinity != 0)
			{
				variance.IsInfinity = -1 * target.IsInfinity;
			}
			else if (target.CurrentValue == 0m)
			{
				variance.IsInfinity = actual.IsInfinity * -1;
			}
			else
			{
				variance.IsInfinity = actual.IsInfinity;
			}
		}
	}

	protected override decimal CalculateVarianceWhenTargetIsZero(decimal actual)
	{
		return -1m * actual;
	}
}
