namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public interface INumericFormatProperties
{
	FormatType FormatType { get; set; }

	string CurrencySymbol { get; set; }

	int DecimalPlaces { get; set; }

	FormatNegativeSymbol NegativeSymbol { get; set; }

	string ShowZeroAs { get; set; }

	bool UseThousandsSeparator { get; set; }

	string AdditionalTextLeft { get; set; }

	string AdditionalTextRight { get; set; }

	bool CanIncreaseDecimalPlace { get; }

	bool CanDecreaseDecimalPlace { get; }

	void IncreaseDecimalPlace();

	void DecreaseDecimalPlace();
}
