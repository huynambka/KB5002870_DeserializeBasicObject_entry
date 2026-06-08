using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableTermSet : TranslatableTermSetItem
{
	private bool navigationTermSetInitialized;

	private bool sourceNavigationTermSetInitialized;

	private Dictionary<Guid, TranslatableTerm> cachedTerms;

	private NavigationTermSet navigationTermSet;

	private NavigationTermSet sourceNavigationTermSet;

	private NavigationTermSetLookup navigationTermSetLookup;

	private NavigationTermSetLookup sourceNavigationTermSetLookup;

	private CultureInfo changesLanguage;

	private Dictionary<Guid, List<ChangedTerm>> changes;

	private Dictionary<Guid, List<ChangedTerm>> sourceNavigationChanges;

	internal TermSet TaxonomyTermSet { get; private set; }

	internal AutoCommitTermStore AutoCommitTermStore { get; private set; }

	internal PublishingWeb PublishingWeb { get; private set; }

	internal NavigationTermSet NavigationTermSet
	{
		get
		{
			InitializeNavigationTermSet();
			return navigationTermSet;
		}
	}

	internal NavigationTermSetLookup NavigationTermSetLookup
	{
		get
		{
			InitializeNavigationTermSet();
			return navigationTermSetLookup;
		}
	}

	internal NavigationTermSet SourceNavigationTermSet
	{
		get
		{
			InitializeSourceNavigationTermSet();
			return sourceNavigationTermSet;
		}
	}

	internal NavigationTermSetLookup SourceNavigationTermSetLookup
	{
		get
		{
			InitializeSourceNavigationTermSet();
			return sourceNavigationTermSetLookup;
		}
	}

	internal override TranslatableTermSetItem Parent => null;

	private TranslatableTermSet(TermSet termSet, AutoCommitTermStore termStore, PublishingWeb pubWeb, RecordCollection records)
		: base(termSet, records)
	{
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		TaxonomyTermSet = termSet;
		AutoCommitTermStore = termStore;
		PublishingWeb = pubWeb;
		navigationTermSetInitialized = false;
		sourceNavigationTermSetInitialized = false;
		cachedTerms = new Dictionary<Guid, TranslatableTerm>();
		records?.Add(new TermSetItemRecord(termSet, RecordOperation.Instantiate, TermSetItemRecordResult.TermSetInstantiated));
	}

	internal static bool IsTranslatableTermSet(TermSet termSet)
	{
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		return true;
	}

	internal static TranslatableTermSet GetTranslatableTermSet(TermSet termSet, AutoCommitTermStore termStore = null, PublishingWeb pubWeb = null, RecordCollection records = null)
	{
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		return new TranslatableTermSet(termSet, termStore, pubWeb, records);
	}

	internal XliffFile Export(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableTermSet.Export", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			return ExportCore(translatorType, sourceLanguage, targetLanguage);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private XliffFile ExportCore(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage)
	{
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(sourceLanguage.Name, "sourceLanguage.Name");
		CommonUtilities.ConfirmNotNullOrEmptyString(targetLanguage.Name, "targetLanguage.Name");
		ULS.SendTraceTag(1639236u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Export: Exporting term set.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
		if (!TaxonomyTermSet.TermStore.Languages.Contains(sourceLanguage.LCID))
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermStoreSourceLanguageDisabled));
			}
			ULS.SendTraceTag(1639237u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Export: Term set cannot be exported because term store does not have source language enabled.  (Id: {0}, Name: {1}, Lcid: {2})", TaxonomyTermSet.Id, TaxonomyTermSet.Name, sourceLanguage.LCID);
			return null;
		}
		if (!TaxonomyTermSet.TermStore.Languages.Contains(targetLanguage.LCID))
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermStoreTargetLanguageDisabled));
			}
			ULS.SendTraceTag(2175873u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Export: Term set cannot be exported because term store does not have target language enabled.  (Id: {0}, Name: {1}, Lcid: {2})", TaxonomyTermSet.Id, TaxonomyTermSet.Name, targetLanguage.LCID);
			return null;
		}
		if (TaxonomyTermSet.SharedTermSet.Type != TermSetType.Regular)
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermSetOrphanedOrKeyword));
			}
			ULS.SendTraceTag(1639238u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Export: Term set name cannot be translated for orphaned or keyword termset.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			return null;
		}
		if (!DoesUserHavePermissions(TaxonomyTermSet))
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermSetInsufficientPermissions));
			}
			ULS.SendTraceTag(1946453u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Export: Term set cannot be translated due to lack of edit permissions.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			return null;
		}
		int workingLanguage = TaxonomyTermSet.TermStore.WorkingLanguage;
		try
		{
			TaxonomyTermSet.TermStore.WorkingLanguage = sourceLanguage.LCID;
			XliffSource xliffSource = new XliffSource(TaxonomyTermSet.Name);
			XliffTarget xliffTarget = null;
			if (TaxonomyTermSet.TermStore.Languages.Contains(targetLanguage.LCID) && translatorType != TranslationType.Machine)
			{
				TaxonomyTermSet.TermStore.WorkingLanguage = targetLanguage.LCID;
				xliffTarget = new XliffTarget(TaxonomyTermSet.Name);
				if (xliffSource.Content == xliffTarget.Content)
				{
					xliffTarget = null;
				}
				TaxonomyTermSet.TermStore.WorkingLanguage = sourceLanguage.LCID;
			}
			List<XliffTransUnit> list = new List<XliffTransUnit>(1);
			XliffTransUnit item = new XliffTransUnit("TermSetName", XliffDataType.PlainText, xliffSource, xliffTarget, null);
			list.Add(item);
			XliffHeader headerElement = new XliffTermSetItemHeader(translatorType, Guid.Empty, TaxonomyTermSet.TermStore.Id, TaxonomyTermSet.Id, DateTime.UtcNow.Ticks, null);
			XliffBody bodyElement = new XliffBody(list, new List<XliffBinUnit>());
			XliffFile result = new XliffFile(TaxonomyTermSet.Id, sourceLanguage, targetLanguage, headerElement, bodyElement);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermSetExported));
			}
			ULS.SendTraceTag(1639239u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Export: Term set exported successfully.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			return result;
		}
		finally
		{
			TaxonomyTermSet.TermStore.WorkingLanguage = workingLanguage;
		}
	}

	internal bool Import(XliffFile file)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableTermSet.Import", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			return ImportCore(file);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool ImportCore(XliffFile file)
	{
		EnsureImportPreconditions(file);
		ULS.SendTraceTag(1639240u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Import: Importing term set.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
		if (TaxonomyTermSet.SharedTermSet.Type != TermSetType.Regular)
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetOrphanedOrKeyword));
			}
			ULS.SendTraceTag(1946454u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Import: Term set name cannot be translated for orphaned or keyword termset.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			return false;
		}
		if (!DoesUserHavePermissions(TaxonomyTermSet))
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetInsufficientPermissions));
			}
			ULS.SendTraceTag(1946455u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Import: Term set cannot be translated due to lack of edit permissions.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			return false;
		}
		XliffTransUnit xliffTransUnit = null;
		foreach (XliffTransUnit transUnitElement in file.BodyElement.TransUnitElements)
		{
			if (transUnitElement.Id == "TermSetName")
			{
				xliffTransUnit = transUnitElement;
				break;
			}
		}
		string text = null;
		if (xliffTransUnit != null && xliffTransUnit.TargetElement != null && !string.IsNullOrWhiteSpace(xliffTransUnit.TargetElement.Content))
		{
			text = xliffTransUnit.TargetElement.Content;
			try
			{
				CommonValidator.ValidateName(text, "name");
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1639241u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Import: Translated term set name failed validation.  (Id: {0}, Name: {1}, Exception: {2})", TaxonomyTermSet.Id, TaxonomyTermSet.Name, ex);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetNameValidationFailed, ex));
				}
				return false;
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(1639242u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Import: File does not contain a translation for the term set's name.  Skipping term set.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetNameEmpty));
			}
			return false;
		}
		int lCID = file.TargetLanguage.LCID;
		if (!TaxonomyTermSet.TermStore.Languages.Contains(lCID))
		{
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Export, TermSetItemRecordResult.TermStoreTargetLanguageDisabled));
			}
			ULS.SendTraceTag(2175874u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTermSet.Import: Term set cannot be exported because term store does not have target language enabled.  (Id: {0}, Name: {1}, Lcid: {2})", TaxonomyTermSet.Id, TaxonomyTermSet.Name, lCID);
			return false;
		}
		int workingLanguage = TaxonomyTermSet.TermStore.WorkingLanguage;
		try
		{
			TaxonomyTermSet.TermStore.WorkingLanguage = lCID;
			bool flag = TaxonomyTermSet.Name != text;
			flag |= base.TaxonomyPropertyAccessor.SetTranslationType(file.HeaderElement.TranslatorType);
			DateTime? waterline = base.TaxonomyPropertyAccessor.GetWaterline(file.TargetLanguage);
			bool flag2 = !waterline.HasValue || file.TermSetItemHeader.Waterline > waterline.Value.Ticks;
			if (flag || flag2)
			{
				flag |= base.TaxonomyPropertyAccessor.SetWaterline(file.TargetLanguage, file.TermSetItemHeader.Waterline);
			}
			if (flag)
			{
				TaxonomyTermSet.Name = text;
				ULS.SendTraceTag(1639243u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Import: Term set imported successfully.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetImported));
				}
				if (AutoCommitTermStore != null)
				{
					AutoCommitTermStore.MarkDirty(this);
				}
			}
			else
			{
				ULS.SendTraceTag(1639244u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTermSet.Import: Term set name already contains translated value.  Skipping term set.  (Id: {0}, Name: {1})", TaxonomyTermSet.Id, TaxonomyTermSet.Name);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTermSet, RecordOperation.Import, TermSetItemRecordResult.TermSetNameUnchanged));
				}
			}
			return flag;
		}
		finally
		{
			TaxonomyTermSet.TermStore.WorkingLanguage = workingLanguage;
		}
	}

	internal TranslatableTerm GetTerm(Guid termId, RecordCollection records = null)
	{
		if (base.Records == null)
		{
			base.Records = records;
		}
		if (!TryGetTerm(termId, out var term))
		{
			Term term2 = TaxonomyTermSet.GetTerm(termId);
			term = ((term2 != null) ? TranslatableTerm.GetTranslatableTerm(term2, this, records) : null);
		}
		if (term != null && term.Records == null)
		{
			term.Records = records;
		}
		return term;
	}

	internal bool TryGetTerm(Guid termId, out TranslatableTerm term)
	{
		return cachedTerms.TryGetValue(termId, out term);
	}

	internal void CacheTerm(TranslatableTerm term)
	{
		if (this != term.TermSet)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableTermTermSetNotParent"), "term");
		}
		cachedTerms.Add(term.TaxonomyTerm.Id, term);
	}

	internal ReadOnlyCollection<ChangedTerm> GetTermChanges(CultureInfo targetLanguage, Guid termId)
	{
		InitializeChanges(targetLanguage);
		if (!changes.TryGetValue(termId, out var value))
		{
			value = new List<ChangedTerm>();
		}
		return new ReadOnlyCollection<ChangedTerm>(value);
	}

	internal ReadOnlyCollection<ChangedTerm> GetSourceTermChanges(CultureInfo targetLanguage, Guid termId)
	{
		InitializeChanges(targetLanguage);
		if (!sourceNavigationChanges.TryGetValue(termId, out var value))
		{
			value = new List<ChangedTerm>();
		}
		return new ReadOnlyCollection<ChangedTerm>(value);
	}

	private void EnsureImportPreconditions(XliffFile file)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		if (!file.IsImportable())
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemInvalidImportPackage"), "file");
		}
		if (file.HeaderElement.HeaderType != XliffHeaderType.TermSetItem)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableTermSetItemNonTermSetItemPackage"));
		}
		if (file.TermSetItemHeader.TermStoreId != TaxonomyTermSet.TermStore.Id || file.TermSetItemHeader.TermSetId != TaxonomyTermSet.Id || file.Original != TaxonomyTermSet.Id)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableTermSetWrongOriginal"));
		}
	}

	private static bool DoesUserHavePermissions(TermSet termSet)
	{
		Group obj = termSet.Group;
		TermStore termStore = termSet.TermStore;
		if (termStore.IsElevated || termStore.ElevatedTermSetIds.Contains(termSet.Id))
		{
			return true;
		}
		TaxonomyRights effectiveRights = termStore.GetEffectiveRights(obj.SharedGroup.Acl, obj.Id);
		return Security.DoesUserHavePermissions(TaxonomyRights.EditTermSet, effectiveRights, termStore, obj, termSet);
	}

	private void InitializeNavigationTermSet()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (!navigationTermSetInitialized)
		{
			NavigationTermSetView val = ((PublishingWeb == null) ? new NavigationTermSetView() : new NavigationTermSetView(PublishingWeb.Web, string.Empty));
			navigationTermSet = NavigationTermSet.GetAsResolvedByView(TaxonomyTermSet, val);
			if (navigationTermSet != null)
			{
				navigationTermSetLookup = new NavigationTermSetLookup(navigationTermSet);
			}
			navigationTermSetInitialized = true;
		}
	}

	private void InitializeSourceNavigationTermSet()
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		if (sourceNavigationTermSetInitialized)
		{
			return;
		}
		bool flag = NavigationTermSet == null || PublishingWeb == null || !PublishingWeb.IsInVariationHierarchy || PublishingWeb.IsInVariationSourceHierarchy;
		string text = null;
		if (!flag)
		{
			Dictionary<string, NavigationTermSet> cachedNavigationTermSets = PublishingWeb.GetCachedNavigationTermSets(true, true, false);
			if (cachedNavigationTermSets != null)
			{
				foreach (KeyValuePair<string, NavigationTermSet> item in cachedNavigationTermSets)
				{
					if (item.Value != null && ((NavigationTermSetItem)item.Value).Id == ((NavigationTermSetItem)NavigationTermSet).Id)
					{
						text = item.Key;
					}
				}
			}
			flag = text == null;
		}
		NavigationTermSet value = null;
		if (!flag)
		{
			PublishingWeb val = null;
			CachedVariationSettings val2 = CachedVariationSettings.CreateVariationSettings(PublishingWeb.Web.Site);
			if (val2.SourceLabel != null)
			{
				val = PublishingWeb.GetVariation(val2.SourceLabel);
			}
			if (val != null)
			{
				try
				{
					TaxonomySession taxonomySession = Commands.CreateTaxonomySessionForTranslation(val.Web);
					val.GetEditableNavigationTermSets(true, taxonomySession)?.TryGetValue(text, out value);
				}
				finally
				{
					val.Close();
				}
			}
			flag = value == null;
		}
		sourceNavigationTermSet = value;
		if (sourceNavigationTermSet != null)
		{
			sourceNavigationTermSetLookup = new NavigationTermSetLookup(sourceNavigationTermSet);
		}
		sourceNavigationTermSetInitialized = true;
	}

	private void InitializeChanges(CultureInfo targetLanguage)
	{
		if (changesLanguage == null || changesLanguage != targetLanguage)
		{
			changesLanguage = null;
			changes = null;
			sourceNavigationChanges = null;
			DateTime oldestTranslation = FindOldestTranslationTime(targetLanguage);
			LoadChanges(targetLanguage, oldestTranslation);
		}
	}

	private DateTime FindOldestTranslationTime(CultureInfo targetLanguage)
	{
		DateTime dateTime = DateTime.UtcNow;
		TermCollection allTerms = TaxonomyTermSet.GetAllTerms();
		foreach (Term item in allTerms)
		{
			TranslatableTerm translatableTerm = TranslatableTerm.GetTranslatableTerm(item, this, base.Records);
			DateTime? waterline = translatableTerm.GetWaterline(targetLanguage);
			if (waterline.HasValue && waterline < dateTime)
			{
				dateTime = waterline.Value;
			}
		}
		return dateTime;
	}

	private void LoadChanges(CultureInfo targetLanguage, DateTime oldestTranslation)
	{
		changesLanguage = targetLanguage;
		changes = new Dictionary<Guid, List<ChangedTerm>>();
		sourceNavigationChanges = new Dictionary<Guid, List<ChangedTerm>>();
		ChangedItemCollection termChanges = TaxonomyTermSet.GetChanges(oldestTranslation, ChangedItemType.Term, ChangedOperationType.Edit);
		TrimChanges(targetLanguage, termChanges, changes);
		if (SourceNavigationTermSet != null)
		{
			TermSet taxonomyTermSet = SourceNavigationTermSet.GetTaxonomyTermSet();
			if (taxonomyTermSet != null)
			{
				termChanges = taxonomyTermSet.GetChanges(oldestTranslation, ChangedItemType.Term, ChangedOperationType.Edit);
				TrimChanges(targetLanguage, termChanges, sourceNavigationChanges);
			}
		}
	}

	private void TrimChanges(CultureInfo targetLanguage, ChangedItemCollection termChanges, Dictionary<Guid, List<ChangedTerm>> trimmedChanges)
	{
		foreach (ChangedItem termChange in termChanges)
		{
			if (!(termChange is ChangedTerm changedTerm) || (changedTerm.ChangedLocalCustomProperties != null && changedTerm.ChangedLocalCustomProperties.Contains(TaxonomyPropertyAccessor.BuildWaterlineKey(targetLanguage))) || !TryGetTerm(changedTerm.Id, out var term))
			{
				continue;
			}
			DateTime? waterline = term.GetWaterline(targetLanguage);
			if (waterline.HasValue && !(waterline > changedTerm.ChangedTime))
			{
				if (!trimmedChanges.TryGetValue(term.TaxonomyTerm.Id, out var value))
				{
					value = new List<ChangedTerm>();
				}
				value.Add(changedTerm);
				trimmedChanges[term.TaxonomyTerm.Id] = value;
			}
		}
	}
}
