using System.Globalization;

namespace Microsoft.SharePoint.Translation;

internal abstract class RecordVisitor
{
	internal virtual void Visit(Record record)
	{
	}

	internal virtual void Visit(ListItemRecord record)
	{
	}

	internal virtual void Visit(TermSetItemRecord record)
	{
	}

	internal virtual void Visit(WorkItemRecord record)
	{
	}

	internal virtual void Visit(BatchRecord record)
	{
	}

	protected static string ConvertToLogString(ListItemRecord record, CultureInfo culture = null)
	{
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		string text = string.Empty;
		switch (record.ListItemResult)
		{
		case ListItemRecordResult.FileIRMed:
			text = "TranslationExportImportFileIRMed";
			break;
		case ListItemRecordResult.FileLocked:
			text = "TranslationExportImportFileLocked";
			break;
		case ListItemRecordResult.InsufficientPermissions:
			text = "TranslationExportImportInsufficientPermissions";
			break;
		case ListItemRecordResult.ItemBinarySaveFailed:
			if (record.Operation == RecordOperation.Export)
			{
				text = "TranslationMachineExportBinUnitFailed";
			}
			else if (record.Operation == RecordOperation.Import)
			{
				text = "TranslationMachineImportBinUnitFailed";
			}
			break;
		case ListItemRecordResult.ItemCheckedOut:
			text = "TranslationExportImportItemCheckedOut";
			break;
		case ListItemRecordResult.ItemMachineTranslationFailed:
			return TranslationResources.GetFormattedStringCore("TranslationMachineImportTranslationFailed", culture, record.Exception.Message, record.ServerRelativeUrl);
		case ListItemRecordResult.ItemNotInVariationTarget:
			text = "TranslationExportImportItemNotInVariationTarget";
			break;
		case ListItemRecordResult.ItemUpdateFailed:
			if (record.Operation == RecordOperation.Export)
			{
				text = "TranslationExportItemUpdateFailed";
			}
			else if (record.Operation == RecordOperation.Import)
			{
				text = "TranslationImportItemUpdateFailed";
			}
			break;
		case ListItemRecordResult.ListMachineTranslationDisabled:
			text = "TranslationExportImportListMachineTranslationDisabled";
			break;
		case ListItemRecordResult.ListVendorTranslationDisabled:
			text = "TranslationExportImportListMachineTranslationDisabled";
			break;
		case ListItemRecordResult.ListUntranslatable:
			text = "TranslationExportImportListUntranslatable";
			break;
		case ListItemRecordResult.UnexpectedException:
			if (record.Operation == RecordOperation.Export)
			{
				return TranslationResources.GetFormattedStringCore("TranslationExportUnexpectedException", culture, record.ServerRelativeUrl, (record.Exception != null) ? record.Exception.Message : string.Empty);
			}
			if (record.Operation == RecordOperation.Import)
			{
				return TranslationResources.GetFormattedStringCore("TranslationImportUnexpectedException", culture, record.ServerRelativeUrl, (record.Exception != null) ? record.Exception.Message : string.Empty);
			}
			break;
		case ListItemRecordResult.ItemAllContentUnchanged:
			text = "TranslationImportItemAllContentUnchanged";
			break;
		case ListItemRecordResult.ItemBinaryContentUnchanged:
			text = "TranslationImportItemBinaryContentUnchanged";
			break;
		case ListItemRecordResult.ItemFieldContentUnchanged:
			text = "TranslationImportItemFieldContentUnchanged";
			break;
		case ListItemRecordResult.ItemHasNoTranslatableContent:
			text = "TranslationExportItemHasNoTranslatableContent";
			break;
		case ListItemRecordResult.ItemTooLargeToExport:
			text = "TranslationExportSkippedItemTooLarge";
			break;
		case ListItemRecordResult.ItemTooLargeForTranslationService:
			text = "TranslationExportSkippedItemTooLargeForTSA";
			break;
		case ListItemRecordResult.VariantItemExported:
			text = "TranslationExportVariantItemExported";
			break;
		case ListItemRecordResult.VariantItemImported:
			text = "TranslationImportVariantItemImported";
			break;
		case ListItemRecordResult.ItemContentTooLargeToImport:
			return TranslationResources.GetFormattedStringCore("TranslationImportContentTooLargeForTextField", culture, (record.Exception != null) ? record.Exception.Message : string.Empty);
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return TranslationResources.GetFormattedStringCore(text, culture, record.ServerRelativeUrl);
	}

	protected static string ConvertToLogString(TermSetItemRecord record, CultureInfo culture = null)
	{
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		string text = string.Empty;
		switch (record.TermSetItemResult)
		{
		case TermSetItemRecordResult.TermLabelValidationFailed:
			text = "TranslationImportTermLabelValidationFailed";
			return TranslationResources.GetFormattedStringCore(text, culture, record.TermName, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
		case TermSetItemRecordResult.TermDescriptionValidationFailed:
			text = "TranslationImportTermDescriptionValidationFailed";
			return TranslationResources.GetFormattedStringCore(text, culture, record.TermName, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
		case TermSetItemRecordResult.TermPropertyValidationFailed:
			text = "TranslationImportTermPropertyValidationFailed";
			return TranslationResources.GetFormattedStringCore(text, culture, record.TermName, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
		case TermSetItemRecordResult.TermTooLargeToExport:
			text = "TranslationExportTermTooLarge";
			break;
		case TermSetItemRecordResult.TermStoreSourceLanguageDisabled:
			text = ((!record.IsTerm) ? "TranslationExportTermSetTermStoreSourceLanguageDisabled" : "TranslationExportTermTermStoreSourceLanguageDisabled");
			break;
		case TermSetItemRecordResult.TermStoreTargetLanguageDisabled:
			text = ((!record.IsTerm) ? "TranslationExportImportTermSetTermStoreTargetLanguageDisabled" : "TranslationExportImportTermTermStoreTargetLanguageDisabled");
			break;
		case TermSetItemRecordResult.TermSetNameValidationFailed:
			text = "TranslationImportTermSetNameValidationFailed";
			return TranslationResources.GetFormattedStringCore(text, culture, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
		case TermSetItemRecordResult.TermSetOrphanedOrKeyword:
			text = "TranslationExportTermSetOrphanedOrKeyword";
			break;
		case TermSetItemRecordResult.TermSetInsufficientPermissions:
			text = "TranslationExportImportTermSetInsufficientPermissions";
			break;
		case TermSetItemRecordResult.UnexpectedException:
			if (record.Operation == RecordOperation.Export)
			{
				if (record.IsTerm)
				{
					return TranslationResources.GetFormattedStringCore("TranslationExportTermUnexpectedException", culture, record.TermName, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
				}
				return TranslationResources.GetFormattedStringCore("TranslationExportTermSetUnexpectedException", culture, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
			}
			if (record.Operation == RecordOperation.Import)
			{
				if (record.IsTerm)
				{
					return TranslationResources.GetFormattedStringCore("TranslationImportTermUnexpectedException", culture, record.TermName, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
				}
				return TranslationResources.GetFormattedStringCore("TranslationImportTermSetUnexpectedException", culture, record.TermSetName, (record.Exception != null) ? record.Exception.Message : string.Empty);
			}
			break;
		case TermSetItemRecordResult.TermContentEmpty:
			text = "TranslationImportTermContentEmpty";
			break;
		case TermSetItemRecordResult.TermContentUnchanged:
			text = "TranslationImportTermContentUnchanged";
			break;
		case TermSetItemRecordResult.TermHasNoTranslatableContent:
			text = "TranslationExportTermHasNoTranslatableContent";
			break;
		case TermSetItemRecordResult.TermOrphaned:
			text = "TranslationExportImportTermOrphaned";
			break;
		case TermSetItemRecordResult.TermInsufficientPermissions:
			text = "TranslationExportImportTermInsufficientPermissions";
			break;
		case TermSetItemRecordResult.TermSetNameEmpty:
			text = "TranslationImportTermSetNameEmpty";
			break;
		case TermSetItemRecordResult.TermSetNameUnchanged:
			text = "TranslationImportTermSetNameUnchanged";
			break;
		case TermSetItemRecordResult.TermExported:
			text = "TranslationExportTermExported";
			break;
		case TermSetItemRecordResult.TermImported:
			text = "TranslationImportTermImported";
			break;
		case TermSetItemRecordResult.TermSetExported:
			text = "TranslationExportTermSetExported";
			break;
		case TermSetItemRecordResult.TermSetImported:
			text = "TranslationImportTermSetImported";
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (record.IsTerm)
		{
			return TranslationResources.GetFormattedStringCore(text, culture, record.TermName, record.TermSetName);
		}
		return TranslationResources.GetFormattedStringCore(text, culture, record.TermSetName);
	}
}
