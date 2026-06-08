using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class OOTBSchemaDefinition : IDisposable
{
	protected sealed class Property
	{
		public int Pid { get; private set; }

		public string Name { get; private set; }

		public ManagedDataType Type { get; set; }

		public string Description { get; set; }

		public int Flags { get; set; }

		public int DecimalPlaces { get; set; }

		public string FullTextIndex { get; set; }

		public int FullTextWeightGroup { get; set; }

		public string UpdateGroup { get; set; }

		public string ExtraProperties { get; set; }

		public string[] Aliases { get; set; }

		public bool TokenNormalization { get; set; }

		public int MaxIndexSize { get; set; }

		public int MaxResultSize { get; set; }

		public int MaxNumberOfValues { get; set; }

		public string ResultFallback { get; set; }

		public RefinerConfiguration RefinerConfiguration { get; set; }

		public int EntityExtractorBitMap { get; set; }

		public SortableType SortableType { get; set; }

		public int IndexOptions { get; set; }

		public Property(int pid, string name)
		{
			Pid = pid;
			Name = name;
			Type = ManagedDataType.Text;
			Description = "";
			Flags = 0;
			DecimalPlaces = 3;
			FullTextIndex = null;
			FullTextWeightGroup = 0;
			UpdateGroup = null;
			ExtraProperties = null;
			Aliases = null;
			TokenNormalization = true;
			MaxIndexSize = 0;
			MaxResultSize = 0;
			MaxNumberOfValues = 0;
			EntityExtractorBitMap = 0;
			SortableType = SortableType.Enabled;
			IndexOptions = 0;
		}
	}

	protected sealed class Mapping
	{
		public CrawledProperty CrawledProperty { get; private set; }

		public string ManagedProperty { get; private set; }

		public int Priority { get; private set; }

		public Mapping(string managedProperty, CrawledProperty crawledProperty, int priority)
		{
			CrawledProperty = crawledProperty;
			ManagedProperty = managedProperty;
			Priority = priority;
		}
	}

	protected sealed class CrawledProperty
	{
		public string Name { get; set; }

		public bool IsEnum { get; set; }

		public bool MappedToContent { get; set; }

		public string URI { get; set; }

		public CrawledPropertyCategory Category { get; set; }

		public List<Mapping> Mappings { get; private set; }

		public CrawledProperty AddMapping(string managedProperty, int priority)
		{
			Mappings.Add(new Mapping(managedProperty, this, priority));
			return this;
		}

		public CrawledProperty(string name, bool isEnum, bool mappedToContent, string uri)
		{
			Name = name;
			IsEnum = isEnum;
			MappedToContent = mappedToContent;
			URI = uri;
			Mappings = new List<Mapping>();
		}
	}

	protected sealed class CrawledPropertyCategory
	{
		public Guid PropSet { get; private set; }

		public LocStringId CategoryName { get; private set; }

		public string SubCategoryName { get; private set; }

		public string UriNameSpace { get; private set; }

		public int Flags { get; set; }

		public List<CrawledProperty> Properties { get; private set; }

		public CrawledPropertyCategory(string propSet, LocStringId name, string subCatName, string uriNamespace)
		{
			PropSet = new Guid(propSet);
			CategoryName = name;
			SubCategoryName = subCatName;
			UriNameSpace = uriNamespace;
			Properties = new List<CrawledProperty>();
		}

		public CrawledProperty AddProperty(string name, bool isEnum, bool mappedToContent, string uri)
		{
			if (Properties.Where((CrawledProperty cp) => cp.Name == name).Any())
			{
				throw new ArgumentException("Category already has a crawled property with name=" + name);
			}
			CrawledProperty crawledProperty = new CrawledProperty(name, isEnum, mappedToContent, uri);
			crawledProperty.Category = this;
			CrawledProperty crawledProperty2 = crawledProperty;
			Properties.Add(crawledProperty2);
			return crawledProperty2;
		}
	}

	private sealed class SqlSessionWrapper
	{
		private readonly SqlSession oSession;

		private readonly ISqlSession spSession;

		public SqlSessionWrapper(SqlSession oSession)
		{
			this.oSession = oSession;
		}

		public SqlSessionWrapper(ISqlSession spSession)
		{
			this.spSession = spSession;
		}

		public int ExecuteNonQuery(SqlCommand command)
		{
			if (oSession != null)
			{
				return oSession.ExecuteNonQuery(command);
			}
			return spSession.ExecuteNonQuery(command);
		}

		public SqlDataReader ExecuteReader(SqlCommand command)
		{
			if (oSession != null)
			{
				return oSession.ExecuteReader(command);
			}
			return spSession.ExecuteReader(command);
		}
	}

	internal const int OptNoPrefix = 1;

	internal const int OptNoPositions = 2;

	internal const int OptSimpleQueryable = 4;

	internal const int OptNotWordBroken = 8;

	internal const int OptNoPermuTerm = 16;

	internal const int OptMultiUpdateGroup = 32;

	internal const int OptSubOccCatalog = 64;

	protected const string PeopleFullTextIndex = "PeopleIdx";

	protected List<CrawledPropertyCategory> categories;

	protected List<Property> managedProperties;

	private Dictionary<string, List<Mapping>> mappings;

	private SqlSessionWrapper session;

	private Type callingType;

	private readonly Version version;

	private readonly bool installedTemporaryProcedures;

	internal static readonly Version CategoryMultipleValuesVersion = GetVersion(typeof(AddMultipleValuesColumnToCrawledPropCategory));

	internal static readonly Version IndexOptionsVersion = GetVersion(typeof(IndexOptionsInManagedProperties));

	internal static readonly Version IncludeInAlertSignatureVersion = GetVersion(typeof(SearchAlertsUpgrade));

	internal static readonly Version SafeForAnonymousVersion = GetVersion(typeof(SafeForAnonymousUpgrade));

	internal static readonly Version IsOOBVersion = GetVersion(typeof(AddPropertyAccessTables));

	internal static readonly Version LanguageNeutralWBExpandSegmentsSSDBVersion = GetVersion(typeof(LanguageNeutralWBExpandSegmentsSSDBUpgrade));

	internal static readonly Version LanguageNeutralWBExpandSegmentsAdminDBVersion = GetVersion(typeof(LanguageNeutralWBExpandSegmentsAdminDBUpgrade));

	protected int Searchable = 1;

	protected int Queryable = 2;

	protected int Retrievable = 4;

	protected int Sortable = 8;

	protected int Refinable = 16;

	protected int MultipleValues = 64;

	protected int IncludeInAlertSignature = 128;

	protected int NoDelete = 256;

	protected int Hidden = 512;

	protected int Lemmatize = 1024;

	protected int MappingDisallowed = 2048;

	protected int IsReadOnly = 4096;

	protected int NameNormalized = 8192;

	protected int NickNameExpansion = 16384;

	protected int NoWordBreaker = 32768;

	protected int Scoped = 65536;

	protected int RespectPriority = 131072;

	protected int UseAAMapping = 262144;

	protected int URLNormalization = 524288;

	protected int KeepDuplicates = 8388608;

	protected int SafeForAnonymous = 16777216;

	protected int LanguageNeutralWordBreaker = 33554432;

	protected int ExpandSegments = 67108864;

	protected int DiscoverNewProperties = 1048576;

	protected int MapToContents = 2097152;

	protected int MatchExistingMP = 4194304;

	private static Version GetVersion(Type type)
	{
		object obj = type.GetCustomAttributes(typeof(TargetSchemaVersionAttribute), inherit: false).FirstOrDefault();
		TargetSchemaVersionAttribute val = (TargetSchemaVersionAttribute)((obj is TargetSchemaVersionAttribute) ? obj : null);
		if (val != null)
		{
			return val.TargetSchemaVersion;
		}
		return null;
	}

	public OOTBSchemaDefinition(ISqlSession sqlSession)
		: this()
	{
		StackTrace stackTrace = new StackTrace();
		for (int i = 0; i < stackTrace.FrameCount; i++)
		{
			callingType = stackTrace.GetFrame(i).GetMethod().DeclaringType;
			if ((version = GetVersion(callingType)) != null)
			{
				ULS.SendTraceTag(2159503u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Initialized an OOTBSchemaDefinition for upgrader {0} having version {1}", callingType.Name, version);
				break;
			}
		}
		if (version == null)
		{
			throw new InvalidOperationException("Upgrade constructor of OOTBSchemaDefinition called from a non-upgrade class. Expected a TargetSchemaVersionAttribute on one of its callers.");
		}
		session = new SqlSessionWrapper(sqlSession);
		InstallTemporaryProcedures();
		installedTemporaryProcedures = true;
	}

	public OOTBSchemaDefinition(SqlSession sqlSession)
		: this()
	{
		version = new Version(int.MaxValue, 0);
		session = new SqlSessionWrapper(sqlSession);
	}

	public void Dispose()
	{
		if (session != null)
		{
			if (installedTemporaryProcedures)
			{
				RemoveTemporaryProcedures();
			}
			session = null;
		}
	}

	private OOTBSchemaDefinition()
	{
		CreateManagedProperties();
		CreateCategories();
		CreateCrawledProperties();
		CreateMappingList();
	}

	public void Install()
	{
		VerifySchema();
		InstallDefaultSchemaOwner();
		InstallManagedProperties(upgrade: false);
		InstallCrawledProperties(upgrade: false);
		InstallMappings(upgrade: false);
	}

	public void Upgrade()
	{
		VerifySchema();
		InstallDefaultSchemaOwner();
		InstallManagedProperties(upgrade: true);
		InstallCrawledProperties(upgrade: true);
		InstallMappings(upgrade: true);
	}

	private bool IsSameOrSubClass(Type derivedType, Type baseType)
	{
		if (derivedType == null && baseType == null)
		{
			return true;
		}
		if (derivedType == null || baseType == null)
		{
			return false;
		}
		if (!derivedType.IsSubclassOf(baseType))
		{
			return derivedType == baseType;
		}
		return true;
	}

	private bool ShouldAddParametersForLNWB()
	{
		if (IsSameOrSubClass(callingType, typeof(SearchAdminDatabaseAction)) && version >= LanguageNeutralWBExpandSegmentsAdminDBVersion)
		{
			return true;
		}
		if (IsSameOrSubClass(callingType, typeof(SearchSettingsDatabaseAction)) && version >= LanguageNeutralWBExpandSegmentsSSDBVersion)
		{
			return true;
		}
		return false;
	}

	private bool ShouldInstallProcedure(Tuple<Version, Version> value)
	{
		if (value == null)
		{
			return true;
		}
		if (IsSameOrSubClass(callingType, typeof(SearchAdminDatabaseAction)) && version >= value.Item1)
		{
			return true;
		}
		if (IsSameOrSubClass(callingType, typeof(SearchSettingsDatabaseAction)) && version >= value.Item2)
		{
			return true;
		}
		return false;
	}

	private void InstallTemporaryProcedures()
	{
		foreach (KeyValuePair<string, Tuple<Version, Version>> createProcedure in OOTBSchemaSqlScripts.CreateProcedures)
		{
			if (ShouldInstallProcedure(createProcedure.Value))
			{
				using SqlCommand sqlCommand = new SqlCommand(createProcedure.Key);
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = createProcedure.Key;
				session.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	private void RemoveTemporaryProcedures()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = OOTBSchemaSqlScripts.RemoveProcedures;
		session.ExecuteNonQuery(sqlCommand);
	}

	private static string GetProc(string procName, bool upgrade)
	{
		if (!upgrade)
		{
			return procName;
		}
		return SearchAdminUtils.GetTemporaryStoredProcedureName(procName);
	}

	private void CreateMappingList()
	{
		mappings = managedProperties.ToDictionary((Property prop) => prop.Name, (Property prop) => new List<Mapping>());
		foreach (CrawledPropertyCategory category in categories)
		{
			foreach (CrawledProperty property in category.Properties)
			{
				foreach (Mapping mapping in property.Mappings)
				{
					if (!mappings.TryGetValue(mapping.ManagedProperty, out var value))
					{
						throw new KeyNotFoundException($"Could not find managed property {mapping.ManagedProperty} when trying to add map from crawled property {mapping.CrawledProperty} in property set {property.Name}");
					}
					value.Add(mapping);
				}
			}
		}
		foreach (KeyValuePair<string, List<Mapping>> mapping2 in mappings)
		{
			mapping2.Value.Sort((Mapping m1, Mapping m2) => m1.Priority.CompareTo(m2.Priority));
		}
	}

	public void Dump()
	{
		VerifySchema();
		Console.WriteLine("Name,Pid,UpdateGroup,Searchable,Queryable,Retrievable,Refinable,Sortable,Multivalues,Mappings");
		foreach (Property item in managedProperties.OrderBy((Property x) => x.Name))
		{
			Console.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", item.Name, item.Pid, item.UpdateGroup ?? "", ((item.Flags & Searchable) > 0) ? "Yes" : "", ((item.Flags & Queryable) > 0) ? "Yes" : "", ((item.Flags & Retrievable) > 0) ? "Yes" : "", ((item.Flags & Refinable) > 0) ? "Yes" : "", ((item.Flags & Sortable) > 0) ? "Yes" : "", ((item.Flags & MultipleValues) > 0) ? "Yes" : "", string.Join(" ", mappings[item.Name]));
		}
	}

	private void VerifySchema()
	{
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		Dictionary<string, Property> dictionary2 = new Dictionary<string, Property>();
		HashSet<int> hashSet = new HashSet<int>();
		string text = string.Empty;
		foreach (Property managedProperty in managedProperties)
		{
			if (dictionary.ContainsKey(managedProperty.Name))
			{
				text = text + "Duplicate managed property: " + managedProperty.Name + "\n";
			}
			else if (hashSet.Contains(managedProperty.Pid))
			{
				object obj = text;
				text = string.Concat(obj, "Duplicate PID: ", managedProperty.Pid, "\n");
			}
			else
			{
				hashSet.Add(managedProperty.Pid);
				dictionary2.Add(managedProperty.Name, managedProperty);
				dictionary.Add(managedProperty.Name, new List<int>());
			}
		}
		foreach (Property managedProperty2 in managedProperties)
		{
			if (managedProperty2.ResultFallback != null && !dictionary2.ContainsKey(managedProperty2.ResultFallback))
			{
				string text2 = text;
				text = text2 + "ResultFallback to unknown property " + managedProperty2.ResultFallback + " in property " + managedProperty2.Name;
			}
		}
		foreach (CrawledPropertyCategory category in categories)
		{
			foreach (CrawledProperty property in category.Properties)
			{
				foreach (Mapping mapping in property.Mappings)
				{
					if (!dictionary2.ContainsKey(mapping.ManagedProperty))
					{
						text += $"Mapping from {category.PropSet}#{property.Name} to unknown managed property {mapping.ManagedProperty}\n";
						continue;
					}
					if (dictionary[mapping.ManagedProperty].Contains(mapping.Priority))
					{
						text += $"Mapping from {category.PropSet}#{property.Name} to {mapping.ManagedProperty} with duplicate priority {mapping.Priority}\n";
					}
					dictionary[mapping.ManagedProperty].Add(mapping.Priority);
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("Errors during schema verification:\n" + text);
		}
	}

	private void InstallDefaultSchemaOwner()
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = OOTBSchemaSqlScripts.CreateDefaultSchemaOwner;
			sqlCommand.CommandType = CommandType.Text;
			session.ExecuteNonQuery(sqlCommand);
		}
		using SqlCommand sqlCommand2 = new SqlCommand();
		sqlCommand2.CommandText = OOTBSchemaSqlScripts.CreateDefaultTenant;
		sqlCommand2.CommandType = CommandType.Text;
		session.ExecuteNonQuery(sqlCommand2);
	}

	private HashSet<int> FindAndFixExistingManagedProperties()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		using (SqlCommand sqlCommand = new SqlCommand("SELECT PID, FriendlyName FROM dbo.MSSManagedProperties WHERE SchemaId = 0"))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int num = (int)sqlDataReader[0];
				string key = (string)sqlDataReader[1];
				hashSet.Add(num);
				dictionary.Add(key, num);
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		using (SqlCommand sqlCommand2 = new SqlCommand("SELECT PID, Alias FROM dbo.MSSManagedPropAliases WHERE SchemaId = 0"))
		{
			sqlCommand2.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader2 = session.ExecuteReader(sqlCommand2);
			while (sqlDataReader2.Read())
			{
				int value = (int)sqlDataReader2[0];
				string key2 = (string)sqlDataReader2[1];
				dictionary2.Add(key2, value);
			}
		}
		foreach (Property managedProperty in managedProperties)
		{
			if (dictionary.TryGetValue(managedProperty.Name, out var value2) && value2 != managedProperty.Pid)
			{
				ULS.SendTraceTag(2101660u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting managed property ({0}, '{1}'), because the name conflicts with OOTB property with PID={2}", value2, managedProperty.Name, managedProperty.Pid);
				DeleteMappingsForManagedProperty(value2, upgrade: true, deleteFromAllSchemas: true);
				DeleteManagedProperty(value2, upgrade: true);
			}
			if (dictionary2.TryGetValue(managedProperty.Name, out value2) && value2 != managedProperty.Pid)
			{
				ULS.SendTraceTag(2373782u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting alias {0} from property with PID={1}, because the name conflicts with OOTB property with PID={2}", managedProperty.Name, value2, managedProperty.Pid);
				DeleteManagedPropertyAlias(value2, managedProperty.Name, upgrade: true);
			}
		}
		return hashSet;
	}

	private bool PidExists(int pid)
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT 1 FROM dbo.MSSManagedProperties where PID=@PID"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	private bool PrimaryKeyExists(string friendlyName, int schemaId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT 1 FROM dbo.MSSManagedProperties where FriendlyName=@FriendlyName And SchemaId=@SchemaId"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = friendlyName;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	private void DeleteMappingsForManagedProperty(int pid, bool upgrade, bool deleteFromAllSchemas)
	{
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_DeletePropertyMappingsForManagedProperty", upgrade));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = (deleteFromAllSchemas ? (-1) : 0);
		session.ExecuteNonQuery(sqlCommand);
	}

	private void DeleteManagedPropertyAlias(int pid, string alias, bool upgrade)
	{
		using SqlCommand sqlCommand = new SqlCommand(GetProc("proc_MSS_DeleteManagedPropertyAlias", upgrade));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = alias;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void DeleteManagedProperty(int pid, bool upgrade)
	{
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_DeleteManagedProperty", upgrade));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void InstallManagedProperties(bool upgrade)
	{
		HashSet<int> hashSet = null;
		if (upgrade)
		{
			hashSet = FindAndFixExistingManagedProperties();
		}
		foreach (Property managedProperty in managedProperties)
		{
			InstallManagedProperty(managedProperty, hashSet?.Contains(managedProperty.Pid) ?? false, upgrade);
		}
	}

	private void PreserveRetrievableFlagOnHostingPartition(Property p)
	{
		if (!p.Name.Equals("HostingPartition"))
		{
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand("SELECT Retrievable FROM dbo.MSSManagedProperties WHERE SchemaId = 0 AND FriendlyName = 'HostingPartition'");
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if ((bool)sqlDataReader[0])
			{
				p.Flags |= Retrievable;
			}
			else
			{
				p.Flags &= ~Retrievable;
			}
		}
	}

	private void InstallManagedProperty(Property p, bool exists, bool upgrade)
	{
		PreserveRetrievableFlagOnHostingPartition(p);
		string procName = (exists ? "dbo.proc_MSS_SetManagedPropertyAllOM" : "dbo.proc_MSS_AddManagedPropertyEx");
		using (SqlCommand sqlCommand = new SqlCommand(GetProc(procName, upgrade)))
		{
			ULS.SendTraceTag(2373783u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Installing managed property {0}. Pid: {1}. Exists: {2}. Upgrade: {3}", p.Name, p.Pid, exists, upgrade);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = p.Name;
			sqlCommand.Parameters.Add("@PropertyDescription", SqlDbType.NVarChar).Value = p.Description;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
			sqlCommand.Parameters.Add("@ManagedType", SqlDbType.Int).Value = p.Type;
			sqlCommand.Parameters.Add("@FullTextQueriable", SqlDbType.Bit).Value = (p.Flags & Searchable) > 0;
			sqlCommand.Parameters.Add("@Retrievable", SqlDbType.Bit).Value = (p.Flags & Retrievable) > 0;
			sqlCommand.Parameters.Add("@Queryable", SqlDbType.Bit).Value = (p.Flags & Queryable) > 0;
			sqlCommand.Parameters.Add("@RespectPriority", SqlDbType.Bit).Value = (p.Flags & RespectPriority) > 0;
			sqlCommand.Parameters.Add("@RemoveDuplicates", SqlDbType.Bit).Value = (p.Flags & KeepDuplicates) == 0;
			sqlCommand.Parameters.Add("@MaxIndexedStringLength", SqlDbType.Int).Value = p.MaxIndexSize;
			sqlCommand.Parameters.Add("@MaxRetrievalLength", SqlDbType.Int).Value = p.MaxResultSize;
			sqlCommand.Parameters.Add("@DecimalPlaces", SqlDbType.TinyInt).Value = p.DecimalPlaces;
			sqlCommand.Parameters.Add("@Pronunciation", SqlDbType.Bit).Value = false;
			sqlCommand.Parameters.Add("@NicknameExpansion", SqlDbType.Bit).Value = (p.Flags & NickNameExpansion) > 0;
			sqlCommand.Parameters.Add("@Refinable", SqlDbType.Bit).Value = (p.Flags & Refinable) > 0;
			sqlCommand.Parameters.Add("@Sortable", SqlDbType.Bit).Value = (p.Flags & Sortable) > 0;
			sqlCommand.Parameters.Add("@SortableType", SqlDbType.Bit).Value = p.SortableType;
			sqlCommand.Parameters.Add("@Context", SqlDbType.SmallInt).Value = p.FullTextWeightGroup;
			sqlCommand.Parameters.Add("@Scoped", SqlDbType.Bit).Value = (p.Flags & Scoped) > 0;
			sqlCommand.Parameters.Add("@TokenNormalization", SqlDbType.Bit).Value = p.TokenNormalization;
			sqlCommand.Parameters.Add("@MaxNumberOfValues", SqlDbType.Int).Value = p.MaxNumberOfValues;
			sqlCommand.Parameters.Add("@ResultFallback", SqlDbType.Int).Value = ((p.ResultFallback != null) ? FindProperty(p.ResultFallback).Pid : 0);
			sqlCommand.Parameters.Add("@URLNormalization", SqlDbType.Bit).Value = (p.Flags & URLNormalization) > 0;
			sqlCommand.Parameters.Add("@FullTextIndex", SqlDbType.NVarChar).Value = p.FullTextIndex;
			sqlCommand.Parameters.Add("@UpdateGroup", SqlDbType.NVarChar).Value = p.UpdateGroup;
			sqlCommand.Parameters.Add("@ExtraProperties", SqlDbType.NVarChar).Value = p.ExtraProperties;
			sqlCommand.Parameters.Add("@NoWordBreaker", SqlDbType.Bit).Value = (p.Flags & NoWordBreaker) > 0;
			sqlCommand.Parameters.Add("@EntityExtractorBitMap", SqlDbType.Int).Value = p.EntityExtractorBitMap;
			session.ExecuteNonQuery(sqlCommand);
		}
		if (version >= IndexOptionsVersion)
		{
			using SqlCommand sqlCommand2 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyIndexOptions", upgrade));
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand2.Parameters.Add("@IndexOptions", SqlDbType.Int).Value = p.IndexOptions;
			session.ExecuteNonQuery(sqlCommand2);
		}
		using (SqlCommand sqlCommand3 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyHasMultipleValues", upgrade)))
		{
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			sqlCommand3.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand3.Parameters.Add("@HasMultipleValues", SqlDbType.Bit).Value = (p.Flags & MultipleValues) > 0;
			session.ExecuteNonQuery(sqlCommand3);
		}
		if (p.RefinerConfiguration == null)
		{
			p.RefinerConfiguration = new RefinerConfiguration();
		}
		using (SqlCommand sqlCommand4 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyRefinerConfig", upgrade)))
		{
			sqlCommand4.CommandType = CommandType.StoredProcedure;
			sqlCommand4.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand4.Parameters.Add("@RefinerType", SqlDbType.Int).Value = (int)p.RefinerConfiguration.Type;
			sqlCommand4.Parameters.Add("@RefinerAnchoring", SqlDbType.Int).Value = (int)p.RefinerConfiguration.Anchoring;
			sqlCommand4.Parameters.Add("@RefinerCutoffMaxBuckets", SqlDbType.Int).Value = p.RefinerConfiguration.CutoffMaxBuckets;
			sqlCommand4.Parameters.Add("@RefinerDivisor", SqlDbType.Int).Value = p.RefinerConfiguration.Divisor;
			sqlCommand4.Parameters.Add("@RefinerIntervals", SqlDbType.Int).Value = p.RefinerConfiguration.Intervals;
			sqlCommand4.Parameters.Add("@RefinerResolution", SqlDbType.Int).Value = p.RefinerConfiguration.Resolution;
			session.ExecuteNonQuery(sqlCommand4);
		}
		using (SqlCommand sqlCommand5 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyInternalProperty", upgrade)))
		{
			sqlCommand5.CommandType = CommandType.StoredProcedure;
			sqlCommand5.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand5.Parameters.Add("@NoDelete", SqlDbType.Bit).Value = (p.Flags & NoDelete) > 0;
			sqlCommand5.Parameters.Add("@NoMap", SqlDbType.Bit).Value = (p.Flags & MappingDisallowed) > 0;
			sqlCommand5.Parameters.Add("@IsReadOnly", SqlDbType.Bit).Value = (p.Flags & IsReadOnly) > 0;
			sqlCommand5.Parameters.Add("@Hidden", SqlDbType.Bit).Value = (p.Flags & Hidden) > 0;
			session.ExecuteNonQuery(sqlCommand5);
		}
		if (p.Aliases != null)
		{
			string[] aliases = p.Aliases;
			foreach (string value in aliases)
			{
				using SqlCommand sqlCommand6 = new SqlCommand(GetProc("dbo.proc_MSS_AddManagedPropertyAlias", upgrade));
				sqlCommand6.CommandType = CommandType.StoredProcedure;
				sqlCommand6.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
				sqlCommand6.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
				sqlCommand6.Parameters.Add("@Name", SqlDbType.NVarChar).Value = value;
				sqlCommand6.Parameters.Add("@UpdateManagedProperty", SqlDbType.Bit).Value = false;
				session.ExecuteNonQuery(sqlCommand6);
			}
		}
		using (SqlCommand sqlCommand7 = new SqlCommand(GetProc("dbo.proc_MSS_SetSchemaMapped", upgrade)))
		{
			sqlCommand7.CommandType = CommandType.StoredProcedure;
			sqlCommand7.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand7.Parameters.Add("@Mapped", SqlDbType.Bit).Value = (p.Flags & UseAAMapping) > 0;
			session.ExecuteNonQuery(sqlCommand7);
		}
		using (SqlCommand sqlCommand8 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyNameNormalized", upgrade)))
		{
			sqlCommand8.CommandType = CommandType.StoredProcedure;
			sqlCommand8.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand8.Parameters.Add("@NameNormalized", SqlDbType.Bit).Value = (p.Flags & NameNormalized) > 0;
			session.ExecuteNonQuery(sqlCommand8);
		}
		if (version >= IncludeInAlertSignatureVersion)
		{
			using SqlCommand sqlCommand9 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyIncludeInAlertSignature", upgrade));
			sqlCommand9.CommandType = CommandType.StoredProcedure;
			sqlCommand9.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand9.Parameters.Add("@IncludeInAlertSignature", SqlDbType.Bit).Value = (p.Flags & IncludeInAlertSignature) > 0;
			session.ExecuteNonQuery(sqlCommand9);
		}
		if (version >= SafeForAnonymousVersion)
		{
			using SqlCommand sqlCommand10 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertySafeForAnonymous", upgrade));
			sqlCommand10.CommandType = CommandType.StoredProcedure;
			sqlCommand10.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			sqlCommand10.Parameters.Add("@SafeForAnonymous", SqlDbType.Bit).Value = (p.Flags & SafeForAnonymous) > 0;
			session.ExecuteNonQuery(sqlCommand10);
		}
		if (version >= IsOOBVersion)
		{
			using SqlCommand sqlCommand11 = new SqlCommand("UPDATE dbo.MSSManagedProperties SET IsOOB = 1 WHERE PID = @PID");
			sqlCommand11.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
			session.ExecuteNonQuery(sqlCommand11);
		}
		if (ShouldAddParametersForLNWB())
		{
			using (SqlCommand sqlCommand12 = new SqlCommand(GetProc("dbo.proc_MSS_SetManagedPropertyLanguageNeutralWBExpandSegments", upgrade)))
			{
				sqlCommand12.CommandType = CommandType.StoredProcedure;
				sqlCommand12.Parameters.Add("@PID", SqlDbType.Int).Value = p.Pid;
				sqlCommand12.Parameters.Add("@LanguageNeutralWordBreaker", SqlDbType.Bit).Value = (p.Flags & LanguageNeutralWordBreaker) > 0;
				sqlCommand12.Parameters.Add("@ExpandSegments", SqlDbType.Bit).Value = (p.Flags & ExpandSegments) > 0;
				session.ExecuteNonQuery(sqlCommand12);
			}
		}
	}

	internal void InstallCrawledPropertyCategory(Guid propSet)
	{
		CrawledPropertyCategory crawledPropertyCategory = categories.Where((CrawledPropertyCategory c) => c.PropSet == propSet).SingleOrDefault();
		if (crawledPropertyCategory == null)
		{
			throw new ArgumentException($"Definition for crawled property category with Propset {propSet} does not exist in OOTB schema.");
		}
		ULS.SendTraceTag(5797013u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Installing crawled property category {0} with propset {1}.", crawledPropertyCategory.CategoryName, propSet);
		AddCrawledPropertyCategoryCommand(crawledPropertyCategory, upgrade: true);
	}

	private void InstallCrawledProperties(bool upgrade)
	{
		foreach (CrawledPropertyCategory category in categories)
		{
			AddCrawledPropertyCategoryCommand(category, upgrade);
			if (version >= CategoryMultipleValuesVersion)
			{
				using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_AddMultipleValuesToCrawledPropertyCategory", upgrade));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = category.PropSet;
				sqlCommand.Parameters.Add("@MultipleValues", SqlDbType.Bit).Value = (category.Flags & MultipleValues) > 0;
				session.ExecuteNonQuery(sqlCommand);
			}
			foreach (CrawledProperty property in category.Properties)
			{
				InstallCrawledProperty(category.PropSet, property, upgrade);
			}
		}
	}

	private void AddCrawledPropertyCategoryCommand(CrawledPropertyCategory crawledPropertyCategory, bool upgrade)
	{
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_AddCrawledPropertyCategory", upgrade));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = crawledPropertyCategory.PropSet;
		sqlCommand.Parameters.Add("@DiscoverNewProperties", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & DiscoverNewProperties) > 0;
		sqlCommand.Parameters.Add("@MapToContents", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & MapToContents) > 0;
		sqlCommand.Parameters.Add("@FullTextQueriable", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & Searchable) > 0;
		sqlCommand.Parameters.Add("@Retrievable", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & Retrievable) > 0;
		sqlCommand.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = StringResourceManager.GetString(crawledPropertyCategory.CategoryName);
		sqlCommand.Parameters.Add("@SubCategoryName", SqlDbType.NVarChar).Value = crawledPropertyCategory.SubCategoryName;
		sqlCommand.Parameters.Add("@URINamespace", SqlDbType.NVarChar).Value = crawledPropertyCategory.UriNameSpace;
		sqlCommand.Parameters.Add("@Scoped", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & Scoped) > 0;
		sqlCommand.Parameters.Add("@Queryable", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & Queryable) > 0;
		sqlCommand.Parameters.Add("@MatchExistingManagedProperty", SqlDbType.Bit).Value = (crawledPropertyCategory.Flags & MatchExistingMP) > 0;
		sqlCommand.Parameters.Add("@MaxIndexedStringLength", SqlDbType.Int).Value = 0;
		sqlCommand.Parameters.Add("@MaxNonIndexedStringLength", SqlDbType.Int).Value = 0;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void InstallCrawledProperty(Guid propSet, CrawledProperty cp, bool upgrade)
	{
		ULS.SendTraceTag(2373784u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Installing crawled property {0} in propset {1}. Upgrade: {2}", cp.Name, propSet, upgrade);
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_AddOOBCrawledProperty", upgrade));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = propSet;
		sqlCommand.Parameters.Add("@PropertyName", SqlDbType.NVarChar).Value = cp.Name;
		sqlCommand.Parameters.Add("@PropertyNameIsEnum", SqlDbType.Bit).Value = cp.IsEnum;
		sqlCommand.Parameters.Add("@IsMappedToContent", SqlDbType.Bit).Value = cp.MappedToContent;
		sqlCommand.Parameters.Add("@URI", SqlDbType.NVarChar).Value = cp.URI;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void InstallMappings(bool upgrade)
	{
		foreach (string key in mappings.Keys)
		{
			InstallMappingsForManagedProperty(key, upgrade);
		}
	}

	private bool CrawledPropertyExists(Guid propset, string name)
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT 1 FROM dbo.MSSCrawledProperties WHERE Propset=@Propset AND PropertyName=@Name"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = propset;
			sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = name;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	private void InstallMappingsForManagedProperty(string name, bool upgrade)
	{
		foreach (Mapping item in mappings[name])
		{
			if (CrawledPropertyExists(item.CrawledProperty.Category.PropSet, item.CrawledProperty.Name))
			{
				ULS.SendTraceTag(2373785u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Installing mapping from crawled property {0} in propset {1} to managed property {2}", item.CrawledProperty.Name, item.CrawledProperty.Category.PropSet, item.ManagedProperty);
				using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_AddPropertyMapping", upgrade));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = item.ManagedProperty;
				sqlCommand.Parameters.Add("@CrawledPropset", SqlDbType.UniqueIdentifier).Value = item.CrawledProperty.Category.PropSet;
				sqlCommand.Parameters.Add("@CrawledPropertyName", SqlDbType.NVarChar).Value = item.CrawledProperty.Name;
				sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
				session.ExecuteNonQuery(sqlCommand);
			}
			else
			{
				ULS.SendTraceTag(8943187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Not installing mapping from crawled property {0} in propset {1} to managed property {2}, because the crawled property could not be found in the schema databse.", item.CrawledProperty.Name, item.CrawledProperty.Category.PropSet, item.ManagedProperty);
			}
		}
	}

	internal bool OOTBManagedPropertyExists(string friendlyName)
	{
		Property property = managedProperties.Where((Property p) => p.Name == friendlyName).SingleOrDefault();
		return property != null;
	}

	internal bool OOTBCrawlPropertyExists(Guid propSet, string name)
	{
		CrawledPropertyCategory crawledPropertyCategory = categories.Where((CrawledPropertyCategory c) => c.PropSet == propSet).SingleOrDefault();
		if (crawledPropertyCategory == null)
		{
			return false;
		}
		CrawledProperty crawledProperty = crawledPropertyCategory.Properties.Where((CrawledProperty cp) => cp.Name == name).SingleOrDefault();
		if (crawledProperty == null)
		{
			return false;
		}
		return true;
	}

	internal void UpgradeManagedProperty(string friendlyName)
	{
		Property property = managedProperties.Where((Property p) => p.Name == friendlyName).SingleOrDefault();
		if (property == null)
		{
			throw new ArgumentException("Managed property does not exist in OOTB schema: " + friendlyName, "friendlyName");
		}
		InstallManagedProperty(property, PidExists(property.Pid), upgrade: true);
	}

	internal void UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(string friendlyName)
	{
		Property property = managedProperties.Where((Property p) => p.Name == friendlyName).SingleOrDefault();
		if (property == null)
		{
			throw new ArgumentException("Managed property does not exist in OOTB schema: " + friendlyName, "friendlyName");
		}
		InstallManagedProperty(property, PrimaryKeyExists(property.Name, 0), upgrade: true);
	}

	internal void UpgradeManagedProperty(int pid)
	{
		Property property = managedProperties.Where((Property p) => p.Pid == pid).SingleOrDefault();
		if (property == null)
		{
			throw new ArgumentException("Managed property does not exist in OOTB schema: " + pid, "pid");
		}
		InstallManagedProperty(property, PidExists(property.Pid), upgrade: true);
	}

	internal void ReinstallManagedProperty(string friendlyName)
	{
		Property property = managedProperties.Where((Property p) => p.Name == friendlyName).SingleOrDefault();
		if (property == null)
		{
			throw new ArgumentException("Managed property does not exist in OOTB schema: " + friendlyName, "friendlyName");
		}
		ULS.SendTraceTag(2373786u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Reinstalling managed property {0}.", friendlyName);
		DeleteMappingsForManagedProperty(property.Pid, upgrade: true, deleteFromAllSchemas: true);
		DeleteManagedProperty(property.Pid, upgrade: true);
		InstallManagedProperty(property, exists: false, upgrade: true);
		InstallMappingsForManagedProperty(property.Name, upgrade: true);
	}

	internal void UpgradeMappingsForManagedProperty(string friendlyName)
	{
		Property property = managedProperties.Where((Property p) => p.Name == friendlyName).SingleOrDefault();
		if (property == null)
		{
			throw new ArgumentException("Managed property does not exist in OOTB schema: " + friendlyName, "friendlyName");
		}
		ULS.SendTraceTag(2373787u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Upgrading all mappings for managed property {0}.", friendlyName);
		DeleteMappingsForManagedProperty(property.Pid, upgrade: true, deleteFromAllSchemas: false);
		InstallMappingsForManagedProperty(friendlyName, upgrade: true);
	}

	internal void DeleteManagedProperty(int pid)
	{
		ULS.SendTraceTag(2373788u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting managed property with PID={0}.", pid);
		DeleteMappingsForManagedProperty(pid, upgrade: true, deleteFromAllSchemas: true);
		DeleteManagedProperty(pid, upgrade: true);
	}

	internal void InsertCrawledProperty(Guid propSet, string name)
	{
		CrawledPropertyCategory crawledPropertyCategory = categories.Where((CrawledPropertyCategory c) => c.PropSet == propSet).SingleOrDefault();
		if (crawledPropertyCategory == null)
		{
			throw new ArgumentException("Propset does not exist in OOTB schema: " + propSet, "propSet");
		}
		CrawledProperty crawledProperty = crawledPropertyCategory.Properties.Where((CrawledProperty cp) => cp.Name == name).SingleOrDefault();
		if (crawledProperty == null)
		{
			throw new ArgumentException($"Crawled property does not exist in OOTB schema: {propSet}, {name}");
		}
		InstallCrawledProperty(propSet, crawledProperty, upgrade: true);
	}

	internal void DeleteCrawledProperty(Guid propSet, string name)
	{
		ULS.SendTraceTag(2373789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting crawled property {0} in propset {1}.", propSet, name);
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_DeleteCrawledProperty", upgrade: true));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = propSet;
		sqlCommand.Parameters.Add("@PropertyName", SqlDbType.NVarChar).Value = name;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
		session.ExecuteNonQuery(sqlCommand);
	}

	internal void DeleteMapping(Guid propSet, string crawledPropName, string managedPropName)
	{
		ULS.SendTraceTag(6919243u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting mapping from crawled property {0} in propset {1} to managed property {2}", crawledPropName, propSet, managedPropName);
		using SqlCommand sqlCommand = new SqlCommand(GetProc("dbo.proc_MSS_DeletePropertyMapping", upgrade: true));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = managedPropName;
		sqlCommand.Parameters.Add("@CrawledPropset", SqlDbType.UniqueIdentifier).Value = propSet;
		sqlCommand.Parameters.Add("@CrawledPropertyName", SqlDbType.NVarChar).Value = crawledPropName;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = 0;
		session.ExecuteNonQuery(sqlCommand);
	}

	protected CrawledPropertyCategory FindCategory(string propSet)
	{
		Guid gPropSet = default(Guid);
		ref Guid reference = ref gPropSet;
		reference = new Guid(propSet);
		return categories.Single((CrawledPropertyCategory c) => c.PropSet == gPropSet);
	}

	private Property FindProperty(string name)
	{
		return managedProperties.Single((Property c) => c.Name == name);
	}

	protected virtual void CreateManagedProperties()
	{
		managedProperties = new List<Property>();
	}

	protected virtual void CreateCategories()
	{
		categories = new List<CrawledPropertyCategory>();
	}

	protected virtual void CreateCrawledProperties()
	{
	}
}
