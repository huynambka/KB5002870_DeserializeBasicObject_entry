using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingCultureCollectionTabular : DataModelingCultureCollection
{
	private const string _cultureString = "cultures";

	private const string _referenceCultureString = "referenceCulture";

	private DataModelingSandboxTabular _tabularSandbox;

	internal DataModelingCultureCollectionTabular(DataModelingSandbox sandbox)
		: base(sandbox)
	{
		_tabularSandbox = (DataModelingSandboxTabular)sandbox.Impl;
		foreach (Culture item in (MetadataObjectCollection<Culture, Model>)(object)_tabularSandbox.Model.Cultures)
		{
			_cultureList.Add(new DataModelingCultureTabular(((NamedMetadataObject)item).Name.ToLower()));
		}
	}

	public override void RemoveTranslations(string cultureName)
	{
		cultureName = cultureName.ToLower();
		if (base[cultureName] != null)
		{
			Culture val = ((IEnumerable<Culture>)_tabularSandbox.Model.Cultures).Where((Culture x) => ((NamedMetadataObject)x).Name.ToLower() == cultureName).FirstOrDefault();
			((MetadataObjectCollection<Culture, Model>)(object)_tabularSandbox.Model.Cultures).Remove(val);
		}
	}

	public override string ImportTranslations(string fileContents, bool overwriteExistingCultures, bool ignoreInvalidObjects, bool logResults, bool saveBackup)
	{
		return string.Empty;
	}

	public static void BackupInJson(Model model, string defaultBackupFilePath, List<string> cultureNames)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SerializeOptions val = new SerializeOptions();
		val.IgnoreTimestamps = true;
		val.IgnoreInferredProperties = true;
		val.IgnoreInferredObjects = true;
		string.Format("SSDT_Translations_backup_{0}.json", DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss"));
	}

	private static void WriteLogFile(IErrorLogger logger)
	{
		logger.Flush();
		logger.Close();
	}

	public override void ExportTranslations(IList<string> cultureNames, FileInfo exportFilePath)
	{
	}

	public override void Refresh()
	{
		if (_cultureList != null)
		{
			_cultureList.Clear();
		}
		foreach (Culture item in (MetadataObjectCollection<Culture, Model>)(object)_tabularSandbox.Model.Cultures)
		{
			_cultureList.Add(new DataModelingCultureTabular(((NamedMetadataObject)item).Name.ToLower()));
		}
	}

	private string GetSerializedCultureObject(Model model, Culture culture)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		string empty = string.Empty;
		Dictionary<string, List<TranslatedProperty>> translatedObjDict = ObjectTranslationsInCulture(culture);
		AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)model);
		foreach (Table item in (MetadataObjectCollection<Table, Model>)(object)model.Tables)
		{
			AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item);
			foreach (Column item2 in (MetadataObjectCollection<Column, Table>)(object)item.Columns)
			{
				if ((int)item2.Type != 3)
				{
					AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item2);
				}
			}
			foreach (Measure item3 in (MetadataObjectCollection<Measure, Table>)(object)item.Measures)
			{
				if (item3.KPI != null)
				{
					AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item3.KPI);
				}
				else
				{
					AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item3);
				}
			}
			foreach (Hierarchy item4 in (MetadataObjectCollection<Hierarchy, Table>)(object)item.Hierarchies)
			{
				AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item4);
				foreach (Level item5 in (MetadataObjectCollection<Level, Hierarchy>)(object)item4.Levels)
				{
					AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item5);
				}
			}
		}
		foreach (Perspective item6 in (MetadataObjectCollection<Perspective, Model>)(object)model.Perspectives)
		{
			AddMockTranslationsIfNotPresent(culture, translatedObjDict, (MetadataObject)(object)item6);
		}
		SerializeOptions val = new SerializeOptions();
		val.IgnoreTimestamps = true;
		return empty;
	}

	public override void RemoveTranslations(DataModelingTable table)
	{
		string name = table.Name;
		foreach (Culture item in (MetadataObjectCollection<Culture, Model>)(object)_tabularSandbox.Model.Cultures)
		{
			List<ObjectTranslation> list = ((IEnumerable<ObjectTranslation>)item.ObjectTranslations).ToList();
			foreach (ObjectTranslation item2 in list)
			{
				if (item2.Object != null && IsTranslationOnTable(item2.Object, name))
				{
					((MetadataObjectCollection<ObjectTranslation, Culture>)(object)item.ObjectTranslations).Remove(item2);
				}
			}
		}
	}

	private Dictionary<string, List<TranslatedProperty>> ObjectTranslationsInCulture(Culture culture)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, List<TranslatedProperty>> dictionary = new Dictionary<string, List<TranslatedProperty>>();
		foreach (ObjectTranslation item in (MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations)
		{
			string uniqueNameAcrossDatabase = GetUniqueNameAcrossDatabase(item.Object);
			if (dictionary.ContainsKey(uniqueNameAcrossDatabase))
			{
				List<TranslatedProperty> list = dictionary[uniqueNameAcrossDatabase];
				list.Add(item.Property);
			}
			else
			{
				dictionary.Add(uniqueNameAcrossDatabase, new List<TranslatedProperty> { item.Property });
			}
		}
		return dictionary;
	}

	private string GetUniqueNameAcrossDatabase(MetadataObject translatedObject)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		Type type = ((object)translatedObject).GetType();
		if (type == typeof(KPI))
		{
			return ((NamedMetadataObject)translatedObject.Parent.Parent).Name + ((NamedMetadataObject)translatedObject.Parent).Name;
		}
		if (type == typeof(Level))
		{
			return ((NamedMetadataObject)translatedObject.Parent.Parent).Name + ((NamedMetadataObject)translatedObject.Parent).Name + ((NamedMetadataObject)translatedObject).Name;
		}
		if (type == typeof(Measure) || type == typeof(Column) || type == typeof(Hierarchy) || type == typeof(DataColumn))
		{
			return ((NamedMetadataObject)translatedObject.Parent).Name + ((NamedMetadataObject)translatedObject).Name;
		}
		return ((NamedMetadataObject)translatedObject).Name;
	}

	private bool IsTranslationOnTable(MetadataObject translatedObject, string tableName)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		string b = string.Empty;
		Type type = ((object)translatedObject).GetType();
		if (type == typeof(KPI) || type == typeof(Level))
		{
			b = ((NamedMetadataObject)translatedObject.Parent.Parent).Name;
		}
		else if (type == typeof(Measure) || type == typeof(Column) || type == typeof(Hierarchy) || type == typeof(DataColumn))
		{
			b = ((NamedMetadataObject)translatedObject.Parent).Name;
		}
		else if (type == typeof(Table))
		{
			b = ((NamedMetadataObject)translatedObject).Name;
		}
		return string.Equals(tableName, b);
	}

	private void AddMockTranslationsIfNotPresent(Culture culture, Dictionary<string, List<TranslatedProperty>> translatedObjDict, MetadataObject translatedObject)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		string uniqueNameAcrossDatabase = GetUniqueNameAcrossDatabase(translatedObject);
		if (translatedObjDict.ContainsKey(uniqueNameAcrossDatabase))
		{
			if (translatedObjDict[uniqueNameAcrossDatabase].Count < 3)
			{
				if (!translatedObjDict[uniqueNameAcrossDatabase].Contains((TranslatedProperty)1))
				{
					ObjectTranslation val = new ObjectTranslation();
					val.Object = (MetadataObject)((translatedObject is KPI) ? ((object)((KPI)translatedObject).Measure) : ((object)translatedObject));
					val.Property = (TranslatedProperty)1;
					val.Value = "";
					ObjectTranslation val2 = val;
					((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val2);
				}
				if (!translatedObjDict[uniqueNameAcrossDatabase].Contains((TranslatedProperty)2))
				{
					ObjectTranslation val3 = new ObjectTranslation();
					val3.Object = translatedObject;
					val3.Property = (TranslatedProperty)2;
					val3.Value = "";
					ObjectTranslation val2 = val3;
					((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val2);
				}
				if (!translatedObjDict[uniqueNameAcrossDatabase].Contains((TranslatedProperty)3) && !string.IsNullOrEmpty(GetDisplayFolder(translatedObject)))
				{
					ObjectTranslation val4 = new ObjectTranslation();
					val4.Object = (MetadataObject)((translatedObject is KPI) ? ((object)((KPI)translatedObject).Measure) : ((object)translatedObject));
					val4.Property = (TranslatedProperty)3;
					val4.Value = "";
					ObjectTranslation val2 = val4;
					((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val2);
				}
			}
		}
		else
		{
			ObjectTranslation val5 = new ObjectTranslation();
			val5.Object = (MetadataObject)((translatedObject is KPI) ? ((object)((KPI)translatedObject).Measure) : ((object)translatedObject));
			val5.Property = (TranslatedProperty)1;
			val5.Value = "";
			ObjectTranslation val6 = val5;
			ObjectTranslation val7 = new ObjectTranslation();
			val7.Object = translatedObject;
			val7.Property = (TranslatedProperty)2;
			val7.Value = "";
			ObjectTranslation val8 = val7;
			((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val6);
			((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val8);
			if (!string.IsNullOrEmpty(GetDisplayFolder(translatedObject)))
			{
				ObjectTranslation val9 = new ObjectTranslation();
				val9.Object = (MetadataObject)((translatedObject is KPI) ? ((object)((KPI)translatedObject).Measure) : ((object)translatedObject));
				val9.Property = (TranslatedProperty)3;
				val9.Value = "";
				ObjectTranslation val10 = val9;
				((MetadataObjectCollection<ObjectTranslation, Culture>)(object)culture.ObjectTranslations).Add(val10);
			}
		}
	}

	private string GetDisplayFolder(MetadataObject translatedObject)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (translatedObject is Column)
		{
			return ((Column)translatedObject).DisplayFolder;
		}
		if (translatedObject is Measure)
		{
			return ((Measure)translatedObject).DisplayFolder;
		}
		if (translatedObject is KPI)
		{
			return ((KPI)translatedObject).Measure.DisplayFolder;
		}
		if (translatedObject is Hierarchy)
		{
			return ((Hierarchy)translatedObject).DisplayFolder;
		}
		return null;
	}
}
