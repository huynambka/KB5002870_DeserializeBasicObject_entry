namespace Microsoft.Office.Project.Conversion;

public enum TextConversionStatus
{
	Success,
	NaN,
	LossOfPrecision,
	WorkOutOfRange,
	DateOutOfRange,
	DurationOutOfRange,
	MissingRateSeparator,
	LCIDNotSupported,
	MissingInput,
	ParseFailure,
	InvalidFormatType,
	InvalidConversionType,
	DayOfWeekMismatch,
	PercentageOutOfRange
}
