using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class TenantModelGenerator
{
	private sealed class OverrideAccumulator<T>
	{
		private readonly IList<T> values = new List<T>();

		public T[] Config => values.ToArray();

		public void Add(T value)
		{
			values.Add(value);
		}
	}

	private sealed class ConfigStructure
	{
		private readonly IDictionary<Guid, IDictionary<Guid, int>> tenantSchemas = new Dictionary<Guid, IDictionary<Guid, int>>();

		private readonly Func<int, IDictionary<Guid, int>> emptyTenantOverride = (int overrideId) => new Dictionary<Guid, int> { 
		{
			Guid.Empty,
			overrideId
		} };

		private int nextOverrideId;

		private readonly IDictionary<int, OverrideAccumulator<ICrawledProperty>> crawledPropertyOverrides = new Dictionary<int, OverrideAccumulator<ICrawledProperty>>();

		private readonly IDictionary<int, OverrideAccumulator<IPropertyMapping>> propertyMappingsOverrides = new Dictionary<int, OverrideAccumulator<IPropertyMapping>>();

		private readonly IDictionary<int, OverrideAccumulator<IIndexSystemField>> fieldsOverrides = new Dictionary<int, OverrideAccumulator<IIndexSystemField>>();

		private readonly IDictionary<int, OverrideAccumulator<IAlias>> aliasOverrides = new Dictionary<int, OverrideAccumulator<IAlias>>();

		private readonly IDictionary<int, OverrideAccumulator<IOverride>> managedPropertyOverrides = new Dictionary<int, OverrideAccumulator<IOverride>>();

		public IEnumerable<Guid> TenantIdentifiers => tenantSchemas.Keys;

		private int GetOverrideId(Guid tenantId, Guid siteCollection)
		{
			if (!tenantSchemas.TryGetValue(tenantId, out var value))
			{
				value = emptyTenantOverride(nextOverrideId++);
				tenantSchemas.Add(tenantId, value);
			}
			if (!value.TryGetValue(siteCollection, out var value2))
			{
				value2 = nextOverrideId++;
				value.Add(siteCollection, value2);
			}
			return value2;
		}

		private OverrideAccumulator<T> GetOverrideArray<T>(Guid tenantId, Guid siteCollection, IDictionary<int, OverrideAccumulator<T>> overrides)
		{
			int overrideId = GetOverrideId(tenantId, siteCollection);
			if (!overrides.TryGetValue(overrideId, out var value))
			{
				value = new OverrideAccumulator<T>();
				overrides.Add(overrideId, value);
			}
			return value;
		}

		public OverrideAccumulator<ICrawledProperty> GetCrawledProperty(Guid tenantId, Guid siteCollection)
		{
			return GetOverrideArray(tenantId, siteCollection, crawledPropertyOverrides);
		}

		public OverrideAccumulator<IPropertyMapping> GetMappings(Guid tenantId, Guid siteCollection)
		{
			return GetOverrideArray(tenantId, siteCollection, propertyMappingsOverrides);
		}

		public OverrideAccumulator<IIndexSystemField> GetFields(Guid tenantId, Guid siteCollection)
		{
			return GetOverrideArray(tenantId, siteCollection, fieldsOverrides);
		}

		public OverrideAccumulator<IAlias> GetAliases(Guid tenantId, Guid siteCollection)
		{
			return GetOverrideArray(tenantId, siteCollection, aliasOverrides);
		}

		public OverrideAccumulator<IOverride> GetOverrides(Guid tenantId, Guid siteCollection)
		{
			return GetOverrideArray(tenantId, siteCollection, managedPropertyOverrides);
		}

		public IEnumerable<Guid> GetSiteCollections(Guid tenantId)
		{
			if (!tenantSchemas.TryGetValue(tenantId, out var value))
			{
				return Enumerable.Empty<Guid>();
			}
			return value.Keys.Where((Guid g) => g != Guid.Empty);
		}
	}

	private abstract class OverrideBase
	{
		public Guid TenantId { get; set; }

		public Guid SiteCollectionId { get; set; }
	}

	private sealed class CrawledPropertyOverride : OverrideBase, ICrawledProperty, ICrawledPropertyConfig
	{
		internal int CrawledPropertyId { get; set; }

		public string Name { get; set; }

		public string Category { get; set; }

		public bool MapToContents { get; set; }

		public ICrawledPropertyMapping[] Mappings { get; set; }

		public bool NameEnum { get; set; }
	}

	private sealed class CrawledPropertyMappingOverride : ICrawledPropertyMapping
	{
		public int MappingPriority { get; set; }

		public int Pid { get; set; }
	}

	private sealed class IndexFieldOverride : OverrideBase, IIndexSystemField
	{
		internal int SchemaId { get; set; }

		internal int ResultFallbackPid { get; set; }

		public string Name { get; set; }

		public int Pid { get; set; }

		public string[] Indexes { get; set; }

		public IndexSystemFieldType Type { get; set; }

		public int Decimals { get; set; }

		public long Flags { get; set; }

		public IIndexSystemRefinerConfig Refiner { get; set; }

		public IndexSystemSortableType Sortable { get; set; }

		public string[] Aliases { get; set; }

		public string UpdateGroup { get; set; }

		public int MaxIndexSize { get; set; }

		public int MaxUniqueTokens { get; set; }

		public int MaxResultSize { get; set; }

		public int MaxNumberOfValues { get; set; }

		public string ExtraProperties { get; set; }

		public string FullTextIndex { get; set; }

		public int Context { get; set; }

		public string ResultFallback { get; set; }

		public int EntityExtractorBitMap { get; set; }

		public int IndexOptions { get; set; }
	}

	private sealed class MappingOverride : OverrideBase, IPropertyMapping, ICrawledPropertyMapping
	{
		public int MappingPriority { get; set; }

		public int Pid { get; set; }

		public string Category { get; set; }

		public string CrawledProperty { get; set; }
	}

	private sealed class AliasOverride : OverrideBase, IAlias
	{
		public int Pid { get; set; }

		public string Name { get; set; }
	}

	private sealed class ManagedPropertyOverride : OverrideBase, IOverride
	{
		public int Pid { get; set; }

		public string Name { get; set; }

		public bool OverrideMappings { get; set; }

		public bool OverrideAliases { get; set; }

		public long FlagMask { get; set; }

		public long Flags { get; set; }

		public int EntityExtractorBitMapMask { get; set; }

		public int EntityExtractorBitMap { get; set; }

		public string ExtraProperties { get; set; }
	}

	private sealed class Site : OverrideBase
	{
		public Guid UniqueIdentifier { get; set; }
	}

	private sealed class MappingEquator : IEqualityComparer<IPropertyMapping>
	{
		public bool Equals(IPropertyMapping x, IPropertyMapping y)
		{
			if (x.Category == y.Category)
			{
				return x.CrawledProperty == y.CrawledProperty;
			}
			return false;
		}

		public int GetHashCode(IPropertyMapping obj)
		{
			return (7 * obj.Category.GetHashCode()) ^ (13 * obj.CrawledProperty.GetHashCode());
		}
	}

	private abstract class SchemaOwnerBase : ISchemaOwner
	{
		public int SchemaId { get; set; }

		public ICrawledProperty[] CrawledProperties { get; set; }

		public IPropertyMapping[] Mappings { get; set; }

		public IIndexSystemField[] Fields { get; set; }

		public IAlias[] Aliases { get; set; }

		public IOverride[] Overrides { get; set; }

		protected SchemaOwnerBase(int schemaId)
		{
			SchemaId = schemaId;
		}
	}

	private sealed class SiteCollectionConfig : SchemaOwnerBase, ISiteCollection, ISchemaOwner
	{
		public string SiteCollectionId { get; private set; }

		public SiteCollectionConfig(Guid siteCollectionId, int schemaId)
			: base(schemaId)
		{
			SiteCollectionId = siteCollectionId.ToString();
		}
	}

	private sealed class TenantConfig : SchemaOwnerBase, ITenant, ISchemaOwner
	{
		public string TenantId { get; private set; }

		public ISiteCollection[] SiteCollections { get; private set; }

		public TenantConfig(Guid tenantId, ISiteCollection[] siteCollections, int schemaId)
			: base(schemaId)
		{
			TenantId = tenantId.ToString();
			SiteCollections = siteCollections;
		}
	}

	private sealed class SchemaOwnerLookup
	{
		private struct SiteCollection
		{
			public readonly int SchemaId;

			public readonly int OwnerSchemaId;

			public readonly Guid OwnerTenantId;

			public SiteCollection(int schemaId, int ownerSchemaId, Guid ownerTenantId)
			{
				SchemaId = schemaId;
				OwnerSchemaId = ownerSchemaId;
				OwnerTenantId = ownerTenantId;
			}
		}

		private const string GetAllTenants = "SELECT TenantId, SchemaId FROM [dbo].[MSSTenant]";

		private const string GetAllSiteCollections = "\r\n                SELECT sc.SiteCollectionId AS SiteCollectionId, \r\n                    sc.SchemaId AS SchemaId,\r\n                    sc.TenantId AS OwnerTenantId, \r\n                    t.SchemaId AS OwnerSchemaId\r\n                FROM [dbo].[MSSSiteCollection] AS sc\r\n                LEFT OUTER JOIN [dbo].[MSSTenant] AS t ON sc.TenantId = t.TenantId";

		private readonly ISchemaDatabase database;

		private readonly Dictionary<Guid, int> tenants = new Dictionary<Guid, int>();

		private readonly Dictionary<Guid, SiteCollection> siteCollections = new Dictionary<Guid, SiteCollection>();

		public SchemaOwnerLookup(ISchemaDatabase database)
		{
			this.database = database;
			PopulateTenants();
			PopulateSiteCollections();
		}

		private void PopulateSiteCollections()
		{
			using SqlCommand command = new SqlCommand("\r\n                SELECT sc.SiteCollectionId AS SiteCollectionId, \r\n                    sc.SchemaId AS SchemaId,\r\n                    sc.TenantId AS OwnerTenantId, \r\n                    t.SchemaId AS OwnerSchemaId\r\n                FROM [dbo].[MSSSiteCollection] AS sc\r\n                LEFT OUTER JOIN [dbo].[MSSTenant] AS t ON sc.TenantId = t.TenantId");
			using IDataReader dataReader = database.SqlConfig.ExecuteReader(command);
			int ordinal = dataReader.GetOrdinal("SiteCollectionId");
			int ordinal2 = dataReader.GetOrdinal("SchemaId");
			int ordinal3 = dataReader.GetOrdinal("OwnerTenantId");
			int ordinal4 = dataReader.GetOrdinal("OwnerSchemaId");
			while (dataReader.Read())
			{
				Guid guid = dataReader.GetGuid(ordinal);
				int @int = dataReader.GetInt32(ordinal2);
				Guid ownerTenantId = Guid.Empty;
				if (!dataReader.IsDBNull(ordinal3))
				{
					ownerTenantId = dataReader.GetGuid(ordinal3);
				}
				int ownerSchemaId = -1;
				if (!dataReader.IsDBNull(ordinal4))
				{
					ownerSchemaId = dataReader.GetInt32(ordinal4);
				}
				siteCollections.Add(guid, new SiteCollection(@int, ownerSchemaId, ownerTenantId));
			}
		}

		private void PopulateTenants()
		{
			using SqlCommand command = new SqlCommand("SELECT TenantId, SchemaId FROM [dbo].[MSSTenant]");
			using IDataReader dataReader = database.SqlConfig.ExecuteReader(command);
			int ordinal = dataReader.GetOrdinal("TenantId");
			int ordinal2 = dataReader.GetOrdinal("SchemaId");
			while (dataReader.Read())
			{
				Guid guid = dataReader.GetGuid(ordinal);
				int @int = dataReader.GetInt32(ordinal2);
				tenants.Add(guid, @int);
			}
		}

		public int GetSchemaIdByTenantId(Guid tenantId)
		{
			if (tenants.TryGetValue(tenantId, out var value))
			{
				return value;
			}
			ULS.SendTraceTag(2888470u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Did not find tenant {0} in dictionary. Running query against database instead.", tenantId);
			return database.GetSchemaIdByTenantId(tenantId);
		}

		public int GetSchemaIdBySiteCollectionId(Guid siteCollectionId, out int ownerSchemaId, out Guid ownerTenantId)
		{
			if (siteCollections.TryGetValue(siteCollectionId, out var value))
			{
				ownerSchemaId = value.OwnerSchemaId;
				ownerTenantId = value.OwnerTenantId;
				return value.SchemaId;
			}
			ULS.SendTraceTag(2888471u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Did not find site collection {0} in dictionary. Running query against database instead.", siteCollectionId);
			return database.GetSchemaIdBySiteCollectionId(siteCollectionId, out ownerSchemaId, out ownerTenantId);
		}
	}

	public static ITenant[] GetTenantModels(ISchemaDatabase schemaDatabase, IDictionary<string, ICrawledPropertyCategory> categories, string indexName)
	{
		ConfigStructure structure = new ConfigStructure();
		AddCrawledProperties(structure, schemaDatabase);
		AddIndexFields(structure, schemaDatabase, indexName);
		AddPropertyMappings(structure, schemaDatabase);
		AddAliases(structure, schemaDatabase);
		AddManagedPropertyOverrides(structure, schemaDatabase);
		SchemaOwnerLookup schemaOwnerLookup = new SchemaOwnerLookup(schemaDatabase);
		return GenerateTenantConfigs(structure, categories, schemaOwnerLookup);
	}

	private static IEnumerable<T> RetrieveFromDatabase<T>(ISchemaDatabase database, string commandName, Func<IDataReader, T> fromRowFunction)
	{
		List<T> list = new List<T>();
		SqlCommand sqlCommand = new SqlCommand(commandName);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlCommand command = sqlCommand;
		using IDataReader dataReader = database.SqlConfig.ExecuteReader(command);
		try
		{
			while (dataReader.Read())
			{
				list.Add(fromRowFunction(dataReader));
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	private static T GetDBValue<T>(IDataRecord record, string key, T ifNull = default(T))
	{
		int ordinal = record.GetOrdinal(key);
		if (record.IsDBNull(ordinal))
		{
			return ifNull;
		}
		return (T)record[ordinal];
	}

	private static void PopulateOverrideFieldsFromRow(IDataRecord record, OverrideBase overrideBase)
	{
		object obj = record["TenantId"];
		overrideBase.TenantId = ((obj != null && obj != DBNull.Value) ? ((Guid)obj) : Guid.Empty);
		object obj2 = record["SiteCollectionId"];
		overrideBase.SiteCollectionId = ((obj2 != null && obj2 != DBNull.Value) ? ((Guid)obj2) : Guid.Empty);
	}

	private static IEnumerable<CrawledPropertyOverride> OverrideCrawledProperties(ISchemaDatabase database)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		string cmdText = "\r\n    SELECT \r\n        CASE WHEN t.TenantId IS NOT NULL THEN t.TenantId ELSE s.TenantId END AS TenantId,\r\n        s.SiteCollectionId AS SiteCollectionId,\r\n        cp.CrawledPropertyId AS CrawledPropertyId,\r\n        cp.Propset AS Propset,\r\n        cp.PropertyName AS PropertyName,\r\n        cp.PropertyNameIsEnum AS PropertyNameIsEnum,\r\n        cp.IsMappedToContent AS IsMappedToContent,\r\n        m.PID AS PID,\r\n        m.MappingOrder AS MappingOrder,\r\n        m.SchemaId AS MappingSchemaId,\r\n        t.SchemaId AS TenantSchemaId\r\n    FROM dbo.MSSCrawledProperties AS cp\r\n    JOIN dbo.MSSCrawledPropCategory AS cat\r\n        ON cp.Propset = cat.Propset\r\n    LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings m\r\n        ON cp.CrawledPropertyId = m.CrawledPropertyId\r\n    LEFT OUTER JOIN dbo.MSSTenant AS t\r\n        ON cp.SchemaId = t.SchemaId\r\n    LEFT OUTER JOIN dbo.MSSSiteCollection AS s\r\n        ON cp.SchemaId = s.SchemaId\r\n    WHERE cp.SchemaId != 0\r\n    AND (cp.IsMappedToContent != cat.MapToContents\r\n         OR cat.FullTextQueriable = 1 \r\n         OR cat.Queryable = 1\r\n         OR cat.Retrievable = 1\r\n         OR m.CrawledPropertyId IS NOT NULL)\r\n";
		Dictionary<int, CrawledPropertyOverride> dictionary = new Dictionary<int, CrawledPropertyOverride>();
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		SqlCommand command = sqlCommand;
		using (IDataReader dataReader = database.SqlConfig.ExecuteReader(command))
		{
			try
			{
				while (dataReader.Read())
				{
					int dBValue = GetDBValue(dataReader, "CrawledPropertyId", 0);
					if (!dictionary.TryGetValue(dBValue, out var value))
					{
						CrawledPropertyOverride crawledPropertyOverride = new CrawledPropertyOverride();
						crawledPropertyOverride.CrawledPropertyId = dBValue;
						crawledPropertyOverride.Category = GetDBValue<Guid>(dataReader, "Propset").ToString();
						crawledPropertyOverride.Name = GetDBValue<string>(dataReader, "PropertyName");
						crawledPropertyOverride.NameEnum = GetDBValue(dataReader, "PropertyNameIsEnum", ifNull: false);
						crawledPropertyOverride.MapToContents = GetDBValue(dataReader, "IsMappedToContent", ifNull: false);
						value = (dictionary[dBValue] = crawledPropertyOverride);
					}
					int dBValue2 = GetDBValue(dataReader, "PID", 0);
					int dBValue3 = GetDBValue(dataReader, "TenantSchemaId", 0);
					int dBValue4 = GetDBValue(dataReader, "MappingSchemaId", 0);
					if (dBValue2 > 0 && dBValue3 == dBValue4)
					{
						CrawledPropertyMapping val = new CrawledPropertyMapping();
						val.Pid = dBValue2;
						val.MappingPriority = GetDBValue(dataReader, "MappingOrder", 0);
						CrawledPropertyMapping val2 = val;
						value.Mappings = (ICrawledPropertyMapping[])((value.Mappings == null) ? ((Array)new ICrawledPropertyMapping[1] { (ICrawledPropertyMapping)val2 }) : ((Array)value.Mappings.Concat((IEnumerable<ICrawledPropertyMapping>)(object)new CrawledPropertyMapping[1] { val2 }).ToArray()));
					}
					PopulateOverrideFieldsFromRow(dataReader, value);
				}
			}
			finally
			{
				dataReader.Close();
			}
		}
		return dictionary.Values;
	}

	private static IEnumerable<IndexFieldOverride> OverrideIndexFields(ISchemaDatabase database, string indexName)
	{
		IEnumerable<IndexFieldOverride> enumerable = RetrieveFromDatabase(database, "proc_MSS_GetSpecificManagedProperties", IndexFieldFromRow);
		foreach (IndexFieldOverride item in enumerable)
		{
			PopulateIndexFieldFallback(database, item);
			PopulateIndexes(item, indexName);
		}
		return enumerable;
	}

	private static void PopulateIndexes(IndexFieldOverride field, string indexName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (field.Refiner != null || (int)field.Sortable == 1 || FlagHelpers.Searchable((IIndexSystemField)(object)field) || FlagHelpers.Queryable((IIndexSystemField)(object)field) || FlagHelpers.Retrievable((IIndexSystemField)(object)field))
		{
			field.Indexes = new string[1] { indexName };
		}
	}

	private static void PopulateIndexFieldFallback(ISchemaDatabase database, IndexFieldOverride field)
	{
		if (field.ResultFallbackPid <= 0)
		{
			return;
		}
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetFallbackProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlCommand sqlCommand2 = sqlCommand;
		sqlCommand2.Parameters.Add("PID", SqlDbType.Int).Value = field.ResultFallbackPid;
		sqlCommand2.Parameters.Add("SchemaId", SqlDbType.Int).Value = field.SchemaId;
		using IDataReader dataReader = database.SqlConfig.ExecuteReader(sqlCommand2);
		try
		{
			if (dataReader.Read())
			{
				field.ResultFallback = GetDBValue<string>(dataReader, "Name");
			}
		}
		finally
		{
			dataReader.Close();
		}
	}

	private static IndexFieldOverride IndexFieldFromRow(IDataRecord record)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		IndexFieldOverride indexFieldOverride = new IndexFieldOverride();
		indexFieldOverride.SchemaId = GetDBValue(record, "SchemaId", 0);
		indexFieldOverride.Name = GetDBValue<string>(record, "FriendlyName");
		indexFieldOverride.Pid = GetDBValue(record, "PID", 0);
		indexFieldOverride.Type = IndexSystemModelGenerator.ConvertType(GetDBValue(record, "ManagedType", ManagedDataType.Unsupported));
		indexFieldOverride.Context = GetDBValue(record, "Context", (short)0);
		FlagHelpers.SetSearchable((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "FullTextQueriable", ifNull: false));
		FlagHelpers.SetRetrievable((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "Retrievable", ifNull: false));
		FlagHelpers.SetQueryable((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "Queryable", ifNull: false) || GetDBValue(record, "Scoped", ifNull: false) || GetDBValue(record, "Refinable", ifNull: false));
		indexFieldOverride.Sortable = (IndexSystemSortableType)(GetDBValue(record, "Sortable", ifNull: false) ? 1 : 0);
		FlagHelpers.SetRespectPriority((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "RespectPriority", ifNull: false));
		FlagHelpers.SetRemoveDuplicates((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "RemoveDuplicates", ifNull: false));
		FlagHelpers.SetHasMultipleValues((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "HasMultipleValues", ifNull: false));
		FlagHelpers.SetNoWordBreaker((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "NoWordBreaker", ifNull: false));
		FlagHelpers.SetNameNormalized((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "NameNormalized", ifNull: false));
		FlagHelpers.SetTokenNormalization((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "TokenNormalization", ifNull: false));
		FlagHelpers.SetUsePronunciationString((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "Pronunciation", ifNull: false));
		FlagHelpers.SetNickNameExpansion((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "NicknameExpansion", ifNull: false));
		FlagHelpers.SetUseAAMapping((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "Mapped", ifNull: false));
		FlagHelpers.SetURLNormalization((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "URLNormalization", ifNull: false));
		FlagHelpers.SetIncludeInAlertSignature((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "IncludeInAlertSignature", ifNull: false));
		FlagHelpers.SetSafeForAnonymous((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "SafeForAnonymous", ifNull: false));
		FlagHelpers.SetExpandSegments((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "ExpandSegments", ifNull: false));
		FlagHelpers.SetLanguageNeutralWordBreaker((IIndexSystemField)(object)indexFieldOverride, GetDBValue(record, "LanguageNeutralWordBreaker", ifNull: false));
		indexFieldOverride.MaxIndexSize = GetDBValue(record, "MaxIndexedStringLength", 0);
		indexFieldOverride.MaxResultSize = GetDBValue(record, "MaxRetrievalLength", 0);
		indexFieldOverride.MaxNumberOfValues = GetDBValue(record, "MaxNumberOfValues", 0);
		indexFieldOverride.FullTextIndex = GetDBValue<string>(record, "FullTextIndex");
		indexFieldOverride.UpdateGroup = GetDBValue<string>(record, "UpdateGroup");
		indexFieldOverride.ExtraProperties = GetDBValue<string>(record, "ExtraProperties");
		indexFieldOverride.EntityExtractorBitMap = GetDBValue(record, "EntityExtractorBitMap", 0);
		indexFieldOverride.IndexOptions = GetDBValue(record, "IndexOptions", 0);
		if (GetDBValue(record, "Refinable", ifNull: false))
		{
			IndexSystemRefinerConfig val = new IndexSystemRefinerConfig();
			val.CutoffMaxBuckets = GetDBValue(record, "RefinerCutoffMaxBuckets", 0);
			val.Divisor = GetDBValue(record, "RefinerDivisor", 0);
			val.Intervals = GetDBValue(record, "RefinerIntervals", 0);
			val.Resolution = GetDBValue(record, "RefinerIntervals", 0);
			val.Type = (IndexSystemRefinerType)0;
			IndexSystemRefinerConfig val2 = val;
			switch (GetDBValue(record, "RefinerType", RefinerType.Deep))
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
			default:
				throw new ArgumentException("RefinerType should be deep, latent or shallow.");
			}
			switch (GetDBValue(record, "RefinerAnchoring", RefinerAnchoring.Auto))
			{
			case RefinerAnchoring.Auto:
				val2.Anchoring = (IndexSystemRefinerAnchoring)0;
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
			indexFieldOverride.Refiner = (IIndexSystemRefinerConfig)(object)val2;
		}
		PopulateOverrideFieldsFromRow(record, indexFieldOverride);
		return indexFieldOverride;
	}

	private static IEnumerable<MappingOverride> OverrideMappings(ISchemaDatabase database)
	{
		return RetrieveFromDatabase(database, "proc_MSS_GetCrawledPropertyMappingOverrides", MappingOverrideFromRow);
	}

	private static MappingOverride MappingOverrideFromRow(IDataRecord record)
	{
		MappingOverride mappingOverride = new MappingOverride();
		mappingOverride.CrawledProperty = GetDBValue<string>(record, "CrawledProperty");
		mappingOverride.MappingPriority = GetDBValue(record, "MappingOrder", 0);
		mappingOverride.Category = GetDBValue<Guid>(record, "PropSet").ToString();
		mappingOverride.Pid = GetDBValue(record, "PID", 0);
		MappingOverride mappingOverride2 = mappingOverride;
		PopulateOverrideFieldsFromRow(record, mappingOverride2);
		return mappingOverride2;
	}

	private static IEnumerable<AliasOverride> OverrideAliases(ISchemaDatabase database)
	{
		return RetrieveFromDatabase(database, "dbo.proc_MSS_GetOverrideAliases", CreateAliasFromRow);
	}

	private static AliasOverride CreateAliasFromRow(IDataRecord record)
	{
		AliasOverride aliasOverride = new AliasOverride();
		aliasOverride.Name = GetDBValue<string>(record, "Alias");
		aliasOverride.Pid = GetDBValue(record, "PID", 0);
		AliasOverride aliasOverride2 = aliasOverride;
		PopulateOverrideFieldsFromRow(record, aliasOverride2);
		return aliasOverride2;
	}

	private static IEnumerable<ManagedPropertyOverride> OverrideManagedProperties(ISchemaDatabase database)
	{
		return RetrieveFromDatabase(database, "proc_MSS_GetManagedPropertyOverrides", ManagedPropertyOverrideFromRow);
	}

	private static ManagedPropertyOverride ManagedPropertyOverrideFromRow(IDataRecord record)
	{
		ManagedPropertyOverride managedPropertyOverride = new ManagedPropertyOverride();
		managedPropertyOverride.Pid = GetDBValue(record, "PID", 0);
		managedPropertyOverride.Name = GetDBValue<string>(record, "Name");
		managedPropertyOverride.OverrideMappings = GetDBValue(record, "MappingsOverridden", ifNull: false);
		managedPropertyOverride.OverrideAliases = GetDBValue(record, "AliasesOverridden", ifNull: false);
		managedPropertyOverride.EntityExtractorBitMapMask = GetDBValue(record, "EntityExtractorBitMapMask", 0);
		managedPropertyOverride.EntityExtractorBitMap = GetDBValue(record, "EntityExtractorBitMap", 0);
		managedPropertyOverride.ExtraProperties = GetDBValue<string>(record, "ExtraProperties");
		ManagedPropertyOverride managedPropertyOverride2 = managedPropertyOverride;
		FlagHelpers.SetTokenNormalization((IOverride)(object)managedPropertyOverride2, GetDBValue<bool?>(record, "Normalization"));
		PopulateOverrideFieldsFromRow(record, managedPropertyOverride2);
		return managedPropertyOverride2;
	}

	private static void AddCrawledProperties(ConfigStructure structure, ISchemaDatabase database)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		foreach (CrawledPropertyOverride item in OverrideCrawledProperties(database))
		{
			structure.GetCrawledProperty(item.TenantId, item.SiteCollectionId).Add((ICrawledProperty)new CrawledProperty((ICrawledProperty)(object)item));
		}
	}

	private static void AddIndexFields(ConfigStructure structure, ISchemaDatabase database, string indexName)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		IEnumerable<IndexFieldOverride> enumerable = OverrideIndexFields(database, indexName);
		foreach (IndexFieldOverride item in enumerable)
		{
			OverrideAccumulator<IIndexSystemField> fields = structure.GetFields(item.TenantId, item.SiteCollectionId);
			IndexSystemField value = new IndexSystemField((IIndexSystemField)(object)item);
			fields.Add((IIndexSystemField)(object)value);
		}
	}

	private static void AddPropertyMappings(ConfigStructure structure, ISchemaDatabase database)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		foreach (MappingOverride item in OverrideMappings(database))
		{
			structure.GetMappings(item.TenantId, item.SiteCollectionId).Add((IPropertyMapping)new PropertyMapping((IPropertyMapping)(object)item));
		}
	}

	private static void AddAliases(ConfigStructure structure, ISchemaDatabase database)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		foreach (AliasOverride item in OverrideAliases(database))
		{
			structure.GetAliases(item.TenantId, item.SiteCollectionId).Add((IAlias)new Alias((IAlias)(object)item));
		}
	}

	private static void AddManagedPropertyOverrides(ConfigStructure structure, ISchemaDatabase database)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		foreach (ManagedPropertyOverride item in OverrideManagedProperties(database))
		{
			structure.GetOverrides(item.TenantId, item.SiteCollectionId).Add((IOverride)new Override((IOverride)(object)item));
		}
	}

	private static ITenant[] GenerateTenantConfigs(ConfigStructure structure, IDictionary<string, ICrawledPropertyCategory> categories, SchemaOwnerLookup schemaOwnerLookup)
	{
		List<ITenant> list = new List<ITenant>();
		List<ISiteCollection> list2 = new List<ISiteCollection>();
		foreach (Guid tenantIdentifier in structure.TenantIdentifiers)
		{
			list2.Clear();
			ISet<IPropertyMapping> set = new HashSet<IPropertyMapping>(new MappingEquator());
			foreach (Guid siteCollection in structure.GetSiteCollections(tenantIdentifier))
			{
				int ownerSchemaId;
				Guid ownerTenantId;
				int schemaIdBySiteCollectionId = schemaOwnerLookup.GetSchemaIdBySiteCollectionId(siteCollection, out ownerSchemaId, out ownerTenantId);
				list2.Add(GenerateSiteCollectionConfig(structure, tenantIdentifier, siteCollection, schemaIdBySiteCollectionId, categories, out var mappedProperties));
				set.UnionWith(mappedProperties);
			}
			list.Add(GenerateTenantConfig(structure, tenantIdentifier, schemaOwnerLookup.GetSchemaIdByTenantId(tenantIdentifier), list2.ToArray(), categories, set));
		}
		return list.ToArray();
	}

	private static ITenant GenerateTenantConfig(ConfigStructure structure, Guid tenantId, int schemaId, ISiteCollection[] siteCollections, IDictionary<string, ICrawledPropertyCategory> categories, ISet<IPropertyMapping> siteCollectionMappedCrawlpedProperties)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		TenantConfig tenantConfig = new TenantConfig(tenantId, siteCollections, schemaId);
		PopulateOverrides(structure, tenantId, Guid.Empty, tenantConfig);
		FilterCrawledProperties(tenantConfig, siteCollectionMappedCrawlpedProperties, categories);
		return (ITenant)new Tenant((ITenant)(object)tenantConfig);
	}

	private static ISiteCollection GenerateSiteCollectionConfig(ConfigStructure structure, Guid tenantId, Guid siteCollectionId, int schemaId, IDictionary<string, ICrawledPropertyCategory> categories, out ISet<IPropertyMapping> mappedProperties)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SiteCollectionConfig siteCollectionConfig = new SiteCollectionConfig(siteCollectionId, schemaId);
		PopulateOverrides(structure, tenantId, siteCollectionId, siteCollectionConfig);
		FilterCrawledProperties(siteCollectionConfig, categories, out mappedProperties);
		return (ISiteCollection)new SiteCollection((ISiteCollection)(object)siteCollectionConfig);
	}

	private static void FilterCrawledProperties(SiteCollectionConfig siteCollection, IDictionary<string, ICrawledPropertyCategory> categories, out ISet<IPropertyMapping> mappedProperties)
	{
		mappedProperties = new HashSet<IPropertyMapping>(new MappingEquator());
		IPropertyMapping[] mappings = siteCollection.Mappings;
		foreach (IPropertyMapping item in mappings)
		{
			mappedProperties.Add(item);
		}
		List<ICrawledProperty> list = FilterProperties(siteCollection.CrawledProperties, mappedProperties, categories);
		siteCollection.CrawledProperties = list.ToArray();
	}

	private static void FilterCrawledProperties(TenantConfig tenant, ISet<IPropertyMapping> siteCollectionMappedCrawlpedProperties, IDictionary<string, ICrawledPropertyCategory> categories)
	{
		ISet<IPropertyMapping> set = new HashSet<IPropertyMapping>(siteCollectionMappedCrawlpedProperties, new MappingEquator());
		IPropertyMapping[] mappings = tenant.Mappings;
		foreach (IPropertyMapping item in mappings)
		{
			set.Add(item);
		}
		List<ICrawledProperty> list = FilterProperties(tenant.CrawledProperties, set, categories);
		tenant.CrawledProperties = list.ToArray();
	}

	private static List<ICrawledProperty> FilterProperties(IEnumerable<ICrawledProperty> unfiltered, ISet<IPropertyMapping> mappedProperties, IDictionary<string, ICrawledPropertyCategory> categories)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		List<ICrawledProperty> list = new List<ICrawledProperty>();
		foreach (ICrawledProperty item2 in unfiltered)
		{
			PropertyMapping val = new PropertyMapping();
			val.Category = item2.Category;
			val.CrawledProperty = ((ICrawledPropertyConfig)item2).Name;
			PropertyMapping item = val;
			ICrawledPropertyCategory value;
			if (mappedProperties.Contains((IPropertyMapping)(object)item))
			{
				list.Add(item2);
			}
			else if (categories.TryGetValue(item2.Category, out value) && (value.AutoCreateManaged || PropertyOverridesSettings(item2, value)))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private static bool PropertyOverridesSettings(ICrawledProperty property, ICrawledPropertyCategory category)
	{
		return ((ICrawledPropertyConfig)property).MapToContents != category.MapToContent;
	}

	private static void PopulateOverrides(ConfigStructure structure, Guid tenantId, Guid siteCollection, SchemaOwnerBase owner)
	{
		owner.CrawledProperties = structure.GetCrawledProperty(tenantId, siteCollection).Config;
		owner.Mappings = structure.GetMappings(tenantId, siteCollection).Config;
		owner.Fields = structure.GetFields(tenantId, siteCollection).Config;
		owner.Aliases = structure.GetAliases(tenantId, siteCollection).Config;
		owner.Overrides = structure.GetOverrides(tenantId, siteCollection).Config;
	}
}
