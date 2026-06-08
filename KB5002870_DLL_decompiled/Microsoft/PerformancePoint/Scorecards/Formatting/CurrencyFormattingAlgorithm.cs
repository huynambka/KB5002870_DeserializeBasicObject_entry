using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public class CurrencyFormattingAlgorithm : NumberFormattingAlgorithm
{
	public override string FormatValue(decimal raw, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		base.FormatValue(raw, properties, currentCulture);
		if (Math.Round(raw * properties.Multiplier, properties.DecimalPlaces, MidpointRounding.AwayFromZero) == 0m && !string.IsNullOrEmpty(properties.ShowZeroAs))
		{
			return properties.ShowZeroAs;
		}
		raw *= properties.Multiplier;
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)currentCulture.NumberFormat.Clone();
		numberFormatInfo.CurrencySymbol = (string.IsNullOrEmpty(properties.CurrencySymbol) ? numberFormatInfo.CurrencySymbol : properties.CurrencySymbol);
		numberFormatInfo.CurrencyDecimalDigits = properties.DecimalPlaces;
		numberFormatInfo.CurrencyNegativePattern = GetCurrencyNegPattern(numberFormatInfo, properties);
		if (!properties.UseThousandsSeparator)
		{
			numberFormatInfo.CurrencyGroupSizes = NumberFormattingAlgorithm.NO_GROUP;
		}
		return string.Format(numberFormatInfo, "{0}{1:C}{2}", new object[3] { properties.AdditionalTextLeft, raw, properties.AdditionalTextRight });
	}

	private int GetCurrencyNegPattern(NumberFormatInfo nfi, KpiNumberFormatProperties properties)
	{
		return properties.NegativeSymbol switch
		{
			FormatNegativeSymbol.Parenthesis => nfi.CurrencyPositivePattern switch
			{
				0 => 0, 
				1 => 4, 
				2 => 14, 
				3 => 15, 
				_ => 0, 
			}, 
			FormatNegativeSymbol.NegativeSign => nfi.CurrencyNegativePattern switch
			{
				0 => 1, 
				4 => 5, 
				14 => 9, 
				15 => 8, 
				_ => nfi.CurrencyNegativePattern, 
			}, 
			_ => throw new NotImplementedException(), 
		};
	}
}
