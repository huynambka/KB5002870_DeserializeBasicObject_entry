namespace Microsoft.SharePoint.Translation;

internal enum ListItemRecordResult
{
	ErrorBegin,
	FileIRMed,
	FileLocked,
	InsufficientPermissions,
	ItemBinarySaveFailed,
	ItemCheckedOut,
	ItemMachineTranslationFailed,
	ItemNotInVariationTarget,
	ItemTooLargeToExport,
	ItemTooLargeForTranslationService,
	ItemUpdateFailed,
	ListMachineTranslationDisabled,
	ListVendorTranslationDisabled,
	ListUntranslatable,
	UnexpectedException,
	ErrorEnd,
	WarningBegin,
	ItemAllContentUnchanged,
	ItemBinaryContentUnchanged,
	ItemFieldContentUnchanged,
	ItemHasNoTranslatableContent,
	ItemContentTooLargeToImport,
	WarningEnd,
	SuccessBegin,
	VariantItemInstantiated,
	VariantItemExported,
	VariantItemImported,
	SuccessEnd
}
