using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class ExportPreprocessor : JobPreprocessor
{
	internal new class State : JobPreprocessor.State
	{
		private List<int> Items { get; set; }

		internal State(ExportPreprocessor preprocessor)
			: base(preprocessor)
		{
			Items = preprocessor.Items;
		}

		internal void WriteTo(ExportPreprocessor preprocessor)
		{
			preprocessor.Items = Items;
		}
	}

	private List<int> Items { get; set; }

	internal ExportPreprocessor(SPList list, RecordCollection records, List<int> items = null)
		: base(list, Guid.Empty, Guid.Empty, records)
	{
		Items = items;
		if (base.Records != null)
		{
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Export, WorkItemRecordResult.WorkItemStarted, 0L));
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Export, BatchRecordResult.BatchBegin));
		}
	}

	internal ExportPreprocessor(ExportPreprocessorMemento memento)
		: base(memento)
	{
		memento.State.WriteTo(this);
	}

	internal override PreprocessorMemento GetMemento()
	{
		State state = new State(this);
		return new ExportPreprocessorMemento(state);
	}

	protected override SyncProcessor InternalProcess()
	{
		if (!base.IsWebInVariationTargetHierarchy)
		{
			ULS.SendTraceTag(1638796u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: Web is not in target hierarchy");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebNotVariationTarget"));
		}
		if (!base.TranslatableList.VendorTranslationEnabled)
		{
			ULS.SendTraceTag(1638797u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: Export for human translation is not allowed");
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
		}
		CheckUserSingleExportPermissions();
		TranslatableVariantItem translatableVariantItem = null;
		if (Items == null)
		{
			base.FallToAsyncReason = SyncFailureType.ImplicitExportOrTranslation;
			CheckUserMultipleExportPermissions();
		}
		else
		{
			if (Items.Count == 0)
			{
				ULS.SendTraceTag(1638798u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: No items to Process");
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslationImportExportNoItemsToProcess"));
			}
			if (Items.Count > 1)
			{
				base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
				CheckUserMultipleExportPermissions();
			}
			else if (!base.TranslatableList.HasTranslationFields)
			{
				ULS.SendTraceTag(1638799u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: No translatable fields in list. Fall into async.");
				base.FallToAsyncReason = SyncFailureType.NoTranslationFields;
			}
			else if (ShouldFallbackToIndexStateList())
			{
				ULS.SendTraceTag(2099072u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: Fall back to async to enable indexing on Translation State list.");
				base.FallToAsyncReason = SyncFailureType.NeedToIndexStateFields;
			}
			else
			{
				SPListItem listItemById = GetListItemById(Items[0]);
				translatableVariantItem = GetTranslatableItem(listItemById);
			}
		}
		if (translatableVariantItem != null)
		{
			IList<TranslatableTerm> associatedTranslatableTerms = translatableVariantItem.GetAssociatedTranslatableTerms();
			if (associatedTranslatableTerms == null || associatedTranslatableTerms.Count <= 100)
			{
				return new ExportSyncProcessor(translatableVariantItem, base.Records, base.PackageGroupId);
			}
			base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
		}
		RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.TranslatableList, base.Records, base.PackageGroupId);
		redirectSyncProcessor.PrepareForExport(Items, base.SiteSourceCulture, base.TargetVendorCulture, base.FallToAsyncReason);
		return redirectSyncProcessor;
	}
}
