namespace Microsoft.SharePoint.Translation;

internal enum TermSetItemRecordResult
{
	ErrorBegin,
	TermLabelValidationFailed,
	TermDescriptionValidationFailed,
	TermPropertyValidationFailed,
	TermTooLargeToExport,
	TermStoreSourceLanguageDisabled,
	TermStoreTargetLanguageDisabled,
	TermSetNameValidationFailed,
	TermSetOrphanedOrKeyword,
	TermSetInsufficientPermissions,
	UnexpectedException,
	ErrorEnd,
	WarningBegin,
	TermContentEmpty,
	TermContentUnchanged,
	TermHasNoTranslatableContent,
	TermOrphaned,
	TermInsufficientPermissions,
	TermSetNameEmpty,
	TermSetNameUnchanged,
	WarningEnd,
	SuccessBegin,
	TermInstantiated,
	TermExported,
	TermImported,
	TermSetInstantiated,
	TermSetExported,
	TermSetImported,
	SuccessEnd
}
