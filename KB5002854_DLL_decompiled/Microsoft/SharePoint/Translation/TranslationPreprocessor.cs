using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class TranslationPreprocessor : JobPreprocessor
{
	internal new class State : JobPreprocessor.State
	{
		private List<int> Items { get; set; }

		internal State(TranslationPreprocessor preprocessor)
			: base(preprocessor)
		{
			Items = preprocessor.Items;
		}

		internal void WriteTo(TranslationPreprocessor preprocessor)
		{
			preprocessor.Items = Items;
		}
	}

	private List<int> Items { get; set; }

	internal TranslationPreprocessor(SPList list, List<int> items, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records)
		: base(list, redirectTermSetId, redirectTermId, records)
	{
		Items = items;
		if (base.Records != null)
		{
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Export, WorkItemRecordResult.WorkItemStarted, 0L, string.Empty, string.Empty, TranslationType.Machine));
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Export, BatchRecordResult.BatchBegin));
		}
	}

	internal TranslationPreprocessor(TranslationPreprocessorMemento memento)
		: base(memento)
	{
		memento.State.WriteTo(this);
	}

	internal override PreprocessorMemento GetMemento()
	{
		State state = new State(this);
		return new TranslationPreprocessorMemento(state);
	}

	protected override SyncProcessor InternalProcess()
	{
		if (!base.IsWebInVariationTargetHierarchy)
		{
			ULS.SendTraceTag(1639375u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: Web is not in target hierarchy");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebNotVariationTarget"));
		}
		if (!base.TranslatableList.MachineTranslationEnabled)
		{
			ULS.SendTraceTag(1639376u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: Export for human translation is not allowed");
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
		}
		CheckUserSingleExportPermissions();
		CheckUserSingleImportPermissions();
		if (!base.TranslatableList.TranslatableSite.TranslationServiceAvailable)
		{
			ULS.SendTraceTag(1639377u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: Translation service application needed to translate list is not currently available.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", base.List.Title, base.List.ID, base.Web.ID, base.Site.ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable"));
		}
		if (!base.TranslatableList.TranslatableSite.TranslationServiceSupportsXliff)
		{
			ULS.SendTraceTag(2172353u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: Translation service application is configured to block XLIFF files.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", base.List.Title, base.List.ID, base.Web.ID, base.Site.ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceXlifffDisabled"));
		}
		TranslatableVariantItem translatableVariantItem = null;
		if (Items == null)
		{
			base.FallToAsyncReason = SyncFailureType.ImplicitExportOrTranslation;
			CheckUserMultipleExportPermissions();
			CheckUserMultipleImportPermissions();
		}
		else
		{
			if (Items.Count == 0)
			{
				ULS.SendTraceTag(1639378u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: No items to Process");
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslationImportExportNoItemsToProcess"));
			}
			if (Items.Count > 1)
			{
				base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
				CheckUserMultipleExportPermissions();
				CheckUserMultipleImportPermissions();
			}
			else if (!base.TranslatableList.HasTranslationFields)
			{
				ULS.SendTraceTag(1639379u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPreprocessor.Process: No translatable fields in list. Fall into async.");
				base.FallToAsyncReason = SyncFailureType.NoTranslationFields;
			}
			else if (ShouldFallbackToIndexStateList())
			{
				ULS.SendTraceTag(2099076u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportPreprocessor.Process: Fall back to async to enable indexing on Translation State list.");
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
				return new TranslationSyncProcessor(translatableVariantItem, base.RedirectTermSetId, base.RedirectTermId, base.Records, base.PackageGroupId);
			}
			base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
		}
		RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.TranslatableList, base.Records, base.PackageGroupId);
		redirectSyncProcessor.PrepareForTranslation(Items, base.SiteSourceCulture, base.TargetMachineCulture, base.FallToAsyncReason);
		return redirectSyncProcessor;
	}
}
