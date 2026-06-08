using AngleSharp.Attributes;

namespace AngleSharp.Dom.Html;

[DomName("ValidityState")]
public interface IValidityState
{
	[DomName("valueMissing")]
	bool IsValueMissing { get; }

	[DomName("typeMismatch")]
	bool IsTypeMismatch { get; }

	[DomName("patternMismatch")]
	bool IsPatternMismatch { get; }

	[DomName("tooLong")]
	bool IsTooLong { get; }

	[DomName("tooShort")]
	bool IsTooShort { get; }

	[DomName("badInput")]
	bool IsBadInput { get; }

	[DomName("rangeUnderflow")]
	bool IsRangeUnderflow { get; }

	[DomName("rangeOverflow")]
	bool IsRangeOverflow { get; }

	[DomName("stepMismatch")]
	bool IsStepMismatch { get; }

	[DomName("customError")]
	bool IsCustomError { get; }

	[DomName("valid")]
	bool IsValid { get; }
}
