using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration;

internal class IndexSystemModelGenerator
{
	public delegate ITenant[] GetTenantModels(ISchemaDatabase database, IDictionary<string, ICrawledPropertyCategory> propertySets, string indexName);

	private const string FsIndexName = "FSIndex";

	private static void AddFastServerIndex(IndexSystemModel model, IInternalSearchServiceApplication searchApplication, SearchIndexSystemInfo info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		List<IndexSystemIndex> list = new List<IndexSystemIndex>();
		IndexSystemIndex val = new IndexSystemIndex();
		val.Name = "FSIndex";
		val.Type = (IndexSystemIndexType)1;
		list.Add(val);
		if (info.QueryDisabled)
		{
			list[0].Options = new string[1] { "query_mode=simple" };
		}
		model.Features = (IndexSystemFeatures)0;
		model.Indexes = (IIndexSystemIndex[])(object)list.ToArray();
		int leaveBehindTimoutInSeconds = 900;
		IndexSystemOptions val2 = new IndexSystemOptions(model.Options);
		val2.JournalBufferSize = 67108864;
		val2.IndexRouterDocumentQueueSize = 33554432;
		val2.LeaveBehindTimoutInSeconds = leaveBehindTimoutInSeconds;
		IndexSystemOptions val3 = val2;
		object setting = searchApplication.GetSetting("config:" + SearchSetting.Setting_LeaveBehind_Timeout);
		if (setting is int)
		{
			val3.LeaveBehindTimoutInSeconds = (int)setting;
		}
		object setting2 = searchApplication.GetSetting("config:" + SearchSetting.Setting_LeaveBehind_OptimisticTimeout);
		if (setting2 is int)
		{
			val3.OptimisticLeaveBehindTimeoutInSeconds = (int)setting2;
		}
		int? num = searchApplication.GetSetting("schema:" + SearchSetting.Setting_MasterMerge_MaxMasterPartSize) as int?;
		if (num.HasValue)
		{
			val3.MaximalMasterPartSize = num.Value;
		}
		int? num2 = searchApplication.GetSetting("schema:" + SearchSetting.Setting_MasterMerge_MaxMasterPartSizePercentage) as int?;
		if (num2.HasValue)
		{
			val3.MaxMasterMergeIndexSizePercentage = num2.Value;
		}
		float? num3 = searchApplication.GetSetting("schema:" + SearchSetting.Setting_MasterMerge_MultiMasterMergeForceMasterMergeRatio) as float?;
		if (num3.HasValue)
		{
			val3.MasterMergeTriggerRatioPercentage = (int)num3.Value;
		}
		float? num4 = searchApplication.GetSetting("schema:" + SearchSetting.Setting_MasterMerge_ForceMasterMergeExlistRatio) as float?;
		if (num4.HasValue)
		{
			val3.MasterMergeTriggerExclusionListedRatioPercentage = (int)num4.Value;
		}
		val3.UseMappingAwareSchemaCatalog = true;
		model.Options = (IIndexSystemOptions)(object)val3;
	}

