namespace Microsoft.SharePoint.Publishing.Internal;

public enum SpellerStatus
{
	NoErrors,
	UnknownInputWord,
	ReturningChangeAlways,
	ReturningChangeOnce,
	InvalidHyphenation,
	ErrorCapitalization,
	WordConsideredAbbreviation,
	HyphChangesSpelling,
	NoMoreSuggestions,
	MoreInfoThanBufferCouldHold,
	NoSentenceStartCap,
	RepeatWord,
	ExtraSpaces,
	MissingSpace,
	InitialNumeral,
	NoErrorsUDHit,
	ReturningAutoReplace,
	ErrorAccent
}
