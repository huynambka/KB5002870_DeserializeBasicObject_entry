using System;

namespace Microsoft.PerformancePoint.Scorecards;

public abstract class AbstractVarianceAlgorithm
{
	private decimal ComputeVarianceHelper(TargetValue targetValue, GridVarianceSettings settings)
	{
		return settings.VarianceType switch
		{
			VarianceType.VarianceToTarget => CalculateVarianceFromTarget(targetValue, settings.DisplayType), 
			VarianceType.VarianceToBestTarget => CalculateVarianceFromBestThreshold(targetValue, settings.DisplayType, settings.VarianceType), 
			_ => 0m, 
		};
	}

	public Variance ComputeVariance(TargetValue targetValue, GridVarianceSettings settings)
	{
		Variance variance = new Variance();
		variance.Settings = settings;
		Banding banding = targetValue.BaseTarget.Banding;
		if (banding != null && banding.Type == BandType.StatedScore && settings.VarianceType == VarianceType.VarianceToBestTarget)
		{
			variance.IsNull = true;
		}
		if (targetValue == null || targetValue.RelatedActual == null)
		{
			variance.IsNull = true;
			return variance;
		}
		if (targetValue.IsNull || targetValue.RelatedActual.IsNull)
		{
			variance.IsNull = true;
		}
		if (targetValue.IsInError || targetValue.RelatedActual.IsInError)
		{
			variance.IsError = true;
			variance.IsNull = false;
			return variance;
		}
		CalculateInfinityVariance(targetValue.RelatedActual, targetValue, variance);
		if (variance.IsNaN || variance.IsInfinity != 0 || variance.IsNull)
		{
			return variance;
		}
		try
		{
			variance.Value = ComputeVarianceHelper(targetValue, settings);
		}
		catch (ArithmeticException)
		{
			variance.IsError = true;
		}
		return variance;
	}

	protected static int SignOfInfinity(int infinity)
	{
		if (infinity > 0)
		{
			return 1;
		}
		if (infinity < 0)
		{
			return -1;
		}
		return 0;
	}

	protected abstract decimal CalculateBasicVarianceFromTarget(decimal target, decimal actual, bool shouldForcePositive);

	protected abstract decimal GetBandingThreshold(TargetValue targetValue, out bool shouldForcePositive);

	protected abstract decimal GetTheInvert(decimal target, decimal actual, decimal variance);

	protected virtual decimal CalculateVarianceFromTarget(TargetValue targetValue, VarianceDisplayType varianceType)
	{
		decimal currentValue = targetValue.RelatedActual.CurrentValue;
		decimal currentValue2 = targetValue.CurrentValue;
		decimal num = 0m;
		num = CalculateBasicVarianceFromTarget(currentValue2, currentValue, shouldForcePositive: false);
		switch (varianceType)
		{
		case VarianceDisplayType.ShowValue:
			return num;
		case VarianceDisplayType.ShowPercent:
			if (currentValue2 == 0m && currentValue == 0m)
			{
				return 0m;
			}
			if (!(currentValue2 != 0m))
			{
				return CalculateVarianceWhenTargetIsZero(currentValue);
			}
			return num / Math.Abs(currentValue2);
		default:
			return GetTheInvert(currentValue2, currentValue, num);
		}
	}

	protected abstract decimal CalculateVarianceWhenTargetIsZero(decimal actual);

	protected abstract void CalculateInfinityVariance(KpiMeasureValue actual, KpiMeasureValue target, Variance variance);

	protected virtual decimal CalculateVarianceFromBestThreshold(TargetValue targetValue, VarianceDisplayType displayType, VarianceType varianceType)
	{
		bool shouldForcePositive = false;
		BandType type = targetValue.BaseTarget.Banding.Type;
		decimal currentValue = targetValue.RelatedActual.CurrentValue;
		decimal bandingThreshold = GetBandingThreshold(targetValue, out shouldForcePositive);
		if (bandingThreshold == decimal.MinValue && (type == BandType.Actual || type == BandType.Normalized))
		{
			return 0m;
		}
		decimal num = ((type == BandType.Actual) ? bandingThreshold : (targetValue.CurrentValue * bandingThreshold));
		decimal num2 = CalculateBasicVarianceFromTarget(num, currentValue, shouldForcePositive);
		switch (displayType)
		{
		case VarianceDisplayType.ShowPercent:
			if (num == 0m && currentValue == 0m)
			{
				return 0m;
			}
			if (!(num != 0m))
			{
				return 1m / currentValue;
			}
			return num2 / Math.Abs(num);
		case VarianceDisplayType.ShowInvertedPercent:
			return GetTheInvert(num, currentValue, num2);
		default:
			return num2;
		}
	}
}