	private static void AddGraphServerIndex(IndexSystemModel model)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		List<IndexSystemIndex> list = new List<IndexSystemIndex>();
		IndexSystemIndex val = new IndexSystemIndex();
		val.Name = "GraphIndex";
		val.Type = (IndexSystemIndexType)2;
		list.Add(val);
		model.Features = (IndexSystemFeatures)0;
		model.Indexes = (IIndexSystemIndex[])(object)list.ToArray();
		IndexSystemOptions val2 = new IndexSystemOptions(model.Options);
		val2.JournalBufferSize = 67108864;
		val2.IndexRouterDocumentQueueSize = 33554432;
		val2.UseMappingAwareSchemaCatalog = true;
		IndexSystemOptions options = val2;
		model.Options = (IIndexSystemOptions)(object)options;
	}

	private static IList<IIndexSystemField> GetFields(ManagedPropertyCollection allManagedProperties, string indexName, IDictionary<int, IList<string>> aliases)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		List<IIndexSystemField> list = new List<IIndexSystemField>();
		foreach (ManagedProperty allManagedProperty in allManagedProperties)
		{
			string[] indexes = new string[0];
			if (allManagedProperty.Searchable || allManagedProperty.EnabledForScoping || allManagedProperty.Retrievable || allManagedProperty.Refinable || allManagedProperty.Queryable || allManagedProperty.Sortable)
			{
				indexes = new string[1] { indexName };
			}
			IndexSystemField val = new IndexSystemField();
			val.Name = allManagedProperty.Name;
			val.Pid = allManagedProperty.PID;
			val.Indexes = indexes;
			val.Type = ConvertType(allManagedProperty.ManagedType);
			val.Searchable = allManagedProperty.FullTextQueriable;
			val.Queryable = allManagedProperty.Queryable || allManagedProperty.EnabledForScoping;
			val.Retrievable = allManagedProperty.Retrievable;
			val.Refiner = (IIndexSystemRefinerConfig)(object)ConvertRefinerConfig(allManagedProperty);
			val.Sortable = ConvertSortableType(allManagedProperty);
			val.Aliases = (aliases.TryGetValue(allManagedProperty.PID, out var value) ? value.ToArray() : new string[0]);
			val.UpdateGroup = allManagedProperty.UpdateGroup;
			val.TokenNormalization = allManagedProperty.TokenNormalization;
			val.NameNormalized = allManagedProperty.NameNormalized;
			val.NickNameExpansion = allManagedProperty.NicknameExpansion;
			val.NoWordBreaker = allManagedProperty.NoWordBreaker;
			val.UsePronunciationString = allManagedProperty.UsePronunciationString;
			val.MaxIndexSize = allManagedProperty.MaxCharactersInPropertyStoreIndex;
			val.MaxResultSize = allManagedProperty.MaxCharactersInPropertyStoreForRetrieval;
			val.Decimals = allManagedProperty.DecimalPlaces;
			val.RespectPriority = allManagedProperty.RespectPriority;
			val.RemoveDuplicates = allManagedProperty.RemoveDuplicates;
			val.HasMultipleValues = allManagedProperty.HasMultipleValues;
			val.MaxNumberOfValues = allManagedProperty.MaxNumberOfValues;
			val.ExtraProperties = allManagedProperty.ExtraProperties ?? string.Empty;
			val.FullTextIndex = allManagedProperty.FullTextIndex;
			val.Context = allManagedProperty.Context;
			val.UseAAMapping = allManagedProperty.UseAAMMapping;
			val.URLNormalization = allManagedProperty.URLNormalization;
			val.ResultFallback = ((allManagedProperty.ResultFallback > 0) ? FindPropertyName(allManagedProperty.ResultFallback, allManagedProperties) : null);
			val.EntityExtractorBitMap = allManagedProperty.EntityExtractorBitMap;
			val.IncludeInAlertSignature = allManagedProperty.IncludeInAlertSignature;
			val.IndexOptions = allManagedProperty.IndexOptions;
			val.SafeForAnonymous = allManagedProperty.SafeForAnonymous;
			val.ExpandSegments = allManagedProperty.ExpandSegments;
			val.LanguageNeutralWordBreaker = allManagedProperty.LanguageNeutralWordBreaker;
			list.Add((IIndexSystemField)(object)val);
		}
		return list;
	}

	private static IDictionary<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>> GenerateMappingsCount(Schema schema)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>> dictionary2 = new Dictionary<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>>();
		foreach (Mapping propertyMapping in schema.GetPropertyMappings())
		{
			if (!dictionary2.TryGetValue(propertyMapping.CrawledPropset, out var value))
			{
				value = new Dictionary<string, IList<ICrawledPropertyMapping>>();
				dictionary2.Add(propertyMapping.CrawledPropset, value);
			}
			if (!value.TryGetValue(propertyMapping.CrawledPropertyName, out var value2))
			{
				value2 = new List<ICrawledPropertyMapping>();
				value.Add(propertyMapping.CrawledPropertyName, value2);
			}
			if (!dictionary.ContainsKey(propertyMapping.ManagedPid))
			{
				dictionary[propertyMapping.ManagedPid] = 1;
			}
			else
			{
				dictionary[propertyMapping.ManagedPid]++;
			}
			IList<ICrawledPropertyMapping> list = value2;
			CrawledPropertyMapping val = new CrawledPropertyMapping();
			val.MappingPriority = dictionary[propertyMapping.ManagedPid] * 10;
			val.Pid = propertyMapping.ManagedPid;
			list.Add((ICrawledPropertyMapping)(object)val);
		}
		return dictionary2;
	}

	private static Dictionary<Guid, IList<ICrawledPropertyConfig>> BuildPropsetToCrawledPropertyMapping(Schema schema, IDictionary<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>> allMappings)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		Dictionary<Guid, IList<ICrawledPropertyConfig>> dictionary = new Dictionary<Guid, IList<ICrawledPropertyConfig>>();
		foreach (KeyValuePair<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>> allMapping in allMappings)
		{
			if (!dictionary.TryGetValue(allMapping.Key, out var value))
			{
				value = new List<ICrawledPropertyConfig>();
				dictionary.Add(allMapping.Key, value);
			}
			foreach (KeyValuePair<string, IList<ICrawledPropertyMapping>> item in allMapping.Value)
			{
				IList<ICrawledPropertyConfig> list = value;
				CrawledPropertyConfig val = new CrawledPropertyConfig();
				val.Name = item.Key;
				val.Mappings = item.Value.ToArray();
				list.Add((ICrawledPropertyConfig)(object)val);
			}
		}
		foreach (CrawledProperty locallyReferencedGlobalCrawledProperty in schema.Database.GetLocallyReferencedGlobalCrawledProperties(schema))
		{
			if (!dictionary.TryGetValue(locallyReferencedGlobalCrawledProperty.Propset, out var value2))
			{
				value2 = new List<ICrawledPropertyConfig>();
				dictionary.Add(locallyReferencedGlobalCrawledProperty.Propset, value2);
			}
			IList<ICrawledPropertyConfig> list2 = value2;
			CrawledPropertyConfig val2 = new CrawledPropertyConfig();
			val2.Name = locallyReferencedGlobalCrawledProperty.Name;
			val2.NameEnum = locallyReferencedGlobalCrawledProperty.IsNameEnum;
			val2.MapToContents = locallyReferencedGlobalCrawledProperty.IsMappedToContents;
			val2.Mappings = (ICrawledPropertyMapping[])(object)new ICrawledPropertyMapping[0];
			list2.Add((ICrawledPropertyConfig)(object)val2);
		}
		return dictionary;
	}

	private static IList<ICrawledPropertyCategory> CreateCategories(Schema schema, Dictionary<Guid, IList<ICrawledPropertyConfig>> propertiesInCategories, Dictionary<string, ICrawledPropertyCategory> propSets)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		List<ICrawledPropertyCategory> list = new List<ICrawledPropertyCategory>();
		foreach (Category value2 in schema.GetPropSets().Values)
		{
			if (value2.propsets.Count != 1)
			{
				continue;
			}
			CrawledPropertyCategory val = new CrawledPropertyCategory();
			val.Name = value2.Name;
			val.AutoCreateManaged = value2.AutoCreateNewManagedProperties;
			val.MapToContent = value2.MapToContents;
			val.Queryable = value2.Queryable;
			val.Searchable = value2.FullTextQueriable;
			val.Retrievable = value2.Retrievable;
			val.DiscoverNewProperties = value2.DiscoverNewProperties;
			val.MatchExistingManagedProperty = value2.MatchExistingManagedProperty;
			val.MatchIgnorePrefix = value2.MatchIgnorePrefix;
			val.MatchIgnoreSuffix = value2.MatchIgnoreSuffix;
			val.MaxIndexSize = value2.MaxIndexedStringLength;
			val.HasMultipleValues = value2.MultipleValues;
			CrawledPropertyCategory val2 = val;
			List<CrawledProperty> source = value2.GetAllCrawledProperties().ToList();
			foreach (Guid propset in value2.propsets)
			{
				CrawledPropertyCategory val3 = new CrawledPropertyCategory((ICrawledPropertyCategory)(object)val2);
				val3.PropSet = propset.ToString();
				val3.Properties = (ICrawledPropertyConfig[])(propertiesInCategories.TryGetValue(propset, out var value) ? ((Array)value.ToArray()) : ((Array)new ICrawledPropertyConfig[0]));
				CrawledPropertyCategory val4 = val3;
				List<ICrawledPropertyConfig> list2 = new List<ICrawledPropertyConfig>();
				Dictionary<string, ICrawledPropertyConfig> dictionary = new Dictionary<string, ICrawledPropertyConfig>(val4.Properties.ToDictionary((ICrawledPropertyConfig p) => p.Name));
				Guid currentPropSet = propset;
				foreach (CrawledProperty item in source.Where((CrawledProperty cp) => cp.Propset == currentPropSet))
				{
					if (!dictionary.ContainsKey(item.Name))
					{
						if (val4.MapToContent != item.IsMappedToContents || val4.AutoCreateManaged)
						{
							CrawledPropertyConfig val5 = new CrawledPropertyConfig();
							val5.Name = item.Name;
							val5.NameEnum = item.IsNameEnum;
							val5.MapToContents = item.IsMappedToContents;
							list2.Add((ICrawledPropertyConfig)(object)val5);
						}
					}
					else
					{
						((CrawledPropertyConfig)dictionary[item.Name]).NameEnum = item.IsNameEnum;
					}
				}
				if (list2.Count > 0)
				{
					val4.Properties = val4.Properties.Concat(list2).ToArray();
				}
				if (value2.AutoCreateNewManagedProperties)
				{
					propSets.Add(propset.ToString(), (ICrawledPropertyCategory)(object)val4);
				}
				list.Add((ICrawledPropertyCategory)(object)val4);
			}
		}
		return list;
	}

	private static IDictionary<int, IList<string>> CreateAliases(ManagedPropertyCollection managedProperties)
	{
		Dictionary<int, IList<string>> dictionary = new Dictionary<int, IList<string>>();
		foreach (ManagedPropertyAlias alias in managedProperties.Aliases)
		{
			if (!dictionary.TryGetValue(alias.ManagedPropertyPID, out var value))
			{
				value = new List<string>();
				dictionary.Add(alias.ManagedPropertyPID, value);
			}
			value.Add(alias.Name);
		}
		return dictionary;
	}

	public static IndexSystemSchema CreateFastServerSchema(Schema schema, GetTenantModels getTenantModels)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ManagedPropertyCollection allManagedProperties = schema.AllManagedProperties;
		IDictionary<int, IList<string>> aliases = CreateAliases(allManagedProperties);
		IList<IIndexSystemField> fields = GetFields(allManagedProperties, "FSIndex", aliases);
		IDictionary<Guid, IDictionary<string, IList<ICrawledPropertyMapping>>> allMappings = GenerateMappingsCount(schema);
		Dictionary<Guid, IList<ICrawledPropertyConfig>> propertiesInCategories = BuildPropsetToCrawledPropertyMapping(schema, allMappings);
		Dictionary<string, ICrawledPropertyCategory> dictionary = new Dictionary<string, ICrawledPropertyCategory>();
		IList<ICrawledPropertyCategory> source = CreateCategories(schema, propertiesInCategories, dictionary);
		IndexSystemSchema val = new IndexSystemSchema();
		val.Fields = fields.ToArray();
		val.CrawledPropertyCategories = source.ToArray();
		val.Tenants = getTenantModels(schema.Database, dictionary, "FSIndex");
		return val;
	}

	public static IndexSystemModel CreateModel(SearchIndexSystemInfo indexSystemInfo, IInternalSearchServiceApplication searchApplication, Func<IRankingDatabase> createRankingDatabase, bool maintainSnapshots, bool pause, Schema schema)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (searchApplication == null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		IndexSystemModel val = new IndexSystemModel();
		val.Name = indexSystemInfo.IndexSystemName;
		val.Ordinal = indexSystemInfo.Ordinal;
		val.Paused = pause;
		val.MaintainSnapshots = maintainSnapshots;
		val.LastUpdated = schema.LastChangeTime.Ticks;
		IndexSystemModel val2 = val;
		if ((int)indexSystemInfo.Type == 2)
		{
			val2.Schema = (IIndexSystemSchema)new IndexSystemSchema();
			AddGraphServerIndex(val2);
			return val2;
		}
		AddFastServerIndex(val2, searchApplication, indexSystemInfo);
		IRankingDatabase rankingDatabase = createRankingDatabase();
		List<IRankingModel> list = new List<IRankingModel>(val2.RankingModels);
		list.AddRange(rankingDatabase.GetAllRankingModelsForCeres());
		val2.RankingModels = list.ToArray();
		return val2;
	}

	private static string FindPropertyName(int pid, ManagedPropertyCollection managedProperties)
	{
		IDictionary<int, ManagedProperty> managedPropertiesIdDictionary = managedProperties.managedPropertiesIdDictionary;
		if (!managedPropertiesIdDictionary.TryGetValue(pid, out var value))
		{
			return null;
		}
		return value.Name;
	}

	private static IndexSystemSortableType ConvertSortableType(ManagedProperty managedProperty)
	{
		if (managedProperty.Sortable)
		{
			if (managedProperty.SortableType != SortableType.Latent)
			{
				return (IndexSystemSortableType)1;
			}
			return (IndexSystemSortableType)2;
		}
		return (IndexSystemSortableType)0;
	}

	internal static IndexSystemFieldType ConvertType(ManagedDataType omType)
	{
		return (IndexSystemFieldType)(omType switch
		{
			ManagedDataType.Binary => 7, 
			ManagedDataType.DateTime => 5, 
			ManagedDataType.Decimal => 4, 
			ManagedDataType.Integer => 2, 
			ManagedDataType.Text => 1, 
			ManagedDataType.YesNo => 6, 
			ManagedDataType.Double => 3, 
			_ => 0, 
		});
	}

	private static IndexSystemRefinerConfig ConvertRefinerConfig(ManagedProperty property)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (property == null || !property.Refinable)
		{
			return null;
		}
		RefinerConfiguration refinerConfiguration = property.RefinerConfiguration;
		IndexSystemRefinerConfig val = new IndexSystemRefinerConfig();
		val.CutoffMaxBuckets = refinerConfiguration.CutoffMaxBuckets;
		val.Divisor = refinerConfiguration.Divisor;
		val.Intervals = refinerConfiguration.Intervals;
		val.Resolution = refinerConfiguration.Resolution;
		IndexSystemRefinerConfig val2 = val;
		switch (refinerConfiguration.Type)
		{
		case RefinerType.Deep:
			val2.Type = (IndexSystemRefinerType)0;
			break;
		case RefinerType.Latent:
			val2.Type = (IndexSystemRefinerType)1;
			break;
		case RefinerType.Shallow:
			val2.Type = (IndexSystemRefinerType)2;
			break;
		}
		switch (refinerConfiguration.Anchoring)
		{
		case RefinerAnchoring.Auto:
			val2.Anchoring = (IndexSystemRefinerAnchoring)0;
			break;
		case RefinerAnchoring.None:
			val2.Anchoring = (IndexSystemRefinerAnchoring)1;
			break;
		case RefinerAnchoring.Complete:
			val2.Anchoring = (IndexSystemRefinerAnchoring)2;
			break;
		case RefinerAnchoring.Prefix:
			val2.Anchoring = (IndexSystemRefinerAnchoring)3;
			break;
		case RefinerAnchoring.Suffix:
			val2.Anchoring = (IndexSystemRefinerAnchoring)4;
			break;
		}
		return val2;
	}
}
