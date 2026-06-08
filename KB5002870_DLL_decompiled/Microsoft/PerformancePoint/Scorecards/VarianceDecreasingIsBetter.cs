using System;

namespace Microsoft.PerformancePoint.Scorecards;

public class VarianceDecreasingIsBetter : AbstractVarianceAlgorithm
{
	protected override decimal GetBandingThreshold(TargetValue targetValue, out bool shouldForcePositive)
	{
		shouldForcePositive = false;
		return (decimal)targetValue.BaseTarget.Banding.CustomBoundary[0];
	}

	protected override decimal CalculateBasicVarianceFromTarget(decimal target, decimal actual, bool shouldForcePositive)
	{
		return target - actual;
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
		return 1m - basicVariance / Math.Abs(target);
	}

	protected override void CalculateInfinityVariance(KpiMeasureValue actual, KpiMeasureValue target, Variance variance)
	{
		if (target.IsInfinity == 0 && actual.IsInfinity == 0)
		{
			return;
		}
		if (target.IsInfinity != 0 && actual.IsInfinity != 0)
		{
			variance.IsNaN = true;
			return;
		}
		if (target.IsInfinity != 0 && variance.Settings.DisplayType != VarianceDisplayType.ShowValue)
		{
			variance.IsNaN = true;
			return;
		}
		if (variance.Settings.DisplayType == VarianceDisplayType.ShowValue && actual.IsInfinity != 0)
		{
			variance.IsInfinity = -1 * actual.IsInfinity;
			return;
		}
		if (variance.Settings.DisplayType == VarianceDisplayType.ShowValue && target.IsInfinity != 0)
		{
			variance.IsInfinity = target.IsInfinity;
			return;
		}
		if (target.CurrentValue == 0m)
		{
			variance.IsInfinity = actual.IsInfinity;
		}
		else
		{
			variance.IsInfinity = actual.IsInfinity;
		}
		if (variance.Settings.DisplayType == VarianceDisplayType.ShowPercent)
		{
			variance.IsInfinity = -1 * actual.IsInfinity;
		}
	}

	protected override decimal CalculateVarianceWhenTargetIsZero(decimal actual)
	{
		return actual;
	}
}
