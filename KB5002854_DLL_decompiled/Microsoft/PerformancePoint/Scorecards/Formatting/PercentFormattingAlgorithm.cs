using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public class PercentFormattingAlgorithm : NumberFormattingAlgorithm
{
	public override string FormatValue(decimal raw, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		base.FormatValue(raw, properties, currentCulture);
		if (Math.Round(raw * properties.Multiplier * 100m, properties.DecimalPlaces, MidpointRounding.AwayFromZero) == 0m && !string.IsNullOrEmpty(properties.ShowZeroAs))
		{
			return properties.ShowZeroAs;
		}
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)currentCulture.NumberFormat.Clone();
		if (string.Equals(currentCulture.TwoLetterISOLanguageName, "en", StringComparison.Ordinal))
		{
			numberFormatInfo.PercentPositivePattern = 1;
			numberFormatInfo.PercentNegativePattern = 1;
		}
		string text = properties.AdditionalTextLeft;
		string text2 = properties.AdditionalTextRight;
		raw *= properties.Multiplier;
		numberFormatInfo.PercentDecimalDigits = properties.DecimalPlaces;
		if (!properties.UseThousandsSeparator)
		{
			numberFormatInfo.PercentGroupSizes = NumberFormattingAlgorithm.NO_GROUP;
		}
		if (properties.NegativeSymbol == FormatNegativeSymbol.Parenthesis && raw < 0m)
		{
			raw = Math.Abs(raw);
			text += "(";
			text2 = ")" + text2;
		}
		return string.Format(numberFormatInfo, "{0}{1:P}{2}", new object[3] { text, raw, text2 });
	}
}
