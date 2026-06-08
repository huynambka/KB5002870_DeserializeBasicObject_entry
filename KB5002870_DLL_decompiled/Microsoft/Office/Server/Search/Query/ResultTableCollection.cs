using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "ResultTableCollection", ServerTypeId = "{11F20D08-7F42-49c1-8C0C-8EE4C32B203E}", ValueObject = true, ChildItemsName = "ResultTables", CollectionChildItemType = typeof(ResultTable), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType("GetExplicitKnownTypes")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResultTableCollection : IEnumerable<ResultTable>, IEnumerable
{
	internal class EnumerationPositionMap
	{
		internal ResultTable OrgTable;

		internal Dictionary<string, int> PositionMap;

		private int _pathColIdx;

		private bool _pathColIdxKnown;

		internal EnumerationPositionMap(ResultTable table)
		{
			OrgTable = table;
			PositionMap = new Dictionary<string, int>();
			_pathColIdx = -1;
			_pathColIdxKnown = false;
		}

		internal static string FormatKey(string tableType, string queryId)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { tableType, queryId });
		}

		internal void SetRowPosition(DataRow row, int position)
		{
			int pathColumnIndex = GetPathColumnIndex();
			if (pathColumnIndex >= 0 && row[pathColumnIndex] is string key)
			{
				PositionMap[key] = position;
			}
		}

		internal int GetRowPosition(DataRow row)
		{
			int pathColumnIndex = GetPathColumnIndex();
			if (pathColumnIndex < 0)
			{
				return -1;
			}
			if (!(row[pathColumnIndex] is string key))
			{
				return -1;
			}
			if (!PositionMap.TryGetValue(key, out var value))
			{
				return -1;
			}
			return value;
		}

		private int GetPathColumnIndex()
		{
			if (!_pathColIdxKnown)
			{
				_pathColIdxKnown = true;
				_pathColIdx = OrgTable.Table.Columns.IndexOf("Path");
				if (_pathColIdx < 0)
				{
					_pathColIdx = OrgTable.Table.Columns.IndexOf("Url");
				}
			}
			return _pathColIdx;
		}
	}

	private sealed class GeoLocationSorter : IComparer<ResultTable>
	{
		private readonly string geoLocation;

		public GeoLocationSorter(string geoLocation)
		{
			this.geoLocation = geoLocation;
		}

		public int Compare(ResultTable x, ResultTable y)
		{
			int property = GetProperty<int>(x, "MixedTableOrder");
			int property2 = GetProperty<int>(y, "MixedTableOrder");
			if (!string.IsNullOrEmpty(geoLocation))
			{
				string property3 = GetProperty<string>(x, "GeoLocationSource");
				string property4 = GetProperty<string>(y, "GeoLocationSource");
				int property5 = GetProperty(x, string.Format("{0}_{1}", geoLocation, "MixedTableOrder"), () => int.MaxValue);
				int property6 = GetProperty(y, string.Format("{0}_{1}", geoLocation, "MixedTableOrder"), () => int.MaxValue);
				if (string.Equals(geoLocation, property3, StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals("GeoMerged", property4, StringComparison.Ordinal))
					{
						return property.CompareTo(property6);
					}
					if (string.Equals(geoLocation, property4, StringComparison.OrdinalIgnoreCase))
					{
						return property.CompareTo(property2);
					}
					return -1;
				}
				if (string.Equals("GeoMerged", property3, StringComparison.Ordinal))
				{
					if (string.Equals("GeoMerged", property4, StringComparison.Ordinal))
					{
						return property5.CompareTo(property6);
					}
					if (string.Equals(geoLocation, property4, StringComparison.OrdinalIgnoreCase))
					{
						return property5.CompareTo(property2);
					}
					return -1;
				}
				if (string.Equals(geoLocation, property4, StringComparison.OrdinalIgnoreCase) || string.Equals("GeoMerged", property4, StringComparison.Ordinal))
				{
					return 1;
				}
			}
			return property.CompareTo(property2);
		}

		private static T GetProperty<T>(ResultTable table, string propertyName, Func<T> factory = null)
		{
			if (table.Properties.TryGetValue(propertyName, out var value) && value is T)
			{
				return (T)value;
			}
			if (factory != null)
			{
				return factory();
			}
			return default(T);
		}
	}

	internal const string MixedTableOrder = "MixedTableOrder";

	internal const string GeoLocation = "GeoLocationSource";

	internal const string GeoMerged = "GeoMerged";

	internal const string TableOrderTaggingKillswitchLabel = "TableOrderTaggingKillswitch";

	private const string QueryRuleIdColumnName = "QueryRuleId";

	internal const string QueryIdColumnName = "QueryId";

	internal static readonly Guid TableOrderTaggingKillswitch = new Guid("98F0AFBD-F658-4804-9D48-BBF79789A5C8");

	private static readonly Guid DocIdLongFieldResultTableCollectionKillSwitch = new Guid("8c07c690-ba5a-42c2-8924-5698cf333ae0");

	private static readonly Guid ClearSerializedResultTableStringKillSwitch = new Guid("252BFE08-E627-42C3-8BA0-5D770468DF3E");

	private static readonly Guid DontSerializedResultTableStringKillSwitch = new Guid("DCDE7816-640E-4142-B36D-1A745539580D");

	private int m_ElapsedTime;

	private int m_SqlTime;

	private int m_imsProxyTime;

	private int m_qpTime;

	private string[] m_IgnoredNoiseWords;

	private string[] m_QueryTerms;

	private KeywordInformation m_KeywordInformation;

	private string m_strSpellingSuggestion;

	private ResultDefinition[] m_Definitions;

	private string m_strQueryMachine;

	private PropertyBag<ResultTableCollection> _Properties;

	private SearchServiceApplication m_searchApp;

	private string m_strQueryModification;

	private List<ResultTable> mResultTables;

	private Dictionary<ResultType, ResultTable> m_ObsoleteResultTables;

	private static readonly Dictionary<string, ResultType> TableTypeToResultTypeMapper = new Dictionary<string, ResultType>
	{
		{
			KnownTableTypes.RelevantResults,
			ResultType.RelevantResults
		},
		{
			KnownTableTypes.SpecialTermResults,
			ResultType.SpecialTermResults | ResultType.HighConfidenceResults | ResultType.VisualBestBetsResults
		},
		{
			KnownTableTypes.DefinitionResults,
			ResultType.DefinitionResults
		},
		{
			KnownTableTypes.RefinementResults,
			ResultType.RefinementResults
		}
	};

	private List<ResultTable> interleavedResultTables;

	private static string[] _stackManualPropertiesArray = new string[3] { "RowCount", "TotalRows", "TotalRowsIncludingDuplicates" };

	private static HashSet<string> _stackManualProperties = new HashSet<string>(_stackManualPropertiesArray, StringComparer.OrdinalIgnoreCase);

	private Stopwatch _SerializationStopwatch;

	private Stopwatch _DeserializationStopwatch;

	internal ResultType RequestedTypes { get; set; }

	[Obsolete("Use Filter(\"TableType\", value).")]
	public ResultTable this[ResultType requestedType]
	{
		get
		{
			IEnumerable<ResultTable> enumerable = mResultTables.Where((ResultTable table) => MatchResultType(table, requestedType));
			int num = enumerable.Count();
			IEnumerable<ResultTable> source;
			if (num > 1)
			{
				string queryId = (string)Properties["QueryId"];
				source = enumerable.Where((ResultTable table) => MatchStringProperty(table, "QueryId", queryId));
			}
			else
			{
				if (num == 0)
				{
					throw new KeyNotFoundException(StringResourceManager.GetString(LocStringId.KeyNotFoundInDictionaryExceptionMessage));
				}
				source = enumerable;
			}
			return source.ElementAt(0);
		}
	}

	public int Count
	{
		get
		{
			List<ResultTable> list = mResultTables;
			if (O14BackwardsCompatibleMode)
			{
				list = BackwardsCompatibleResultTables();
			}
			return list.Count;
		}
	}

	[PropertyBagIgnored]
	public IPropertyCollection Properties => _Properties;

	[ClientCallableProperty(Name = "Properties")]
	[PropertyBagIgnored]
	public Dictionary<string, object> Properties_Client => _Properties.InternalStorage;

	[DataMember]
	public string[] IgnoredNoiseWords
	{
		get
		{
			return m_IgnoredNoiseWords;
		}
		set
		{
			m_IgnoredNoiseWords = value;
		}
	}

	[DataMember]
	public string[] QueryTerms
	{
		get
		{
			return m_QueryTerms;
		}
		set
		{
			m_QueryTerms = value;
		}
	}

	[DataMember]
	public KeywordInformation KeywordInformation
	{
		get
		{
			return m_KeywordInformation;
		}
		set
		{
			m_KeywordInformation = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	public string SpellingSuggestion
	{
		get
		{
			return m_strSpellingSuggestion;
		}
		set
		{
			m_strSpellingSuggestion = value;
		}
	}

	[DataMember]
	public ResultDefinition[] Definition
	{
		get
		{
			return m_Definitions;
		}
		internal set
		{
			m_Definitions = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public int ElapsedTime
	{
		get
		{
			return m_ElapsedTime;
		}
		set
		{
			m_ElapsedTime = value;
		}
	}

	[DataMember]
	public int DatabaseTime
	{
		get
		{
			return m_SqlTime;
		}
		set
		{
			m_SqlTime = value;
		}
	}

	[DataMember(Order = 2)]
	public int IMSProxyTime
	{
		get
		{
			return m_imsProxyTime;
		}
		set
		{
			m_imsProxyTime = value;
		}
	}

	[DataMember]
	public int QueryProcessingTime
	{
		get
		{
			return m_qpTime;
		}
		set
		{
			m_qpTime = value;
		}
	}

	internal string KeywordTerm
	{
		set
		{
			m_KeywordInformation.Keyword = value;
		}
	}

	internal string KeywordDefinition
	{
		set
		{
			m_KeywordInformation.Definition = value;
		}
	}

	internal ResultDefinition[] Definitions
	{
		set
		{
			m_Definitions = value;
		}
	}

	[DataMember]
	internal string QueryMachine
	{
		get
		{
			return m_strQueryMachine;
		}
		set
		{
			m_strQueryMachine = value;
		}
	}

	internal bool O14BackwardsCompatibleMode { get; set; }

	[DataMember]
	public string QueryModification
	{
		get
		{
			return m_strQueryModification;
		}
		set
		{
			m_strQueryModification = value;
		}
	}

	internal SearchServiceApplication SearchApp
	{
		get
		{
			return m_searchApp;
		}
		set
		{
			m_searchApp = value;
		}
	}

	[PropertyBagDataMember]
	public Dictionary<string, Exception> QueryErrors { get; internal set; }

	[ClientCallableProperty(Name = "QueryErrors")]
	[PropertyBagIgnored]
	public Dictionary<string, ControlMessage> QueryErrors_Client
	{
		get
		{
			if (QueryErrors != null)
			{
				Dictionary<string, ControlMessage> dictionary = new Dictionary<string, ControlMessage>(QueryErrors.Count, QueryErrors.Comparer);
				{
					foreach (KeyValuePair<string, Exception> queryError in QueryErrors)
					{
						if (queryError.Key != null && queryError.Value != null)
						{
							dictionary[queryError.Key] = ControlMessage.GetFromException(queryError.Value);
						}
					}
					return dictionary;
				}
			}
			return null;
		}
	}

	[DataMember]
	internal Dictionary<string, SearchServiceApplicationFault> InternalQueryErrors { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string QueryId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public List<Guid> TriggeredRules { get; internal set; }

	[DataMember(Order = 2)]
	private string PropertiesContractVersion { get; set; }

	public Version ContractVersion
	{
		get
		{
			if (!string.IsNullOrEmpty(PropertiesContractVersion))
			{
				return new Version(PropertiesContractVersion);
			}
			return null;
		}
		internal set
		{
			PropertiesContractVersion = ((value == null) ? string.Empty : value.ToString());
		}
	}

	[DataMember(Order = 2)]
	internal Dictionary<string, string> QueryParameterTimestamps { get; set; }

	internal bool AlreadyInterleaved { get; set; }

	internal bool AlreadyStacked { get; set; }

	[DataMember(Order = 2)]
	private string SerializedResultTables { get; set; }

	[DataMember(Name = "mResultTables", Order = 2)]
	private List<KeyValuePair<string, ResultTable>> WireResultTables
	{
		get
		{
			if (RemainingDeserializationSkips > 0 && SPKillSwitch.IsActivated(DontSerializedResultTableStringKillSwitch, "2/1/2018", "DontSerializedResultTableStringKillSwitch"))
			{
				return null;
			}
			return GetResultTablesForSerialization();
		}
		set
		{
			mResultTables = new List<ResultTable>();
			if (value == null)
			{
				return;
			}
			foreach (KeyValuePair<string, ResultTable> item in value)
			{
				mResultTables.Add(item.Value);
			}
		}
	}

	[DataMember(Name = "m_ResultTables")]
	private Dictionary<ResultType, ResultTable> WireResultTablesO14Proxy
	{
		get
		{
			if (!ShouldSerializeO14TablesMember)
			{
				return null;
			}
			if (m_ObsoleteResultTables != null)
			{
				return m_ObsoleteResultTables;
			}
			return mResultTables.Where((ResultTable table) => table.QueryId != null && (table.QueryId.Equals(QueryId, StringComparison.Ordinal) || table.QueryId.Equals("BestBet Query", StringComparison.Ordinal))).ToDictionary((ResultTable t) => t.ResultType);
		}
		set
		{
			m_ObsoleteResultTables = value;
		}
	}

	[DataMember(Name = "Properties", Order = 2)]
	private IDictionary<string, object> WireProperties
	{
		get
		{
			return _Properties.GetDictionaryForSerialization();
		}
		set
		{
			_Properties = new PropertyBag<ResultTableCollection>(this);
			foreach (KeyValuePair<string, object> item in value)
			{
				_Properties.InternalSet(item.Key, item.Value);
			}
		}
	}

	private bool ShouldSerializeO14TablesMember { get; set; }

	[DataMember(Order = 2)]
	internal int RemainingDeserializationSkips { get; set; }

	[ClientCallable]
	public ResultTableCollection()
	{
		mResultTables = new List<ResultTable>();
		m_KeywordInformation = new KeywordInformation();
		_Properties = new PropertyBag<ResultTableCollection>(this);
		RemainingDeserializationSkips = -1;
	}

	internal ResultTableCollection(bool shouldOptimizeSerialization)
		: this()
	{
		if (shouldOptimizeSerialization)
		{
			OptimizeSerialization();
		}
	}

	public void Add(ResultTable resultTable)
	{
		mResultTables.Add(resultTable);
	}

	public IEnumerator<ResultTable> GetEnumerator()
	{
		return GetEnumeratorInternal(null);
	}

	internal IEnumerator<ResultTable> GetEnumeratorInternal(Dictionary<string, EnumerationPositionMap> recordMaps)
	{
		if (O14BackwardsCompatibleMode)
		{
			return BackwardsCompatibleResultTablesEnumerator();
		}
		if (Properties.ContainsKey("EnableInterleaving") && (bool)Properties["EnableInterleaving"] && !AlreadyInterleaved)
		{
			return GetInterleavedResults(recordMaps).GetEnumerator();
		}
		if (Properties.ContainsKey("EnableStacking") && (bool)Properties["EnableStacking"] && !AlreadyStacked)
		{
			return GetStackedResults(recordMaps).GetEnumerator();
		}
		return mResultTables.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal IEnumerable<ResultTable> GetNonInterleavedResultTables()
	{
		return mResultTables;
	}

	private IEnumerator<ResultTable> BackwardsCompatibleResultTablesEnumerator()
	{
		List<ResultTable> list = BackwardsCompatibleResultTables();
		return list.GetEnumerator();
	}

	private List<ResultTable> BackwardsCompatibleResultTables()
	{
		List<ResultTable> list = new List<ResultTable>();
		ResultType resultType = ResultType.None;
		foreach (ResultTable mResultTable in mResultTables)
		{
			if (mResultTable.ResultType == ResultType.Extended || (mResultTable.ResultType & resultType) != ResultType.None)
			{
				ULS.SendTraceTag(911438u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "O14 Search app is trying to ennumerate the ResultsTableCollection, but incompatible ResultTables were returned!Ignoring the incompatible table (TableType={0}) and moving on. This is most likely a bug.", mResultTable.TableType);
				continue;
			}
			if (mResultTable.QueryId.Equals(QueryId) && (mResultTable.ResultType & RequestedTypes) != ResultType.None)
			{
				list.Add(mResultTable);
				continue;
			}
			if (mResultTable.QueryId.Equals("BestBet Query") && (mResultTable.ResultType & RequestedTypes) != ResultType.None)
			{
				list.Add(mResultTable);
				continue;
			}
			ULS.SendTraceTag(1085898u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "O14 Search app is trying to ennumerate the ResultsTableCollection, but extra ResultTables were returned!Ignoring the extra table (TableType={0}) and moving on. Query Id: {1} QueryRuleId: {2}", mResultTable.TableType, mResultTable.QueryId, mResultTable.QueryRuleId);
		}
		return list;
	}

	[Obsolete("Use Exists(string tableType) instead.")]
	public bool Exists(ResultType requestedType)
	{
		List<ResultTable> list = mResultTables;
		if (O14BackwardsCompatibleMode)
		{
			list = BackwardsCompatibleResultTables();
		}
		return list.Exists((ResultTable table) => MatchResultType(table, requestedType));
	}

	public bool Exists(string tableType)
	{
		List<ResultTable> list = mResultTables;
		if (O14BackwardsCompatibleMode)
		{
			list = BackwardsCompatibleResultTables();
		}
		return list.Exists((ResultTable table) => MatchStringProperty(table, "TableType", tableType));
	}

	public IEnumerable<ResultTable> Filter(string propertyName, object value)
	{
		if (value is string)
		{
			return from table in mResultTables
				where MatchStringProperty(table, propertyName, (string)value)
				orderby table.Order
				select table;
		}
		return from table in mResultTables
			where table.Properties.ContainsKey(propertyName) && table.Properties[propertyName] != null && table.Properties[propertyName].Equals(value)
			orderby table.Order
			select table;
	}

	public IEnumerable<ResultTable> Filter(string queryId, string propertyName, object value)
	{
		if (value is string)
		{
			return from table in mResultTables
				where MatchStringProperty(table, propertyName, (string)value) && MatchStringProperty(table, "QueryId", queryId)
				orderby table.Order
				select table;
		}
		return from table in mResultTables
			where MatchStringProperty(table, "QueryId", queryId) && table.Properties.ContainsKey(propertyName) && table.Properties[propertyName] != null && table.Properties[propertyName].Equals(value)
			orderby table.Order
			select table;
	}

	public IEnumerable<ResultTable> Filter(string propertyName, string value)
	{
		return from table in mResultTables
			where MatchStringProperty(table, propertyName, value)
			orderby table.Order
			select table;
	}

	public IEnumerable<ResultTable> FilterEnumerator(string propertyName, string value)
	{
		return from table in this
			where MatchStringProperty(table, propertyName, value)
			orderby table.Order
			select table;
	}

	internal void SetSpellingSuggestion(string strSpellingSuggestion)
	{
		if (SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)m_searchApp) == SPPartitionOptions.UniquePartitionPerSubscription)
		{
			m_strSpellingSuggestion = null;
		}
		else
		{
			m_strSpellingSuggestion = strSpellingSuggestion;
		}
	}

	private List<KeyValuePair<string, ResultTable>> GetResultTablesForSerialization()
	{
		return mResultTables.Select((ResultTable table) => new KeyValuePair<string, ResultTable>(table.TableType, table)).ToList();
	}

	private static bool MatchResultType(ResultTable table, ResultType resultTypeToMatch)
	{
		if (TableTypeToResultTypeMapper.ContainsKey(table.TableType))
		{
			ResultType resultType = TableTypeToResultTypeMapper[table.TableType];
			return (resultType & resultTypeToMatch) != 0;
		}
		return false;
	}

	private static bool MatchStringProperty(ResultTable table, string propertyName, string value)
	{
		if (table.Properties.ContainsKey(propertyName) && table.Properties[propertyName] is string x && StringComparer.OrdinalIgnoreCase.Equals(x, value))
		{
			return true;
		}
		return false;
	}

	private static List<Type> GetExplicitKnownTypes()
	{
		return PropertyBag.GetExplicitKnownTypes();
	}

	private IEnumerable<ResultTable> GetInterleavedResults(Dictionary<string, EnumerationPositionMap> recordMaps)
	{
		ULS.SendTraceTag(1380362u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ResultsTableCollection.GetInterleavedResults called");
		if (interleavedResultTables == null)
		{
			interleavedResultTables = new List<ResultTable>();
			ResultTable resultTable = mResultTables.Where((ResultTable table) => MatchStringProperty(table, "TableType", "InterleavedResults")).FirstOrDefault();
			string queryId = null;
			if (Properties.ContainsKey("QueryId"))
			{
				queryId = (string)Properties["QueryId"];
			}
			if (resultTable == null || resultTable.RowCount == 0)
			{
				ResultTable resultTable2 = GetResultTable("RelevantResults", queryId, includeAllRecords: true, recordMaps);
				if (resultTable2 != null)
				{
					resultTable2.Properties["IsFirstBlockInSubstrate"] = true;
					resultTable2.Properties["IsLastBlockInSubstrate"] = true;
					resultTable2.Properties["StartRecord"] = 0;
					interleavedResultTables.Add(resultTable2);
				}
			}
			else
			{
				ResultTable resultTable3 = null;
				string a = null;
				string a2 = null;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				while (resultTable.Read())
				{
					bool flag4 = false;
					string text = resultTable.GetString(resultTable.GetOrdinal("QueryId"));
					string text2 = resultTable.GetString(resultTable.GetOrdinal("ResultsTableType"));
					bool boolean = resultTable.GetBoolean(resultTable.GetOrdinal("IncludeAllRecords"));
					if (string.Equals(a, text, StringComparison.OrdinalIgnoreCase) && string.Equals(a2, text2, StringComparison.OrdinalIgnoreCase) && !flag && !boolean)
					{
						flag4 = true;
					}
					ResultTable resultTable4 = GetResultTable(text2, text, boolean, recordMaps, resultTable.GetInt32(resultTable.GetOrdinal("StartRecord")), resultTable.GetInt32(resultTable.GetOrdinal("NumberOfRecords")), flag4 ? resultTable3 : null);
					bool flag5 = false;
					if (resultTable4 != null && resultTable4.Properties.ContainsKey("IsPinnedResultBlock"))
					{
						flag5 = (bool)resultTable4.Properties["IsPinnedResultBlock"];
					}
					bool flag6 = !flag5 && string.Equals(text2, "RelevantResults", StringComparison.OrdinalIgnoreCase);
					if (resultTable4 != null)
					{
						resultTable4.Properties["IsLastBlockInSubstrate"] = resultTable.GetBoolean(resultTable.GetOrdinal("IsLastBlockInSubstrate"));
						if (!flag4)
						{
							resultTable4.Properties["IsFirstBlockInSubstrate"] = resultTable.GetBoolean(resultTable.GetOrdinal("IsFirstBlockInSubstrate"));
							resultTable4.Properties["IsFirstPinnedResultBlock"] = !flag2 && flag5;
							resultTable4.Properties["IsLastPinnedResultBlock"] = !flag2 && flag5;
							resultTable4.Properties["IsFirstRankedResultBlock"] = !flag3 && flag6;
							resultTable4.Properties["IsLastRankedResultBlock"] = !flag3 && flag6;
							interleavedResultTables.Add(resultTable4);
						}
						if (resultTable3 != null)
						{
							resultTable3.Properties["IsLastPinnedResultBlock"] = flag2 && !flag5;
							resultTable3.Properties["IsLastRankedResultBlock"] = flag3 && !flag6;
						}
					}
					a = text;
					a2 = text2;
					flag = boolean;
					resultTable3 = resultTable4;
					flag2 = flag5;
					flag3 = flag6;
				}
			}
		}
		return interleavedResultTables.AsEnumerable();
	}

	private IEnumerable<ResultTable> GetStackedResults(Dictionary<string, EnumerationPositionMap> recordMaps)
	{
		ULS.SendTraceTag(1380363u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ResultsTableCollection.GetStackedResults called");
		List<ResultTable> list = new List<ResultTable>();
		ResultTable resultTable = mResultTables.Where((ResultTable table) => MatchStringProperty(table, "TableType", "StackedResults")).FirstOrDefault();
		string queryId = null;
		if (Properties.ContainsKey("QueryId"))
		{
			queryId = (string)Properties["QueryId"];
		}
		if (resultTable == null || resultTable.RowCount == 0)
		{
			ResultTable resultTable2 = GetResultTable("RelevantResults", queryId, includeAllRecords: true, recordMaps);
			if (resultTable2 != null)
			{
				resultTable2.Properties["IsFirstBlockInSubstrate"] = true;
				resultTable2.Properties["IsLastBlockInSubstrate"] = true;
				resultTable2.Properties["StartRecord"] = 0;
				list.Add(resultTable2);
			}
		}
		else
		{
			string text = "";
			ResultTable resultTable3 = null;
			ResultTable resultTable4 = null;
			while (resultTable.Read())
			{
				ResultTable resultTable5 = GetResultTable(resultTable.GetString(resultTable.GetOrdinal("ResultsTableType")), resultTable.GetString(resultTable.GetOrdinal("QueryId")), resultTable.GetBoolean(resultTable.GetOrdinal("IncludeAllRecords")), recordMaps, resultTable.GetInt32(resultTable.GetOrdinal("StartRecord")), resultTable.GetInt32(resultTable.GetOrdinal("NumberOfRecords")));
				if (resultTable5 == null)
				{
					continue;
				}
				string tableType = resultTable5.TableType;
				resultTable.GetString(resultTable.GetOrdinal("QueryId"));
				if (tableType == "RelevantResults")
				{
					ULS.SendTraceTag(1380364u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"ResultsTableCollection.GetStackedResults: Adding result table to substrate stack: TableType={resultTable5.TableType}, RowCount={resultTable5.Table.Rows.Count}, QueryId={resultTable5.QueryId}");
					bool flag = resultTable4 == null;
					resultTable4 = MergeResultTablesForStacking(resultTable4, resultTable5, isRelevantResults: true, recordMaps != null);
					if (flag)
					{
						list.Add(resultTable4);
					}
					text = tableType;
				}
				else if (tableType == text && tableType != "RelevantResults" && tableType != "SpecialTermResults" && tableType != "DefinitionResults" && tableType != "RefinementResults" && tableType != "InterleavingInformation" && tableType != "PersonalFavoriteResults")
				{
					ULS.SendTraceTag(1380365u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"ResultsTableCollection.GetStackedResults: Adding result table to stack: TableType={resultTable5.TableType}, RowCount={resultTable5.Table.Rows.Count}, QueryId={resultTable5.QueryId} ");
					resultTable3 = MergeResultTablesForStacking(resultTable3, resultTable5, isRelevantResults: false, recordMaps != null);
				}
				else
				{
					resultTable3 = MergeResultTablesForStacking(null, resultTable5, isRelevantResults: false, recordMaps != null);
					list.Add(resultTable3);
					text = tableType;
				}
			}
		}
		return list.AsEnumerable();
	}

	private ResultTable MergeResultTablesForStacking(ResultTable target, ResultTable source, bool isRelevantResults, bool storeQueryId)
	{
		if (target == null)
		{
			DataTable dataTable = source.Table.Clone();
			target = new ResultTable(dataTable, source.TableType, dataTable.Rows.Count, 0, source.IsTotalRowsExact, source.TimeZoneID);
		}
		else
		{
			foreach (DataColumn column2 in source.Table.Columns)
			{
				if (!target.ContainsColumn(column2.ColumnName))
				{
					DataColumn column = new DataColumn(column2.ColumnName, column2.DataType);
					target.AddColumn(column);
				}
			}
		}
		if (!SPKillSwitch.IsActivated(DocIdLongFieldResultTableCollectionKillSwitch, "06/26/2017", "DocIdLongFieldResultTableCollectionKillSwitch"))
		{
			bool flag = false;
			bool flag2 = false;
			string text = "DocId";
			string text2 = "DocIdNew";
			if (target.ContainsColumn(text))
			{
				flag = true;
				DataColumn dataColumn2 = target.Table.Columns[text];
				if (dataColumn2.GetType() != typeof(long))
				{
					flag2 = true;
					target.Table.Columns.Add(text2, typeof(long));
					foreach (DataRow row in target.Table.Rows)
					{
						try
						{
							row[text2] = Convert.ToInt64(row[text]);
						}
						catch (OverflowException ex)
						{
							ULS.SendTraceTag(23635785u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DocId cast exception to Int64: {0}", ex.ToString());
						}
					}
					target.RemoveColumn(text);
					target.RenameColumn(text2, text);
					ULS.SendTraceTag(23635786u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"ResultsTableCollection, changing type of DocId field, containsDocIdField: {flag} typeIsNotInt64: {flag2}");
				}
			}
		}
		if (!target.ContainsColumn("QueryRuleId"))
		{
			Guid empty = Guid.Empty;
			target.AddColumn(new DataColumn("QueryRuleId", empty.GetType()));
		}
		if (storeQueryId && !target.Table.Columns.Contains("QueryId"))
		{
			target.AddColumn(new DataColumn("QueryId", typeof(string)));
		}
		foreach (DataRow row2 in source.Table.Rows)
		{
			DataRow dataRow3 = target.Table.NewRow();
			foreach (DataColumn column3 in source.Table.Columns)
			{
				dataRow3[column3.ColumnName] = row2[column3.ColumnName];
			}
			dataRow3["QueryRuleId"] = source.QueryRuleId;
			if (storeQueryId)
			{
				dataRow3["QueryId"] = source.QueryId;
			}
			target.Table.Rows.Add(dataRow3);
		}
		if (target.Properties_Client.Count() == 0)
		{
			if (isRelevantResults)
			{
				if (source.QueryId.Equals(QueryId))
				{
					source.CopyPropertiesTo(target, _stackManualProperties);
				}
			}
			else
			{
				source.CopyPropertiesTo(target, _stackManualProperties);
			}
		}
		target.RowCount = target.Table.Rows.Count;
		int num = source.TotalRows;
		int num2 = source.TotalRowsIncludingDuplicates;
		if (source.QueryId != QueryId)
		{
			num = source.ResultRows.Count;
			num2 = source.ResultRows.Count;
		}
		target.TotalRows += num;
		target.TotalRowsIncludingDuplicates += num2;
		return target;
	}

	private static EnumerationPositionMap GetEnumerationPositionMap(Dictionary<string, EnumerationPositionMap> recordMaps, string tableType, string queryId, ResultTable table)
	{
		string key = EnumerationPositionMap.FormatKey(tableType, queryId);
		EnumerationPositionMap value = null;
		if (!recordMaps.TryGetValue(key, out value))
		{
			value = (recordMaps[key] = new EnumerationPositionMap(table));
		}
		return value;
	}

	private ResultTable GetResultTable(string tableType, string queryId, bool includeAllRecords, Dictionary<string, EnumerationPositionMap> recordMaps, int startRecord = 0, int numRecords = 0, ResultTable mergeToTable = null)
	{
		ResultTable resultTable = mergeToTable;
		ResultTable resultTable2 = mResultTables.Where((ResultTable table) => MatchStringProperty(table, "TableType", tableType) && MatchStringProperty(table, "QueryId", queryId)).FirstOrDefault();
		if (includeAllRecords)
		{
			if (resultTable2 != null)
			{
				resultTable = resultTable2;
				resultTable.Properties["StartRecord"] = 0;
				if (recordMaps != null)
				{
					EnumerationPositionMap enumerationPositionMap = GetEnumerationPositionMap(recordMaps, tableType, queryId, resultTable2);
					for (int num = 0; num < resultTable2.Table.Rows.Count; num++)
					{
						enumerationPositionMap.SetRowPosition(resultTable2.Table.Rows[num], num);
					}
				}
			}
		}
		else if (startRecord > 0 && numRecords > 0)
		{
			DataTable dataTable = ((resultTable != null) ? resultTable.Table : resultTable2.Table.Clone());
			EnumerationPositionMap enumerationPositionMap2 = null;
			if (recordMaps != null)
			{
				enumerationPositionMap2 = GetEnumerationPositionMap(recordMaps, tableType, queryId, resultTable2);
			}
			int num2 = Math.Min(startRecord + numRecords, resultTable2.Table.Rows.Count + 1);
			for (int num3 = startRecord; num3 < num2; num3++)
			{
				dataTable.ImportRow(resultTable2.Table.Rows[num3 - 1]);
				if (recordMaps != null)
				{
					enumerationPositionMap2.SetRowPosition(resultTable2.Table.Rows[num3 - 1], num3 - 1);
				}
			}
			if (resultTable == null)
			{
				resultTable = new ResultTable(dataTable, resultTable2.TableType, numRecords, resultTable2.TotalRows, resultTable2.IsTotalRowsExact, resultTable2.TimeZoneID);
				resultTable2.CopyPropertiesTo(resultTable, null);
				resultTable.QueryId = resultTable2.QueryId;
				if (resultTable2.Properties.ContainsKey("RenderTemplateId"))
				{
					resultTable.Properties["RenderTemplateId"] = resultTable2.Properties["RenderTemplateId"];
				}
				resultTable.Properties["StartRecord"] = startRecord - 1;
			}
		}
		return resultTable;
	}

	[OnDeserializing]
	private void OnDeserializingMethod(StreamingContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			_DeserializationStopwatch = Stopwatch.StartNew();
		}
	}

	internal void EnsureDeserialized()
	{
		string serializedResultTables = SerializedResultTables;
		SerializedResultTables = null;
		if (serializedResultTables != null)
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(List<KeyValuePair<string, ResultTable>>), GetExplicitKnownTypes());
			byte[] bytes = Encoding.UTF8.GetBytes(serializedResultTables);
			using MemoryStream stream = new MemoryStream(bytes);
			WireResultTables = (List<KeyValuePair<string, ResultTable>>)dataContractSerializer.ReadObject(stream);
		}
		RemainingDeserializationSkips = 0;
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		RemainingDeserializationSkips--;
		if (!string.IsNullOrEmpty(SerializedResultTables) && RemainingDeserializationSkips == 0)
		{
			EnsureDeserialized();
		}
		if (_DeserializationStopwatch != null)
		{
			_DeserializationStopwatch.Stop();
			ULS.SendTraceTag(1664270u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ResultTableCollection deserialization for QueryId {0} took {1} ms", QueryId, _DeserializationStopwatch.ElapsedMilliseconds);
			_DeserializationStopwatch = null;
		}
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			_SerializationStopwatch = Stopwatch.StartNew();
		}
		if (SPSearchUtility.IsVersionO14(ContractVersion))
		{
			RemainingDeserializationSkips = -1;
			ShouldSerializeO14TablesMember = true;
			return;
		}
		ShouldSerializeO14TablesMember = false;
		if (mResultTables == null || !string.IsNullOrEmpty(SerializedResultTables) || !SPKillSwitch.IsActivated(DontSerializedResultTableStringKillSwitch, "2/1/2018", "DontSerializedResultTableStringKillSwitch"))
		{
			return;
		}
		ShouldSerializeO14TablesMember = false;
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(List<KeyValuePair<string, ResultTable>>), GetExplicitKnownTypes());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, GetResultTablesForSerialization());
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		SerializedResultTables = Encoding.UTF8.GetString(array);
	}

	[OnSerialized]
	private void OnSerializedMethod(StreamingContext context)
	{
		if (_SerializationStopwatch != null)
		{
			_SerializationStopwatch.Stop();
			ULS.SendTraceTag(1978454u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ResultTableCollection serialization for QueryId {0} took {1} ms", QueryId, _SerializationStopwatch.ElapsedMilliseconds);
			_SerializationStopwatch = null;
		}
		if (!SPKillSwitch.IsActivated(ClearSerializedResultTableStringKillSwitch, "1/31/2018", "ClearSerializedResultTableStringKillSwitch"))
		{
			SerializedResultTables = null;
		}
	}

	internal void OptimizeSerialization()
	{
		RemainingDeserializationSkips = 2;
	}

	public void ReorderToGeoLocation()
	{
	}

	internal void InternalReorderToGeoLocation(string geoLocation)
	{
		mResultTables.Sort(new GeoLocationSorter(geoLocation));
	}
}
