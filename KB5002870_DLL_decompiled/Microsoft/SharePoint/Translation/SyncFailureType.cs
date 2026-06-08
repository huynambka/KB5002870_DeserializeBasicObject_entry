namespace Microsoft.SharePoint.Translation;

internal enum SyncFailureType
{
	None,
	NoTranslationFields,
	MTQueueFull,
	XliffUnfocusedItem,
	ImplicitExportOrTranslation,
	MultipleItemToProcess,
	Timeout,
	PackageTooLarge,
	NeedToIndexStateFields
}
