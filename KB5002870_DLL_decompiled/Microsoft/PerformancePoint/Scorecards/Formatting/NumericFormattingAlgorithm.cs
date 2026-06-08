using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public class NumericFormattingAlgorithm : NumberFormattingAlgorithm
{
	public override string FormatValue(decimal raw, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		base.FormatValue(raw, properties, currentCulture);
		if (Math.Round(raw * properties.Multiplier, properties.DecimalPlaces, MidpointRounding.AwayFromZero) == 0m && !string.IsNullOrEmpty(properties.ShowZeroAs))
		{
			return properties.ShowZeroAs;
		}
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)currentCulture.NumberFormat.Clone();
		raw *= properties.Multiplier;
		numberFormatInfo.NumberDecimalDigits = properties.DecimalPlaces;
		if (!properties.UseThousandsSeparator)
		{
			numberFormatInfo.NumberGroupSizes = NumberFormattingAlgorithm.NO_GROUP;
		}
		if (properties.NegativeSymbol == FormatNegativeSymbol.Parenthesis)
		{
			numberFormatInfo.NumberNegativePattern = 0;
		}
		else if (numberFormatInfo.NumberNegativePattern == 0)
		{
			numberFormatInfo.NumberNegativePattern = 1;
		}
		return string.Format(numberFormatInfo, "{0}{1:N}{2}", new object[3] { properties.AdditionalTextLeft, raw, properties.AdditionalTextRight });
	}
}
