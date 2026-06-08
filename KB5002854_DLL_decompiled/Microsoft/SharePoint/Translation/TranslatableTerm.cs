using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableTerm : TranslatableTermSetItem
{
	private delegate bool IsPropertyId(string id);

	[DataContract(Name = "LM")]
	private class LabelMap
	{
		[DataContract(Name = "STP")]
		private struct SourceTargetPair
		{
			[DataMember(Name = "S")]
			private int sourceLcid;

			[DataMember(Name = "T")]
			private int targetLcid;

			internal int SourceLcid => sourceLcid;

			internal int TargetLcid => targetLcid;

			internal SourceTargetPair(int sourceLcid, int targetLcid)
			{
				this.sourceLcid = sourceLcid;
				this.targetLcid = targetLcid;
			}
		}

		private const int FirstLabelId = 0;

		private const int InvalidLabelId = -1;

		[DataMember(Name = "IL")]
		private Dictionary<int, string> IdLabelTable { get; set; }

		[DataMember(Name = "STM")]
		private Dictionary<SourceTargetPair, Dictionary<int, int>> SourceTargetMapTable { get; set; }

		private SourceTargetPair SourceTarget { get; set; }

		private LabelMap(int sourceLcid, int targetLcid)
		{
			IdLabelTable = new Dictionary<int, string>();
			SourceTargetMapTable = new Dictionary<SourceTargetPair, Dictionary<int, int>>();
			SourceTarget = new SourceTargetPair(sourceLcid, targetLcid);
		}

		private static LabelMap GetLabelMap(string json, int sourceLcid, int targetLcid)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return new LabelMap(sourceLcid, targetLcid);
			}
			LabelMap labelMap;
			using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(LabelMap));
				try
				{
					labelMap = (LabelMap)dataContractJsonSerializer.ReadObject(stream);
					if (labelMap.IdLabelTable == null)
					{
						labelMap.IdLabelTable = new Dictionary<int, string>();
					}
					if (labelMap.SourceTargetMapTable == null)
					{
						labelMap.SourceTargetMapTable = new Dictionary<SourceTargetPair, Dictionary<int, int>>();
					}
					labelMap.SourceTarget = new SourceTargetPair(sourceLcid, targetLcid);
				}
				catch (SerializationException)
				{
					ULS.SendTraceTag(1900867u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.LabelMap.GetLabelMap: Failed to parse label map.  Discarding.");
					labelMap = new LabelMap(sourceLcid, targetLcid);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1900868u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.LabelMap.GetLabelMap: Failed to parse label map.  Discarding.");
					labelMap = new LabelMap(sourceLcid, targetLcid);
				}
			}
			labelMap.PurgeOrphanedLabels();
			return labelMap;
		}

		internal static LabelMap GetLabelMap(TaxonomyPropertyAccessor accessor, int sourceLcid, int targetLcid)
		{
			CommonUtilities.ConfirmNotNull((object)accessor, "accessor");
			return GetLabelMap(accessor.GetString("_Sys_Trns_LabelMap"), sourceLcid, targetLcid);
		}

		internal static bool SetLabelMap(TaxonomyPropertyAccessor accessor, LabelMap labelMap)
		{
			CommonUtilities.ConfirmNotNull((object)accessor, "accessor");
			if (labelMap == null || labelMap.IsEmpty())
			{
				return accessor.SetString("_Sys_Trns_LabelMap", null);
			}
			string value = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(LabelMap));
				dataContractJsonSerializer.WriteObject(memoryStream, labelMap);
				value = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			try
			{
				CommonValidator.ValidatePropertyValue(value, "value");
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1900869u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.LabelMap.SetLabelMap: Label map too large.  Not committing.  (Exception: {0})", ex);
				return false;
			}
			return accessor.SetString("_Sys_Trns_LabelMap", value);
		}

		private bool IsEmpty()
		{
			PurgeOrphanedLabels();
			return IdLabelTable.Count == 0;
		}

		private bool PurgeOrphanedLabels()
		{
			bool result = false;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (KeyValuePair<int, string> item in IdLabelTable)
			{
				if (!IsLabelOrphaned(item.Key))
				{
					dictionary.Add(item.Key, item.Value);
				}
				else
				{
					result = true;
				}
			}
			IdLabelTable = dictionary;
			return result;
		}

		private bool IsLabelOrphaned(int id)
		{
			if (id < 0)
			{
				return true;
			}
			foreach (Dictionary<int, int> value in SourceTargetMapTable.Values)
			{
				foreach (KeyValuePair<int, int> item in value)
				{
					if (item.Key == id || item.Value == id)
					{
						return false;
					}
				}
			}
			return true;
		}

		internal bool PurgeInvalidLcids(IEnumerable<int> validLcids)
		{
			bool result = false;
			SortedSet<int> sortedSet = new SortedSet<int>(validLcids);
			Dictionary<SourceTargetPair, Dictionary<int, int>> dictionary = new Dictionary<SourceTargetPair, Dictionary<int, int>>();
			foreach (KeyValuePair<SourceTargetPair, Dictionary<int, int>> item in SourceTargetMapTable)
			{
				if (sortedSet.Contains(item.Key.SourceLcid) && sortedSet.Contains(item.Key.TargetLcid))
				{
					dictionary.Add(item.Key, item.Value);
				}
				else
				{
					result = true;
				}
			}
			SourceTargetMapTable = dictionary;
			if (!PurgeOrphanedLabels())
			{
				return result;
			}
			return true;
		}

		internal bool TryGetLabelFromId(int id, out string label)
		{
			return IdLabelTable.TryGetValue(id, out label);
		}

		internal bool TryGetIdFromLabel(int lcid, string label, out int id)
		{
			EnsureValidLcid(lcid);
			id = -1;
			if (!SourceTargetMapTable.TryGetValue(SourceTarget, out var value))
			{
				return false;
			}
			foreach (KeyValuePair<int, int> item in value)
			{
				int num = ((SourceTarget.SourceLcid == lcid) ? item.Key : item.Value);
				if (IdLabelTable.TryGetValue(num, out var value2) && value2 == label)
				{
					id = num;
					return true;
				}
			}
			return false;
		}

		private void EnsureValidLcid(int lcid)
		{
			if (SourceTarget.SourceLcid != lcid && SourceTarget.TargetLcid != lcid)
			{
				throw new InvalidOperationException();
			}
		}

		internal bool TryGetMappedId(int lcid, int id, out int mappedId)
		{
			EnsureValidLcid(lcid);
			mappedId = -1;
			if (!SourceTargetMapTable.TryGetValue(SourceTarget, out var value))
			{
				return false;
			}
			if (SourceTarget.SourceLcid == lcid)
			{
				return value.TryGetValue(id, out mappedId);
			}
			foreach (KeyValuePair<int, int> item in value)
			{
				if (item.Value == id)
				{
					mappedId = item.Key;
					return true;
				}
			}
			return false;
		}

		internal bool TryGetMappedLabel(int lcid, string label, out string mappedLabel)
		{
			EnsureValidLcid(lcid);
			mappedLabel = string.Empty;
			if (!TryGetIdFromLabel(lcid, label, out var id))
			{
				return false;
			}
			if (!TryGetMappedId(lcid, id, out var mappedId))
			{
				return false;
			}
			return TryGetLabelFromId(mappedId, out mappedLabel);
		}

		internal Dictionary<int, string> GetAllLabels(int lcid)
		{
			EnsureValidLcid(lcid);
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			if (!SourceTargetMapTable.TryGetValue(SourceTarget, out var value))
			{
				return dictionary;
			}
			foreach (KeyValuePair<int, int> item in value)
			{
				int key = ((SourceTarget.SourceLcid == lcid) ? item.Key : item.Value);
				if (IdLabelTable.TryGetValue(key, out var value2))
				{
					dictionary.Add(key, value2);
				}
			}
			return dictionary;
		}

		internal bool MapLabels(int sourceId, int targetId)
		{
			if (!TryGetLabelFromId(sourceId, out var label) || !TryGetLabelFromId(targetId, out label))
			{
				throw new InvalidOperationException();
			}
			if (!SourceTargetMapTable.TryGetValue(SourceTarget, out var value))
			{
				value = new Dictionary<int, int>();
				SourceTargetMapTable.Add(SourceTarget, value);
			}
			if (!TryGetMappedId(SourceTarget.SourceLcid, sourceId, out var mappedId) || mappedId != targetId)
			{
				value[sourceId] = targetId;
				return true;
			}
			return false;
		}

		internal bool MapLabels(string sourceLabel, string targetLabel)
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(sourceLabel, "sourceLabel");
			CommonUtilities.ConfirmNotNullOrEmptyString(targetLabel, "targetLabel");
			bool result = false;
			if (!TryReverseLookupId(sourceLabel, out var id))
			{
				id = AddLabel(sourceLabel);
				result = true;
			}
			if (!TryReverseLookupId(targetLabel, out var id2))
			{
				id2 = AddLabel(targetLabel);
				result = true;
			}
			if (!MapLabels(id, id2))
			{
				return result;
			}
			return true;
		}

		internal bool RemoveMapping(int lcid, int id)
		{
			EnsureValidLcid(lcid);
			if (!SourceTargetMapTable.TryGetValue(SourceTarget, out var value))
			{
				return false;
			}
			if (!TryGetMappedId(lcid, id, out var mappedId))
			{
				return false;
			}
			return value.Remove((SourceTarget.SourceLcid == lcid) ? id : mappedId);
		}

		private bool TryReverseLookupId(string label, out int id)
		{
			id = -1;
			foreach (KeyValuePair<int, string> item in IdLabelTable)
			{
				if (item.Value == label)
				{
					id = item.Key;
					return true;
				}
			}
			return false;
		}

		private int AddLabel(string label)
		{
			int num = 0;
			checked
			{
				string label2;
				while (TryGetLabelFromId(num++, out label2))
				{
				}
				IdLabelTable[--num] = label;
				return num;
			}
		}
	}

	private bool navigationTermInitialized;

	private bool parentInitialized;

	private NavigationTerm navigationTerm;

	private TranslatableTermSetItem parent;

	internal Term TaxonomyTerm { get; private set; }

	internal TranslatableTermSet TermSet { get; private set; }

	internal NavigationTerm NavigationTerm
	{
		get
		{
			InitializeNavigationTerm();
			return navigationTerm;
		}
	}

	internal override TranslatableTermSetItem Parent
	{
		get
		{
			if (!parentInitialized)
			{
				if (TaxonomyTerm.Parent == null)
				{
					parent = TermSet;
				}
				else
				{
					parent = GetTranslatableTerm(TaxonomyTerm.Parent, TermSet, base.Records);
				}
				parentInitialized = true;
			}
			return parent;
		}
	}

	private TranslatableTerm(Term term, TranslatableTermSet termSet, RecordCollection records)
		: base(term, records)
	{
		CommonUtilities.ConfirmNotNull((object)term, "term");
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		TaxonomyTerm = term;
		TermSet = termSet;
		navigationTermInitialized = false;
		parentInitialized = false;
		records?.Add(new TermSetItemRecord(term, RecordOperation.Instantiate, TermSetItemRecordResult.TermInstantiated));
	}

	internal static bool IsTranslatableTerm(Term term, TranslatableTermSet termSet)
	{
		CommonUtilities.ConfirmNotNull((object)term, "term");
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		EnsureTermSetIsParent(term, termSet);
		return true;
	}

	internal static TranslatableTerm GetTranslatableTerm(Term term, TranslatableTermSet termSet, RecordCollection records = null)
	{
		CommonUtilities.ConfirmNotNull((object)term, "term");
		CommonUtilities.ConfirmNotNull((object)termSet, "termSet");
		EnsureTermSetIsParent(term, termSet);
		if (!termSet.TryGetTerm(term.Id, out var term2))
		{
			term2 = new TranslatableTerm(term, termSet, records);
			termSet.CacheTerm(term2);
		}
		return term2;
	}

	internal XliffFile Export(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, TaxonomySubcomponents requestedSubcomponents, bool changesOnly)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableTerm.Export", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			return ExportCore(translatorType, sourceLanguage, targetLanguage, requestedSubcomponents, changesOnly);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private XliffFile ExportCore(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, TaxonomySubcomponents requestedSubcomponents, bool changesOnly)
	{
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(sourceLanguage.Name, "sourceLanguage.Name");
		CommonUtilities.ConfirmNotNullOrEmptyString(targetLanguage.Name, "targetLanguage.Name");
		ULS.SendTraceTag(1639193u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Export: Exporting term.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
		if (!TaxonomyTerm.TermStore.Languages.Contains(sourceLanguage.LCID))
		{
			ULS.SendTraceTag(1639194u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.Export: Term store does not have source language enabled.  Skipping term.  (Id: {0}, Lcid: {1})", TaxonomyTerm.Id, sourceLanguage.LCID);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermStoreSourceLanguageDisabled));
			}
			return null;
		}
		if (!TaxonomyTerm.TermStore.Languages.Contains(targetLanguage.LCID))
		{
			ULS.SendTraceTag(2175843u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.Export: Term store does not have target language enabled.  Skipping term.  (Id: {0}, Lcid: {1})", TaxonomyTerm.Id, targetLanguage.LCID);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermStoreTargetLanguageDisabled));
			}
			return null;
		}
		bool defaultLabelChanged;
		TaxonomySubcomponents subcomponents = SelectExportSubcomponents(sourceLanguage, targetLanguage, requestedSubcomponents, changesOnly, out defaultLabelChanged);
		int workingLanguage = TaxonomyTerm.TermStore.WorkingLanguage;
		try
		{
			TaxonomyTerm.TermStore.WorkingLanguage = sourceLanguage.LCID;
			List<XliffTransUnit> list = ExportSubcomponents(targetLanguage, subcomponents, changesOnly, defaultLabelChanged);
			if (list.Count == 0)
			{
				ULS.SendTraceTag(1639195u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Export: Term has no translatable content.  Skipping term.  (Id: {0}, Lcid: {1})", TaxonomyTerm.Id, sourceLanguage.LCID);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermHasNoTranslatableContent));
				}
				return null;
			}
			if (translatorType == TranslationType.Machine)
			{
				list = RemoveTargetElements(list);
			}
			XliffFile result = CreateFile(translatorType, sourceLanguage, targetLanguage, list);
			ULS.SendTraceTag(1639196u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Export: Term exported successfully.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermExported));
			}
			return result;
		}
		finally
		{
			TaxonomyTerm.TermStore.WorkingLanguage = workingLanguage;
		}
	}

	internal bool Import(XliffFile file, TaxonomySubcomponents requestedSubcomponents)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableTerm.Import", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			return ImportCore(file, requestedSubcomponents);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool ImportCore(XliffFile file, TaxonomySubcomponents requestedSubcomponents)
	{
		EnsureImportPreconditions(file);
		ULS.SendTraceTag(1639197u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Import: Importing term.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
		bool flag = true;
		List<XliffTransUnit> transUnitElements = file.BodyElement.TransUnitElements;
		foreach (XliffTransUnit item in transUnitElements)
		{
			if (item.TargetElement != null && !string.IsNullOrWhiteSpace(item.TargetElement.Content))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1639198u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Import: File does not contain a translation for any term content.  Skipping term.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermContentEmpty));
			}
			return false;
		}
		int lCID = file.TargetLanguage.LCID;
		if (!TaxonomyTerm.TermStore.Languages.Contains(lCID))
		{
			ULS.SendTraceTag(2175872u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.Import: Term store does not have target language enabled.  Skipping term.  (Id: {0}, Lcid: {1})", TaxonomyTerm.Id, lCID);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermStoreTargetLanguageDisabled));
			}
			return false;
		}
		int workingLanguage = TaxonomyTerm.TermStore.WorkingLanguage;
		try
		{
			TaxonomyTerm.TermStore.WorkingLanguage = lCID;
			TaxonomySubcomponents subcomponents = SelectImportSubcomponents(requestedSubcomponents);
			bool flag2 = ImportSubcomponents(file, transUnitElements, subcomponents);
			if (flag2)
			{
				ULS.SendTraceTag(1639199u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Import: Term imported successfully.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermImported));
				}
				if (TermSet.AutoCommitTermStore != null)
				{
					TermSet.AutoCommitTermStore.MarkDirty(this);
				}
			}
			else
			{
				ULS.SendTraceTag(1639200u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.Import: Term already contains translated content.  Skipping term.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermContentUnchanged));
				}
			}
			return flag2;
		}
		finally
		{
			TaxonomyTerm.TermStore.WorkingLanguage = workingLanguage;
		}
	}

	internal static string NormalizeLabel(string label)
	{
		if (label == null)
		{
			return null;
		}
		return TaxonomyItem.NormalizeName(label).Trim();
	}

	private static void EnsureTermSetIsParent(Term term, TranslatableTermSet termSet)
	{
		if (termSet != null && termSet.TaxonomyTermSet != term.TermSet)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableTermTermSetNotParent"), "termSet");
		}
	}

	private void InitializeNavigationTerm()
	{
		if (!navigationTermInitialized)
		{
			if (TermSet.NavigationTermSet != null)
			{
				navigationTerm = NavigationTerm.GetAsResolvedByView(TaxonomyTerm, ((NavigationTermSetItem)TermSet.NavigationTermSet).View);
			}
			navigationTermInitialized = true;
		}
	}

	private void ExportLabels(List<XliffTransUnit> transUnits, int targetLcid, bool changesOnly)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		int workingLanguage = TaxonomyTerm.TermStore.WorkingLanguage;
		LabelCollection allLabels = TaxonomyTerm.GetAllLabels(workingLanguage);
		LabelMap labelMap = LabelMap.GetLabelMap(base.TaxonomyPropertyAccessor, workingLanguage, targetLcid);
		LabelCollection labelsWithoutMapEntries = GetLabelsWithoutMapEntries(labelMap, workingLanguage, allLabels);
		EnsureLabelMapCurrent(labelMap, workingLanguage, targetLcid);
		for (int i = 0; i < allLabels.Count; i = checked(i + 1))
		{
			Label label = allLabels[i];
			if (string.IsNullOrWhiteSpace(label.Value))
			{
				continue;
			}
			XliffSource sourceElement = new XliffSource(label.Value);
			XliffTarget targetElement = null;
			if (labelMap.TryGetMappedLabel(workingLanguage, label.Value, out var mappedLabel))
			{
				targetElement = new XliffTarget(mappedLabel);
			}
			string id = "TermLabel" + i.ToString(CultureInfo.InvariantCulture);
			XliffTransUnit item = new XliffTransUnit(id, XliffDataType.PlainText, sourceElement, targetElement, null);
			bool flag = !changesOnly;
			if (changesOnly)
			{
				foreach (Label item2 in labelsWithoutMapEntries)
				{
					if (label.Value == item2.Value)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				transUnits.Add(item);
			}
		}
	}

	private bool ImportLabels(List<XliffTransUnit> transUnits, int sourceLcid)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		int workingLanguage = TaxonomyTerm.TermStore.WorkingLanguage;
		string effectiveDefaultLabel = TaxonomyTerm.GetEffectiveDefaultLabel(workingLanguage);
		Regex regex = new Regex("^TermLabel\\d+$");
		List<XliffTransUnit> list = new List<XliffTransUnit>();
		foreach (XliffTransUnit transUnit in transUnits)
		{
			Match match = regex.Match(transUnit.Id);
			if (!match.Success || transUnit.TargetElement == null || string.IsNullOrWhiteSpace(transUnit.TargetElement.Content))
			{
				continue;
			}
			string text = NormalizeLabel(transUnit.TargetElement.Content);
			try
			{
				CommonValidator.ValidateLabel(text, "translatedLabel");
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1639201u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.ImportLabels: Label failed validation.  Skipping label.  (Term Id: {0}, Term Name: {1}, Exception: {2})", TaxonomyTerm.Id, TaxonomyTerm.Name, ex);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermLabelValidationFailed, ex));
				}
				continue;
			}
			if (Parent.IsChildDefaultLabel(text, workingLanguage) && text != effectiveDefaultLabel)
			{
				ULS.SendTraceTag(1705627u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.ImportLabels: There is already a term with the same default label and parent term.  Skipping label.  (Term Id: {0}, Term Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
			}
			else
			{
				list.Add(transUnit);
			}
		}
		LabelCollection allLabels = TaxonomyTerm.SourceTerm.GetAllLabels(workingLanguage);
		Dictionary<string, Label> dictionary = new Dictionary<string, Label>();
		foreach (Label item in allLabels)
		{
			dictionary.Add(item.Value, item);
		}
		bool flag = false;
		bool flag2 = false;
		LabelMap labelMap = LabelMap.GetLabelMap(base.TaxonomyPropertyAccessor, sourceLcid, workingLanguage);
		flag2 = EnsureLabelMapCurrent(labelMap, sourceLcid, workingLanguage);
		foreach (XliffTransUnit item2 in list)
		{
			string mappedLabel = null;
			string text2 = NormalizeLabel(item2.TargetElement.Content);
			if (!labelMap.TryGetMappedLabel(sourceLcid, item2.SourceElement.Content, out mappedLabel) || mappedLabel != text2)
			{
				flag2 |= labelMap.MapLabels(item2.SourceElement.Content, text2);
			}
			Label value = null;
			if (mappedLabel != null)
			{
				dictionary.TryGetValue(mappedLabel, out value);
			}
			if (!dictionary.ContainsKey(text2))
			{
				if (value != null)
				{
					dictionary.Remove(value.Value);
					value.Value = text2;
					dictionary.Add(text2, value);
					flag = true;
				}
				else
				{
					bool isDefault = dictionary.Count == 0;
					value = TaxonomyTerm.SourceTerm.CreateLabel(text2, workingLanguage, isDefault);
					dictionary.Add(text2, value);
					flag = true;
				}
				if (value.IsDefaultForLanguage)
				{
					Parent.UpdateChildDefaultLabel(effectiveDefaultLabel, value.Value, workingLanguage);
				}
			}
		}
		if (flag2)
		{
			flag |= LabelMap.SetLabelMap(base.TaxonomyPropertyAccessor, labelMap);
		}
		return flag;
	}

	private bool EnsureLabelMapCurrent(LabelMap labelMap, int sourceLcid, int targetLcid)
	{
		CommonUtilities.ConfirmNotNull((object)labelMap, "labelMap");
		bool flag = TaxonomyTerm.TermStore.Languages.Contains(sourceLcid);
		bool flag2 = TaxonomyTerm.TermStore.Languages.Contains(targetLcid);
		bool flag3 = false;
		LabelCollection labels = null;
		LabelCollection labels2 = null;
		if (flag)
		{
			labels = TaxonomyTerm.GetAllLabels(sourceLcid);
			flag3 |= EnsureLabelsCurrent(labelMap, sourceLcid, labels);
		}
		if (flag2)
		{
			labels2 = TaxonomyTerm.GetAllLabels(targetLcid);
			flag3 |= EnsureLabelsCurrent(labelMap, targetLcid, labels2);
		}
		if (flag && flag2)
		{
			LabelCollection labelsWithoutMapEntries = GetLabelsWithoutMapEntries(labelMap, sourceLcid, labels);
			LabelCollection labelsWithoutMapEntries2 = GetLabelsWithoutMapEntries(labelMap, targetLcid, labels2);
			if (labelsWithoutMapEntries.Count == 1 && labelsWithoutMapEntries2.Count == 1)
			{
				flag3 |= labelMap.MapLabels(labelsWithoutMapEntries[0].Value, labelsWithoutMapEntries2[0].Value);
			}
		}
		else
		{
			flag3 |= labelMap.PurgeInvalidLcids(TaxonomyTerm.TermStore.Languages);
		}
		return flag3;
	}

	private static bool EnsureLabelsCurrent(LabelMap labelMap, int lcid, LabelCollection labels)
	{
		CommonUtilities.ConfirmNotNull((object)labelMap, "labelMap");
		CommonUtilities.ConfirmNotNull((object)labels, "labels");
		bool flag = false;
		Dictionary<int, string> mapEntriesWithoutLabels = GetMapEntriesWithoutLabels(labelMap, lcid, labels);
		foreach (int key in mapEntriesWithoutLabels.Keys)
		{
			flag |= labelMap.RemoveMapping(lcid, key);
		}
		return flag;
	}

	private bool IsDefaultLabelMissingMapEntry(int sourceLcid, int targetLcid)
	{
		LabelMap labelMap = LabelMap.GetLabelMap(base.TaxonomyPropertyAccessor, sourceLcid, targetLcid);
		string defaultLabel = TaxonomyTerm.GetDefaultLabel(sourceLcid);
		string mappedLabel;
		return !labelMap.TryGetMappedLabel(sourceLcid, defaultLabel, out mappedLabel);
	}

	private static LabelCollection GetLabelsWithoutMapEntries(LabelMap labelMap, int lcid, LabelCollection labels)
	{
		CommonUtilities.ConfirmNotNull((object)labelMap, "labelMap");
		CommonUtilities.ConfirmNotNull((object)labels, "labels");
		Collection<Label> collection = new Collection<Label>();
		foreach (Label label in labels)
		{
			if (!labelMap.TryGetIdFromLabel(lcid, label.Value, out var _))
			{
				collection.Add(label);
			}
		}
		return new LabelCollection(collection);
	}

	private static Dictionary<int, string> GetMapEntriesWithoutLabels(LabelMap labelMap, int lcid, LabelCollection labels)
	{
		CommonUtilities.ConfirmNotNull((object)labelMap, "labelMap");
		CommonUtilities.ConfirmNotNull((object)labels, "labels");
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<int, string> allLabel in labelMap.GetAllLabels(lcid))
		{
			try
			{
				labels.GetByValue(allLabel.Value);
			}
			catch (ArgumentOutOfRangeException)
			{
				dictionary.Add(allLabel.Key, allLabel.Value);
			}
		}
		return dictionary;
	}

	private void ExportDescription(List<XliffTransUnit> transUnits, int targetLcid)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		string description = TaxonomyTerm.GetDescription(TaxonomyTerm.TermStore.WorkingLanguage);
		string text = null;
		if (TaxonomyTerm.TermStore.Languages.Contains(targetLcid))
		{
			text = TaxonomyTerm.GetDescription(targetLcid);
		}
		if (!string.IsNullOrWhiteSpace(description))
		{
			XliffSource xliffSource = new XliffSource(description);
			XliffTarget targetElement = null;
			if (!string.IsNullOrWhiteSpace(text) && text != xliffSource.Content)
			{
				targetElement = new XliffTarget(text);
			}
			XliffTransUnit item = new XliffTransUnit("TermDescription", XliffDataType.PlainText, xliffSource, targetElement, null);
			transUnits.Add(item);
		}
	}

	private bool ImportDescription(List<XliffTransUnit> transUnits)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		XliffTransUnit xliffTransUnit = null;
		foreach (XliffTransUnit transUnit in transUnits)
		{
			if (transUnit.Id == "TermDescription")
			{
				xliffTransUnit = transUnit;
				break;
			}
		}
		bool flag = true;
		if (xliffTransUnit == null || xliffTransUnit.TargetElement == null || string.IsNullOrWhiteSpace(xliffTransUnit.TargetElement.Content))
		{
			flag = false;
		}
		if (flag)
		{
			string description = TaxonomyTerm.GetDescription(TaxonomyTerm.TermStore.WorkingLanguage);
			flag = description != xliffTransUnit.TargetElement.Content;
		}
		if (flag)
		{
			try
			{
				CommonValidator.ValidateDescription(xliffTransUnit.TargetElement.Content, "transUnit.TargetElement.Content");
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1639202u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.ImportDescription: Description failed validation.  Skipping.  (Term Id: {0}, Term Name: {1}, Exception: {2})", TaxonomyTerm.Id, TaxonomyTerm.Name, ex);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermDescriptionValidationFailed, ex));
				}
				flag = false;
			}
		}
		if (flag)
		{
			TaxonomyTerm.SourceTerm.SetDescription(xliffTransUnit.TargetElement.Content, TaxonomyTerm.TermStore.WorkingLanguage);
		}
		return flag;
	}

	private void ExportNavigationProperties(List<XliffTransUnit> transUnits, NavigationTerm sourceTerm, TaxonomySubcomponents subcomponents, bool acceptSourceDefaults)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		if (NavigationTerm == null)
		{
			return;
		}
		if (sourceTerm == null)
		{
			sourceTerm = NavigationTerm;
			if (TermSet.SourceNavigationTermSet != null)
			{
				return;
			}
		}
		if ((acceptSourceDefaults || !((NavigationTermSetItem)NavigationTerm).Title.UsesDefaultValue || !((NavigationTermSetItem)sourceTerm).Title.UsesDefaultValue) && !string.IsNullOrWhiteSpace(((NavigationTermSetItem)sourceTerm).Title.Value) && (subcomponents & TaxonomySubcomponents.NavigationTitle) != TaxonomySubcomponents.None)
		{
			XliffSource xliffSource = new XliffSource(((NavigationTermSetItem)sourceTerm).Title.Value);
			XliffTarget targetElement = null;
			if (!((NavigationTermSetItem)NavigationTerm).Title.UsesDefaultValue && !string.IsNullOrWhiteSpace(((NavigationTermSetItem)NavigationTerm).Title.Value) && ((NavigationTermSetItem)NavigationTerm).Title.Value != xliffSource.Content)
			{
				targetElement = new XliffTarget(((NavigationTermSetItem)NavigationTerm).Title.Value);
			}
			XliffTransUnit item = new XliffTransUnit("NavigationTermTitle", XliffDataType.PlainText, xliffSource, targetElement, null);
			transUnits.Add(item);
		}
		if (!string.IsNullOrWhiteSpace(sourceTerm.HoverText) && (subcomponents & TaxonomySubcomponents.NavigationHoverText) != TaxonomySubcomponents.None)
		{
			XliffSource xliffSource2 = new XliffSource(sourceTerm.HoverText);
			XliffTarget targetElement2 = null;
			if (!string.IsNullOrWhiteSpace(NavigationTerm.HoverText) && NavigationTerm.HoverText != xliffSource2.Content)
			{
				targetElement2 = new XliffTarget(NavigationTerm.HoverText);
			}
			XliffTransUnit item2 = new XliffTransUnit("NavigationTermHoverText", XliffDataType.PlainText, xliffSource2, targetElement2, null);
			transUnits.Add(item2);
		}
		if ((acceptSourceDefaults || !NavigationTerm.FriendlyUrlSegment.UsesDefaultValue || !sourceTerm.FriendlyUrlSegment.UsesDefaultValue) && !string.IsNullOrWhiteSpace(sourceTerm.FriendlyUrlSegment.Value) && (subcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment) != TaxonomySubcomponents.None)
		{
			XliffSource xliffSource3 = new XliffSource(sourceTerm.FriendlyUrlSegment.Value);
			XliffTarget targetElement3 = null;
			if (!NavigationTerm.FriendlyUrlSegment.UsesDefaultValue && !string.IsNullOrWhiteSpace(NavigationTerm.FriendlyUrlSegment.Value) && NavigationTerm.FriendlyUrlSegment.Value != xliffSource3.Content)
			{
				targetElement3 = new XliffTarget(NavigationTerm.FriendlyUrlSegment.Value);
			}
			XliffTransUnit item3 = new XliffTransUnit("NavigationTermFriendlyUrlSegment", XliffDataType.PlainText, xliffSource3, targetElement3, null);
			transUnits.Add(item3);
		}
	}

	private bool ImportNavigationProperties(List<XliffTransUnit> transUnits, TaxonomySubcomponents subcomponents)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		if (NavigationTerm == null)
		{
			return false;
		}
		Dictionary<string, XliffTransUnit> propertyTransUnits = GetPropertyTransUnits(transUnits, IsNavigationProperty);
		bool result = false;
		if (propertyTransUnits.TryGetValue("NavigationTermTitle", out var value) && (subcomponents & TaxonomySubcomponents.NavigationTitle) != TaxonomySubcomponents.None && ((NavigationTermSetItem)NavigationTerm).Title.Value != value.TargetElement.Content)
		{
			((NavigationTermSetItem)NavigationTerm).Title.CustomValue = value.TargetElement.Content;
			result = true;
		}
		if (propertyTransUnits.TryGetValue("NavigationTermHoverText", out value) && NavigationTerm.HoverText != value.TargetElement.Content && (subcomponents & TaxonomySubcomponents.NavigationHoverText) != TaxonomySubcomponents.None)
		{
			NavigationTerm.HoverText = value.TargetElement.Content;
			result = true;
		}
		if (propertyTransUnits.TryGetValue("NavigationTermFriendlyUrlSegment", out value) && NavigationTerm.FriendlyUrlSegment.Value != value.TargetElement.Content && (subcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment) != TaxonomySubcomponents.None)
		{
			try
			{
				NavigationTerm.FriendlyUrlSegment.CustomValue = value.TargetElement.Content;
				result = true;
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(1639232u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.ImportNavigationProperties: Property failed validation.  Skipping property.  (Term Id: {0}, Term Name: {1}, Exception: {2})", TaxonomyTerm.Id, TaxonomyTerm.Name, ex);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermPropertyValidationFailed, ex));
				}
			}
		}
		return result;
	}

	private bool ResolveFriendlyUrlSegmentConflicts(string originalFriendlyUrlSegment, TaxonomySubcomponents subcomponents)
	{
		if (NavigationTerm == null || (subcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment) == 0)
		{
			return false;
		}
		string value = NavigationTerm.FriendlyUrlSegment.Value;
		if (originalFriendlyUrlSegment == value)
		{
			return false;
		}
		bool result = false;
		int workingLanguage = TaxonomyTerm.TermStore.WorkingLanguage;
		if (Parent.IsChildFriendlyUrlSegment(value, workingLanguage))
		{
			ULS.SendTraceTag(1900946u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.ResolveFriendlyUrlSegmentConflicts: Friendly URL segment is not unique amount peer terms.  Disambiguating.  (Term Id: {0}, Term Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
			NavigationTerm.DisambiguateFriendlyUrlSegment();
			result = true;
		}
		Parent.UpdateChildFriendlyUrlSegment(originalFriendlyUrlSegment, NavigationTerm.FriendlyUrlSegment.Value, workingLanguage);
		return result;
	}

	private static bool IsNavigationProperty(string id)
	{
		if (!(id == "NavigationTermFriendlyUrlSegment") && !(id == "NavigationTermHoverText"))
		{
			return id == "NavigationTermTitle";
		}
		return true;
	}

	private Dictionary<string, XliffTransUnit> GetPropertyTransUnits(List<XliffTransUnit> transUnits, IsPropertyId isPropertyId)
	{
		Dictionary<string, XliffTransUnit> dictionary = new Dictionary<string, XliffTransUnit>();
		foreach (XliffTransUnit transUnit in transUnits)
		{
			if (transUnit == null || transUnit.TargetElement == null || string.IsNullOrWhiteSpace(transUnit.TargetElement.Content) || !isPropertyId(transUnit.Id))
			{
				continue;
			}
			try
			{
				CommonValidator.ValidatePropertyValue(transUnit.TargetElement.Content, "element.TargetElement.Content");
				dictionary.Add(transUnit.Id, transUnit);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1639203u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableTerm.GetPropertyTransUnits: Property failed validation.  Skipping property.  (Term Id: {0}, Term Name: {1}, Exception: {2})", TaxonomyTerm.Id, TaxonomyTerm.Name, ex);
				if (base.Records != null)
				{
					base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermPropertyValidationFailed, ex));
				}
			}
		}
		return dictionary;
	}

	private void ExportSeoProperties(List<XliffTransUnit> transUnits, NavigationTerm sourceTerm, TaxonomySubcomponents subcomponents)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		Term taxonomyTerm = TaxonomyTerm;
		if (sourceTerm != null)
		{
			taxonomyTerm = sourceTerm.GetTaxonomyTerm();
		}
		else if (TermSet.SourceNavigationTermSet != null)
		{
			return;
		}
		if ((subcomponents & TaxonomySubcomponents.SeoBrowserTitle) != TaxonomySubcomponents.None)
		{
			ExportSeoProperty(transUnits, taxonomyTerm, "_Sys_Seo_PropBrowserTitle", "SeoTermBrowserTitle");
		}
		if ((subcomponents & TaxonomySubcomponents.SeoDescription) != TaxonomySubcomponents.None)
		{
			ExportSeoProperty(transUnits, taxonomyTerm, "_Sys_Seo_PropDescription", "SeoTermDescription");
		}
		if ((subcomponents & TaxonomySubcomponents.SeoKeywords) != TaxonomySubcomponents.None)
		{
			ExportSeoProperty(transUnits, taxonomyTerm, "_Sys_Seo_PropKeywords", "SeoTermKeywords");
		}
	}

	private void ExportSeoProperty(List<XliffTransUnit> transUnits, Term sourceTaxonomyTerm, string propertyKey, string xliffId)
	{
		TaxonomyPropertyAccessor taxonomyPropertyAccessor = TaxonomyPropertyAccessor.Create(sourceTaxonomyTerm);
		string text = taxonomyPropertyAccessor.GetString(propertyKey);
		if (!string.IsNullOrWhiteSpace(text))
		{
			XliffSource xliffSource = new XliffSource(text);
			XliffTarget targetElement = null;
			string text2 = base.TaxonomyPropertyAccessor.GetString(propertyKey);
			if (!string.IsNullOrWhiteSpace(text2) && text2 != xliffSource.Content)
			{
				targetElement = new XliffTarget(text2);
			}
			XliffTransUnit item = new XliffTransUnit(xliffId, XliffDataType.PlainText, xliffSource, targetElement, null);
			transUnits.Add(item);
		}
	}

	private bool ImportSeoProperties(List<XliffTransUnit> transUnits, TaxonomySubcomponents subcomponents)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		Dictionary<string, XliffTransUnit> propertyTransUnits = GetPropertyTransUnits(transUnits, IsSeoProperty);
		bool flag = false;
		if (propertyTransUnits.TryGetValue("SeoTermBrowserTitle", out var value) && (subcomponents & TaxonomySubcomponents.SeoBrowserTitle) != TaxonomySubcomponents.None)
		{
			flag |= base.TaxonomyPropertyAccessor.SetString("_Sys_Seo_PropBrowserTitle", value.TargetElement.Content);
		}
		if (propertyTransUnits.TryGetValue("SeoTermDescription", out value) && (subcomponents & TaxonomySubcomponents.SeoDescription) != TaxonomySubcomponents.None)
		{
			flag |= base.TaxonomyPropertyAccessor.SetString("_Sys_Seo_PropDescription", value.TargetElement.Content);
		}
		if (propertyTransUnits.TryGetValue("SeoTermKeywords", out value) && (subcomponents & TaxonomySubcomponents.SeoKeywords) != TaxonomySubcomponents.None)
		{
			flag |= base.TaxonomyPropertyAccessor.SetString("_Sys_Seo_PropKeywords", value.TargetElement.Content);
		}
		return flag;
	}

	private static bool IsSeoProperty(string id)
	{
		if (!(id == "SeoTermBrowserTitle") && !(id == "SeoTermDescription"))
		{
			return id == "SeoTermKeywords";
		}
		return true;
	}

	private TaxonomySubcomponents SelectExportSubcomponents(CultureInfo sourceLanguage, CultureInfo targetLanguage, TaxonomySubcomponents requestedSubcomponents, bool changesOnly, out bool defaultLabelChanged)
	{
		TaxonomySubcomponents taxonomySubcomponents = RemoveLabelAndDescriptionIfPinned(requestedSubcomponents);
		defaultLabelChanged = false;
		if (changesOnly)
		{
			taxonomySubcomponents &= SelectChangedSubcomponents(sourceLanguage, targetLanguage, out defaultLabelChanged);
			if (defaultLabelChanged && NavigationTerm != null)
			{
				NavigationTerm val = null;
				if (TermSet.SourceNavigationTermSetLookup != null)
				{
					val = TermSet.SourceNavigationTermSetLookup.FindTermForId(((NavigationTermSetItem)NavigationTerm).Id);
				}
				if (val != null)
				{
					if (((NavigationTermSetItem)val).Title.UsesDefaultValue)
					{
						taxonomySubcomponents |= requestedSubcomponents & TaxonomySubcomponents.NavigationTitle;
					}
					if (val.FriendlyUrlSegment.UsesDefaultValue)
					{
						taxonomySubcomponents |= requestedSubcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment;
					}
				}
				else if (TermSet.SourceNavigationTermSet == null)
				{
					if (((NavigationTermSetItem)NavigationTerm).Title.UsesDefaultValue)
					{
						taxonomySubcomponents |= requestedSubcomponents & TaxonomySubcomponents.NavigationTitle;
					}
					if (NavigationTerm.FriendlyUrlSegment.UsesDefaultValue)
					{
						taxonomySubcomponents |= requestedSubcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment;
					}
				}
			}
		}
		TaxonomySubcomponents taxonomySubcomponents2 = RemoveSubcomponentsIfOrphaned(taxonomySubcomponents);
		if ((taxonomySubcomponents & taxonomySubcomponents2) != taxonomySubcomponents && base.Records != null)
		{
			base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermOrphaned));
		}
		taxonomySubcomponents &= taxonomySubcomponents2;
		TaxonomySubcomponents taxonomySubcomponents3 = RemoveSubcomponentsForSecurity(taxonomySubcomponents);
		if ((taxonomySubcomponents & taxonomySubcomponents3) != taxonomySubcomponents && base.Records != null)
		{
			base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermInsufficientPermissions));
		}
		return taxonomySubcomponents & taxonomySubcomponents3;
	}

	private TaxonomySubcomponents RemoveLabelAndDescriptionIfPinned(TaxonomySubcomponents requestedSubcomponents)
	{
		TaxonomySubcomponents taxonomySubcomponents = requestedSubcomponents;
		if (TaxonomyTerm.IsPinned)
		{
			ULS.SendTraceTag(1673187u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.RemoveLabelAndDescriptionIfPinned: Term is pinned.  Skipping labels and description.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
			taxonomySubcomponents &= ~TaxonomySubcomponents.BasicTerm;
		}
		return taxonomySubcomponents;
	}

	private TaxonomySubcomponents RemoveSubcomponentsIfOrphaned(TaxonomySubcomponents requestedSubcomponents)
	{
		TaxonomySubcomponents taxonomySubcomponents = requestedSubcomponents;
		if (TaxonomyTerm.TermSet.Type == TermSetType.Orphaned)
		{
			taxonomySubcomponents &= ~TaxonomySubcomponents.LocalCustomProperties;
			if (TaxonomyTerm.IsSourceTerm || TaxonomyTerm.SourceTerm == null)
			{
				taxonomySubcomponents &= ~TaxonomySubcomponents.BasicTerm;
			}
		}
		if (!TaxonomyTerm.IsSourceTerm && TaxonomyTerm.SourceTerm != null && TaxonomyTerm.SourceTerm.TermSet.Type == TermSetType.Orphaned)
		{
			taxonomySubcomponents &= ~TaxonomySubcomponents.BasicTerm;
		}
		if ((requestedSubcomponents & taxonomySubcomponents) != requestedSubcomponents)
		{
			ULS.SendTraceTag(1946451u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.RemoveSubcomponentsIfOrphaned: Term is orphaned.  Skipping some term subcomponents.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
		}
		return taxonomySubcomponents;
	}

	private TaxonomySubcomponents RemoveSubcomponentsForSecurity(TaxonomySubcomponents requestedSubcomponents)
	{
		TaxonomySubcomponents taxonomySubcomponents = requestedSubcomponents;
		if (taxonomySubcomponents != TaxonomySubcomponents.None && !DoesUserHavePermissions(TaxonomyTerm))
		{
			taxonomySubcomponents &= ~TaxonomySubcomponents.LocalCustomProperties;
			if (TaxonomyTerm.IsSourceTerm || TaxonomyTerm.SourceTerm == null)
			{
				taxonomySubcomponents &= ~TaxonomySubcomponents.BasicTerm;
			}
		}
		if (!TaxonomyTerm.IsSourceTerm && (TaxonomyTerm.SourceTerm == null || !DoesUserHavePermissions(TaxonomyTerm.SourceTerm)))
		{
			taxonomySubcomponents &= ~TaxonomySubcomponents.BasicTerm;
		}
		if ((requestedSubcomponents & taxonomySubcomponents) != requestedSubcomponents)
		{
			ULS.SendTraceTag(1946452u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableTerm.RemoveSubcomponentsForSecurity: Current user does not have full edit permissions.  Skipping some term subcomponents.  (Id: {0}, Name: {1})", TaxonomyTerm.Id, TaxonomyTerm.Name);
		}
		return taxonomySubcomponents;
	}

	private static bool DoesUserHavePermissions(Term term)
	{
		TermSet termSet = term.TermSet;
		Microsoft.SharePoint.Taxonomy.Group obj = termSet.Group;
		TermStore termStore = term.TermStore;
		if (termStore.IsElevated || termStore.ElevatedTermSetIds.Contains(termSet.Id))
		{
			return true;
		}
		TaxonomyRights effectiveRights = termStore.GetEffectiveRights(obj.SharedGroup.Acl, obj.Id);
		return Security.DoesUserHavePermissions(TaxonomyRights.EditTerm, effectiveRights, termStore, obj, termSet);
	}

	private TaxonomySubcomponents SelectChangedSubcomponents(CultureInfo sourceLanguage, CultureInfo targetLanguage, out bool defaultLabelChanged)
	{
		defaultLabelChanged = false;
		if (!GetWaterline(targetLanguage).HasValue)
		{
			return TaxonomySubcomponents.FullTerm;
		}
		bool flag = false;
		TaxonomySubcomponents taxonomySubcomponents = TaxonomySubcomponents.None;
		ReadOnlyCollection<ChangedTerm> readOnlyCollection = TermSet.GetTermChanges(targetLanguage, TaxonomyTerm.Id);
		foreach (ChangedTerm item in readOnlyCollection)
		{
			if (item.LcidsForChangedLabels != null && item.LcidsForChangedLabels.Contains(sourceLanguage.LCID))
			{
				taxonomySubcomponents |= TaxonomySubcomponents.Labels;
			}
			if (item.LcidsForChangedDescriptions != null && item.LcidsForChangedDescriptions.Contains(sourceLanguage.LCID))
			{
				taxonomySubcomponents |= TaxonomySubcomponents.Description;
			}
			if (item.HasAnyDefaultLabelChanged)
			{
				flag = true;
			}
		}
		defaultLabelChanged = flag && IsDefaultLabelMissingMapEntry(sourceLanguage.LCID, targetLanguage.LCID);
		if (TermSet.SourceNavigationTermSet != null)
		{
			readOnlyCollection = TermSet.GetSourceTermChanges(targetLanguage, TaxonomyTerm.Id);
		}
		foreach (ChangedTerm item2 in readOnlyCollection)
		{
			if (item2.ChangedLocalCustomProperties != null)
			{
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Nav_Title"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.NavigationTitle;
				}
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Nav_HoverText"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.NavigationHoverText;
				}
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Nav_FriendlyUrlSegment"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.NavigationFriendlyUrlSegment;
				}
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Seo_PropBrowserTitle"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.SeoBrowserTitle;
				}
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Seo_PropDescription"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.SeoDescription;
				}
				if (item2.ChangedLocalCustomProperties.Contains("_Sys_Seo_PropKeywords"))
				{
					taxonomySubcomponents |= TaxonomySubcomponents.SeoKeywords;
				}
			}
		}
		LogChangedSubcomponents(sourceLanguage, taxonomySubcomponents, defaultLabelChanged);
		return taxonomySubcomponents;
	}

	private void LogChangedSubcomponents(CultureInfo sourceLanguage, TaxonomySubcomponents subcomponents, bool defaultLabelChanged)
	{
		ULS.SendTraceTag(1900833u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: Detecting changes for term. (Id: {0})", TaxonomyTerm.Id);
		if (subcomponents == TaxonomySubcomponents.None && !defaultLabelChanged)
		{
			ULS.SendTraceTag(1900834u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: No translatable changes detected.");
			return;
		}
		if ((subcomponents & TaxonomySubcomponents.Labels) != TaxonomySubcomponents.None)
		{
			ULS.SendTraceTag(1900835u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: One or more labels changed for source language. (Lcid: {0})", sourceLanguage.LCID);
		}
		if (defaultLabelChanged)
		{
			ULS.SendTraceTag(1900864u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: Default label changed for source language. (Lcid: {0})", sourceLanguage.LCID);
		}
		if ((subcomponents & TaxonomySubcomponents.Description) != TaxonomySubcomponents.None)
		{
			ULS.SendTraceTag(1900865u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: Description changed for source language. (Lcid: {0})", sourceLanguage.LCID);
		}
		if ((subcomponents & TaxonomySubcomponents.LocalCustomProperties) != TaxonomySubcomponents.None)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if ((subcomponents & TaxonomySubcomponents.NavigationTitle) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Nav_Title");
			}
			if ((subcomponents & TaxonomySubcomponents.NavigationHoverText) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Nav_HoverText");
			}
			if ((subcomponents & TaxonomySubcomponents.NavigationFriendlyUrlSegment) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Nav_FriendlyUrlSegment");
			}
			if ((subcomponents & TaxonomySubcomponents.SeoBrowserTitle) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Seo_PropBrowserTitle");
			}
			if ((subcomponents & TaxonomySubcomponents.SeoDescription) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Seo_PropDescription");
			}
			if ((subcomponents & TaxonomySubcomponents.SeoKeywords) != TaxonomySubcomponents.None)
			{
				stringBuilder.Append(((stringBuilder.Length != 0) ? ", " : "") + "_Sys_Seo_PropKeywords");
			}
			ULS.SendTraceTag(1900866u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableTerm.SelectChangedSubcomponents: One or more translatable properties changed. (Properties: {0})", stringBuilder.ToString());
		}
	}

	private List<XliffTransUnit> ExportSubcomponents(CultureInfo targetLanguage, TaxonomySubcomponents subcomponents, bool changesOnly, bool defaultLabelChanged)
	{
		List<XliffTransUnit> list = new List<XliffTransUnit>();
		if ((subcomponents & TaxonomySubcomponents.Labels) != TaxonomySubcomponents.None)
		{
			ExportLabels(list, targetLanguage.LCID, changesOnly);
		}
		if ((subcomponents & TaxonomySubcomponents.Description) != TaxonomySubcomponents.None)
		{
			ExportDescription(list, targetLanguage.LCID);
		}
		NavigationTermSetLookup sourceNavigationTermSetLookup = TermSet.SourceNavigationTermSetLookup;
		NavigationTerm sourceTerm = null;
		if (sourceNavigationTermSetLookup != null)
		{
			sourceTerm = sourceNavigationTermSetLookup.FindTermForId(((NavigationTermSetItem)NavigationTerm).Id);
		}
		if (NavigationTerm != null)
		{
			bool acceptSourceDefaults = ShouldAcceptCalculatedNavigationProperties(targetLanguage, subcomponents, changesOnly, defaultLabelChanged);
			ExportNavigationProperties(list, sourceTerm, subcomponents, acceptSourceDefaults);
		}
		ExportSeoProperties(list, sourceTerm, subcomponents);
		return list;
	}

	private bool ShouldAcceptCalculatedNavigationProperties(CultureInfo targetLanguage, TaxonomySubcomponents subcomponents, bool changesOnly, bool defaultLabelChanged)
	{
		if ((subcomponents & TaxonomySubcomponents.Labels) == 0)
		{
			if (changesOnly && !defaultLabelChanged)
			{
				return !GetWaterline(targetLanguage).HasValue;
			}
			return true;
		}
		return false;
	}

	private static List<XliffTransUnit> RemoveTargetElements(List<XliffTransUnit> transUnits)
	{
		List<XliffTransUnit> list = new List<XliffTransUnit>(transUnits.Count);
		foreach (XliffTransUnit transUnit in transUnits)
		{
			list.Add(new XliffTransUnit(transUnit.Id, transUnit.DataType, transUnit.SourceElement, null, transUnit.FieldTitle));
		}
		return list;
	}

	private XliffFile CreateFile(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, List<XliffTransUnit> transUnits)
	{
		XliffHeader headerElement = new XliffTermSetItemHeader(translatorType, Guid.Empty, TaxonomyTerm.TermStore.Id, TaxonomyTerm.TermSet.Id, DateTime.UtcNow.Ticks, TaxonomyTerm.GetPath(targetLanguage.LCID));
		XliffBody bodyElement = new XliffBody(transUnits, new List<XliffBinUnit>());
		return new XliffFile(TaxonomyTerm.Id, sourceLanguage, targetLanguage, headerElement, bodyElement);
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
		if (file.TermSetItemHeader.TermStoreId != TaxonomyTerm.TermStore.Id || file.TermSetItemHeader.TermSetId != TaxonomyTerm.TermSet.Id || file.Original != TaxonomyTerm.Id)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableTermWrongOriginal"));
		}
	}

	private TaxonomySubcomponents SelectImportSubcomponents(TaxonomySubcomponents requestedSubcomponents)
	{
		TaxonomySubcomponents taxonomySubcomponents = RemoveLabelAndDescriptionIfPinned(requestedSubcomponents);
		TaxonomySubcomponents taxonomySubcomponents2 = RemoveSubcomponentsIfOrphaned(taxonomySubcomponents);
		if ((taxonomySubcomponents & taxonomySubcomponents2) != taxonomySubcomponents && base.Records != null)
		{
			base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermOrphaned));
		}
		taxonomySubcomponents &= taxonomySubcomponents2;
		TaxonomySubcomponents taxonomySubcomponents3 = RemoveSubcomponentsForSecurity(taxonomySubcomponents);
		if ((taxonomySubcomponents & taxonomySubcomponents3) != taxonomySubcomponents && base.Records != null)
		{
			base.Records.Add(new TermSetItemRecord(TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.TermInsufficientPermissions));
		}
		return taxonomySubcomponents & taxonomySubcomponents3;
	}

	private bool ImportSubcomponents(XliffFile file, List<XliffTransUnit> transUnits, TaxonomySubcomponents subcomponents)
	{
		string originalFriendlyUrlSegment = string.Empty;
		if (NavigationTerm != null)
		{
			Parent.PrimeChildFriendlyUrlSegments(TaxonomyTerm.TermStore.WorkingLanguage);
			originalFriendlyUrlSegment = NavigationTerm.FriendlyUrlSegment.Value;
		}
		bool flag = false;
		if ((subcomponents & TaxonomySubcomponents.Labels) != TaxonomySubcomponents.None)
		{
			flag |= ImportLabels(transUnits, file.SourceLanguage.LCID);
		}
		if ((subcomponents & TaxonomySubcomponents.Description) != TaxonomySubcomponents.None)
		{
			flag |= ImportDescription(transUnits);
		}
		flag |= ImportNavigationProperties(transUnits, subcomponents);
		flag |= ResolveFriendlyUrlSegmentConflicts(originalFriendlyUrlSegment, subcomponents);
		flag |= ImportSeoProperties(transUnits, subcomponents);
		if ((subcomponents & TaxonomySubcomponents.TranslationSystemProperties) != TaxonomySubcomponents.None)
		{
			flag |= base.TaxonomyPropertyAccessor.SetTranslationType(file.HeaderElement.TranslatorType);
			DateTime? waterline = base.TaxonomyPropertyAccessor.GetWaterline(file.TargetLanguage);
			bool flag2 = !waterline.HasValue || file.TermSetItemHeader.Waterline > waterline.Value.Ticks;
			if (flag || flag2)
			{
				flag |= base.TaxonomyPropertyAccessor.SetWaterline(file.TargetLanguage, file.TermSetItemHeader.Waterline);
			}
		}
		return flag;
	}
}
