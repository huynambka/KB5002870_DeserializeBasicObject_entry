using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public abstract class NumberFormattingAlgorithm
{
	internal static readonly int[] NO_GROUP;

	public virtual string FormatValue(decimal raw, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		if (properties == null)
		{
			throw new ArgumentNullException(Helper.GetString("ArgumentNullException_Properties", Helper.GetCurrentUICulture()));
		}
		if (currentCulture == null)
		{
			throw new ArgumentNullException(Helper.GetString("ArgumentNullException_CurrentCulture", Helper.GetCurrentUICulture()));
		}
		if (currentCulture.NumberFormat == null)
		{
			throw new ArgumentException(Helper.GetString("ArgumentNullException_CurrentCulture", Helper.GetCurrentUICulture()));
		}
		if (properties.DecimalPlaces < 0)
		{
			throw new ArgumentOutOfRangeException(Helper.GetString("ArgumentOutOfRangeException_DecimalPlaces", Helper.GetCurrentUICulture()));
		}
		if (properties.DecimalPlaces > 28)
		{
			throw new ArgumentOutOfRangeException(Helper.GetString("ArgumentOutOfRangeException_DecimalPlaces", Helper.GetCurrentUICulture()));
		}
		return string.Empty;
	}

	public static decimal GetOverrideValue(decimal raw, KpiNumberFormatProperties properties)
	{
		decimal num = raw;
		if (properties == null || properties.FormatType == FormatType.Default)
		{
			return num;
		}
		try
		{
			num = raw * properties.Multiplier;
			if (properties.FormatType == FormatType.Percentage)
			{
				num *= 100m;
			}
			return Math.Round(num, properties.DecimalPlaces, MidpointRounding.AwayFromZero);
		}
		catch (ArithmeticException)
		{
			return num;
		}
	}

	static NumberFormattingAlgorithm()
	{
		int[] nO_GROUP = new int[1];
		NO_GROUP = nO_GROUP;
	}
}
