using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType("GetQueryPropertiesKnownTypes")]
public abstract class QueryProperties : IPropertyCollection, IReadOnlyPropertyCollection, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ICloneable
{
	private const int CharactersPerSentence = 90;

	private const int MaxSummaryLength = 10000;

	private QueryAuthenticationType _AuthenticationType;

	private Guid _CorrelationId;

	private CultureInfo _Culture;

	private bool _EnableNicknames;

	private bool _EnablePhonetic;

	private bool _EnableStemming;

	private bool _EnableOrderingHitHighlightedProperty;

	private int _HitHighlightedMultivaluePropertyLimit;

	private StringCollection _HitHighlightedProperties;

	private bool _IgnoreAllNoiseQuery;

	private KeywordInclusion _KeywordInclusion;

	private int _LCID;

	private QueryHint _QueryHint;

	private string _QueryText;

	private string _QueryTemplate;

	private string _OriginalQueryText;

	private string _RankingModeId;

	private ResultType _ResultTypes;

	private int _RowLimit;

	private int _RowsPerPage;

	private string _Sid;

	private Guid _SiteId;

	private Guid _WebId;

	private Guid _FarmId;

	private int _StartRow;

	private int _SummaryLength;

	private int _MaxSnippetLength;

	private int _DesiredSnippetLength;

	private int _Timeout;

	private int _TimeZoneID;

	private int _TotalRowsExactMinimum;

	private bool _TrimDuplicates;

	private SPUrlZone _UrlZone;

	private AlertInfo _AlertInfo;

	private bool _MergeWithDefaultPartition;

	private PagingCookie _PagingCookie;

	private Guid _PartitionId;

	private QueryPersonalizationData _PersonalizationData;

	private Uri _DirectImsEndpointUri;

	private SearchProvider _ResultsProvider;

	private int _WcfTimeout;

	private string _ResultsUrl;

	private string _QueryTag;

	private bool _ShowPeopleNameSuggestions;

	private bool _PropertiesInitialized;

	private string _Id;

	private Guid _SourceId;

	private bool _BestBetQuery;

	private short _Priority;

	private Guid _IntentQueryId;

	private bool _BypassResultTypes;

	private string _WebTemplate;

	private bool _IsUserAdmin;

	private int _MaxTimeout;

	private int _MaxRowLimit;

	private string _RootWebTemplate;

	private int _UseOLSQuery;

	private string _OLSQuerySession;

	private int _SPHomeMaxQueryTextLength = 16384;

	protected bool _deserializing;

	internal static readonly string SearchApplicationIdKey = "SearchApplicationId";

	internal static readonly string FilterUserTimestampKey = "FilterUserTimestamp";

	private bool _EnableInterleaving = true;

	private bool _EnableQueryRules = true;

	private bool? _EnableResultBlocksOnAllPages = null;

	private bool? _EnableResultBlocksOnRefinement = null;

	internal PropertyBag _Properties;

	[DataMember(Order = 2)]
	private IDictionary<string, object> Properties
	{
		get
		{
			if (RemainingDeserializationSkips > 0)
			{
				return null;
			}
			return _Properties.GetDictionaryForSerialization();
		}
		set
		{
			_Properties = BuildBag();
			if (value == null)
			{
				return;
			}
			foreach (KeyValuePair<string, object> item in value)
			{
				_Properties.InternalSet(item.Key, item.Value);
			}
		}
	}

	[DataMember(Order = 2)]
	internal int RemainingDeserializationSkips { get; set; }

	[DataMember(Order = 2)]
	internal string SerializedPropertyBag { get; set; }

	[DataMember]
	public StringCollection HitHighlightedProperties
	{
		get
		{
			return _HitHighlightedProperties;
		}
		internal set
		{
			_HitHighlightedProperties = value;
		}
	}

	[PropertyBagDataMember]
	public bool EnableOrderingHitHighlightedProperty
	{
		get
		{
			return _EnableOrderingHitHighlightedProperty;
		}
		set
		{
			_EnableOrderingHitHighlightedProperty = value;
		}
	}

	[PropertyBagDataMember]
	public int HitHighlightedMultivaluePropertyLimit
	{
		get
		{
			return _HitHighlightedMultivaluePropertyLimit;
		}
		set
		{
			_HitHighlightedMultivaluePropertyLimit = value;
		}
	}

	[DataMember]
	public SPUrlZone UrlZone
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _UrlZone;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_UrlZone = value;
		}
	}

	[DataMember]
	public QueryAuthenticationType AuthenticationType
	{
		get
		{
			return _AuthenticationType;
		}
		set
		{
			_AuthenticationType = value;
		}
	}

	[DataMember]
	public string QueryText
	{
		get
		{
			return _QueryText;
		}
		set
		{
			if (value == null)
			{
				_QueryText = string.Empty;
				return;
			}
			if (!_deserializing)
			{
				ValidateQueryTextMaxLength(value.Length, "QueryText");
			}
			_QueryText = value;
		}
	}

	[PropertyBagDataMember]
	public string QueryTemplate
	{
		get
		{
			return _QueryTemplate;
		}
		set
		{
			if (value == null)
			{
				_QueryTemplate = string.Empty;
				return;
			}
			if (!_deserializing)
			{
				ValidateQueryTextMaxLength(value.Length, "QueryTemplate");
			}
			_QueryTemplate = value;
		}
	}

	[PropertyBagIgnored]
	public Dictionary<string, bool> QueryTemplateParameters
	{
		get
		{
			Dictionary<string, bool> result = new Dictionary<string, bool>();
			if (!string.IsNullOrEmpty(_QueryTemplate))
			{
				return QueryTemplateHelper.GetTemplateParameters(_QueryTemplate);
			}
			return result;
		}
	}

	[PropertyBagDataMember]
	public string OriginalQueryText
	{
		get
		{
			return _OriginalQueryText;
		}
		internal set
		{
			_OriginalQueryText = value;
		}
	}

	[DataMember]
	public bool EnableStemming
	{
		get
		{
			return _EnableStemming;
		}
		set
		{
			_EnableStemming = value;
		}
	}

	[DataMember]
	public int UseOLSQuery
	{
		get
		{
			return _UseOLSQuery;
		}
		set
		{
			_UseOLSQuery = value;
		}
	}

	[DataMember]
	public string OLSQuerySession
	{
		get
		{
			return _OLSQuerySession;
		}
		set
		{
			_OLSQuerySession = value;
		}
	}

	[DataMember]
	public bool EnablePhonetic
	{
		get
		{
			return _EnablePhonetic;
		}
		set
		{
			_EnablePhonetic = value;
		}
	}

	[DataMember]
	public bool EnableNicknames
	{
		get
		{
			return _EnableNicknames;
		}
		set
		{
			_EnableNicknames = value;
		}
	}

	[DataMember]
	public bool IgnoreAllNoiseQuery
	{
		get
		{
			return _IgnoreAllNoiseQuery;
		}
		set
		{
			_IgnoreAllNoiseQuery = value;
		}
	}

	[DataMember]
	public bool TrimDuplicates
	{
		get
		{
			return _TrimDuplicates;
		}
		set
		{
			_TrimDuplicates = value;
		}
	}

	[DataMember]
	public int StartRow
	{
		get
		{
			return _StartRow;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("StartRow", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyBelowMinimumValue_Error), new object[1] { 0 }));
			}
			_StartRow = value;
		}
	}

	[DataMember]
	public int RowLimit
	{
		get
		{
			return _RowLimit;
		}
		set
		{
			if (!_deserializing)
			{
				ValidateRowLimit(value);
			}
			_RowLimit = value;
		}
	}

	[DataMember]
	public int RowsPerPage
	{
		get
		{
			if (_RowsPerPage < 1)
			{
				return RowLimit;
			}
			return _RowsPerPage;
		}
		set
		{
			_RowsPerPage = value;
		}
	}

	[DataMember]
	public int TotalRowsExactMinimum
	{
		get
		{
			return _TotalRowsExactMinimum;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("TotalRowsExactMinimum", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyBelowMinimumValue_Error), new object[1] { 0 }));
			}
			_TotalRowsExactMinimum = value;
		}
	}

	[DataMember]
	public int SummaryLength
	{
		get
		{
			return _SummaryLength;
		}
		set
		{
			if (value < 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("SummaryLength", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyOutOfSpecifiedValidRange_Error), new object[2] { 0, 10000 }));
			}
			_SummaryLength = value;
		}
	}

	[PropertyBagDataMember]
	public int MaxSnippetLength
	{
		get
		{
			return _MaxSnippetLength;
		}
		set
		{
			if (value < 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("MaxSnippetLength", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyOutOfSpecifiedValidRange_Error), new object[2] { 0, 10000 }));
			}
			_MaxSnippetLength = value;
		}
	}

	[PropertyBagDataMember]
	public int DesiredSnippetLength
	{
		get
		{
			return _DesiredSnippetLength;
		}
		set
		{
			if (value < 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("DesiredSnippetLength", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyOutOfSpecifiedValidRange_Error), new object[2] { 0, 10000 }));
			}
			_DesiredSnippetLength = value;
		}
	}

	[DataMember]
	public int Timeout
	{
		get
		{
			return _Timeout;
		}
		set
		{
			if (!_deserializing)
			{
				if (ValidateTimeout(value))
				{
					_Timeout = value;
				}
				if (_Timeout == 0)
				{
					_WcfTimeout = 0;
				}
				else if (_Timeout > 120000 && _WcfTimeout == 120000)
				{
					_WcfTimeout = _Timeout;
				}
			}
			else
			{
				_Timeout = value;
			}
		}
	}

	[DataMember]
	public int WcfTimeout
	{
		get
		{
			return _WcfTimeout;
		}
		set
		{
			_WcfTimeout = value;
		}
	}

	[DataMember]
	public KeywordInclusion KeywordInclusion
	{
		get
		{
			return _KeywordInclusion;
		}
		set
		{
			_KeywordInclusion = value;
		}
	}

	public CultureInfo Culture
	{
		get
		{
			if (_Culture != null)
			{
				return _Culture;
			}
			try
			{
				_Culture = new CultureInfo(_LCID);
			}
			catch
			{
			}
			return _Culture;
		}
		set
		{
			_Culture = value;
			if (value != null)
			{
				_LCID = value.LCID;
			}
		}
	}

	[DataMember]
	public string RankingModelId
	{
		get
		{
			return _RankingModeId;
		}
		set
		{
			_RankingModeId = value;
		}
	}

	[DataMember]
	public ResultType ResultTypes
	{
		get
		{
			return _ResultTypes;
		}
		set
		{
			_ResultTypes = value;
		}
	}

	[DataMember]
	public QueryHint Hint
	{
		get
		{
			return _QueryHint;
		}
		set
		{
			_QueryHint = value;
		}
	}

	[DataMember]
	public Guid SiteId
	{
		get
		{
			return _SiteId;
		}
		set
		{
			_SiteId = value;
		}
	}

	[DataMember]
	public Guid WebId
	{
		get
		{
			return _WebId;
		}
		set
		{
			_WebId = value;
		}
	}

	[DataMember]
	public Guid FarmId
	{
		get
		{
			return _FarmId;
		}
		set
		{
			_FarmId = value;
		}
	}

	[DataMember]
	public string Sid
	{
		get
		{
			return _Sid;
		}
		set
		{
			_Sid = value;
		}
	}

	[DataMember]
	public Guid CorrelationId
	{
		get
		{
			return _CorrelationId;
		}
		set
		{
			_CorrelationId = value;
		}
	}

	[DataMember]
	[Obsolete("This member is replaced by the query property bag, using the keys SearchAlert.PropBagKey_ChangeType and SearchAlert.PropBagKey_AlertBaselineTime.")]
	public AlertInfo AlertInfo
	{
		get
		{
			return _AlertInfo;
		}
		set
		{
			_AlertInfo = value;
		}
	}

	[DataMember]
	public QueryPersonalizationData PersonalizationData
	{
		get
		{
			return _PersonalizationData;
		}
		set
		{
			_PersonalizationData = value;
		}
	}

	[DataMember(Order = 3)]
	public Uri DirectImsEndpointUri
	{
		get
		{
			return _DirectImsEndpointUri;
		}
		set
		{
			_DirectImsEndpointUri = value;
		}
	}

	[DataMember]
	public Guid PartitionId
	{
		get
		{
			return _PartitionId;
		}
		set
		{
			_PartitionId = value;
		}
	}

	[DataMember]
	public bool MergeWithDefaultPartition
	{
		get
		{
			return _MergeWithDefaultPartition;
		}
		set
		{
			_MergeWithDefaultPartition = value;
		}
	}

	[DataMember]
	public PagingCookie PagingCookie
	{
		get
		{
			return _PagingCookie;
		}
		set
		{
			_PagingCookie = value;
		}
	}

	[DataMember]
	public SearchProvider ResultsProvider
	{
		get
		{
			return _ResultsProvider;
		}
		set
		{
			_ResultsProvider = value;
		}
	}

	[PropertyBagDataMember]
	public string Id
	{
		get
		{
			return _Id;
		}
		set
		{
			_Id = value;
		}
	}

	[PropertyBagDataMember]
	public Guid SourceId
	{
		get
		{
			return _SourceId;
		}
		set
		{
			_SourceId = value;
			VerifySourceIdIsValidForLicenseContext();
		}
	}

	[PropertyBagDataMember]
	public bool BestBetQuery
	{
		get
		{
			return _BestBetQuery;
		}
		set
		{
			_BestBetQuery = value;
		}
	}

	[PropertyBagDataMember]
	public bool ShowPeopleNameSuggestions
	{
		get
		{
			return _ShowPeopleNameSuggestions;
		}
		set
		{
			_ShowPeopleNameSuggestions = value;
		}
	}

	[PropertyBagDataMember]
	public string ResultsUrl
	{
		get
		{
			return _ResultsUrl;
		}
		set
		{
			_ResultsUrl = value;
		}
	}

	[PropertyBagDataMember]
	public string QueryTag
	{
		get
		{
			return _QueryTag;
		}
		set
		{
			_QueryTag = value;
		}
	}

	[PropertyBagDataMember]
	public bool EnableInterleaving
	{
		get
		{
			return _EnableInterleaving;
		}
		set
		{
			_EnableInterleaving = value;
		}
	}

	[PropertyBagDataMember]
	public bool EnableQueryRules
	{
		get
		{
			return _EnableQueryRules;
		}
		set
		{
			_EnableQueryRules = value;
		}
	}

	[PropertyBagDataMember]
	public bool? EnableResultBlocksOnAllPages
	{
		get
		{
			EnsureInitialized();
			return _EnableResultBlocksOnAllPages;
		}
		set
		{
			EnsureInitialized();
			_EnableResultBlocksOnAllPages = value;
		}
	}

	[PropertyBagDataMember]
	public bool? EnableResultBlocksOnRefinement
	{
		get
		{
			EnsureInitialized();
			return _EnableResultBlocksOnRefinement;
		}
		set
		{
			EnsureInitialized();
			_EnableResultBlocksOnRefinement = value;
		}
	}

	[PropertyBagDataMember]
	public short Priority
	{
		get
		{
			return _Priority;
		}
		set
		{
			_Priority = value;
		}
	}

	[PropertyBagDataMember]
	public Guid IntentQueryId
	{
		get
		{
			return _IntentQueryId;
		}
		set
		{
			_IntentQueryId = value;
		}
	}

	[PropertyBagDataMember]
	public bool BypassResultTypes
	{
		get
		{
			return _BypassResultTypes;
		}
		set
		{
			_BypassResultTypes = value;
		}
	}

	[PropertyBagDataMember]
	public bool ProcessBestBets { get; set; }

	[PropertyBagDataMember]
	public bool ProcessPersonalFavorites { get; set; }

	[PropertyBagDataMember]
	public string ClientType { get; set; }

	[PropertyBagDataMember]
	public string ImpressionID { get; set; }

	[PropertyBagDataMember]
	public bool GenerateBlockRankLog { get; set; }

	[PropertyBagDataMember]
	public int BlockDedupeMode { get; set; }

	[PropertyBagDataMember]
	public string WebTemplate
	{
		get
		{
			return _WebTemplate;
		}
		internal set
		{
			_WebTemplate = value;
		}
	}

	[PropertyBagDataMember]
	public string RootWebTemplate
	{
		get
		{
			return _RootWebTemplate;
		}
		internal set
		{
			_RootWebTemplate = value;
		}
	}

	[PropertyBagDataMember]
	public bool IsUserAdmin
	{
		get
		{
			return _IsUserAdmin;
		}
		internal set
		{
			_IsUserAdmin = value;
		}
	}

	[PropertyBagDataMember]
	public int MaxTimeout
	{
		get
		{
			return _MaxTimeout;
		}
		internal set
		{
			_MaxTimeout = value;
		}
	}

	[PropertyBagDataMember]
	public int UILanguage { get; set; }

	[PropertyBagDataMember]
	public int MaxRowLimit
	{
		get
		{
			return _MaxRowLimit;
		}
		internal set
		{
			_MaxRowLimit = value;
		}
	}

	public object this[string key]
	{
		get
		{
			return _Properties[key];
		}
		set
		{
			_Properties[key] = value;
		}
	}

	[DataMember]
	public int TimeZoneID
	{
		get
		{
			return _TimeZoneID;
		}
		set
		{
			_TimeZoneID = value;
		}
	}

	[DataMember]
	public int Locale
	{
		get
		{
			return _LCID;
		}
		internal set
		{
			_LCID = value;
			try
			{
				_Culture = new CultureInfo(_LCID);
			}
			catch
			{
			}
		}
	}

	[DataMember(Order = 2)]
	public string PropertiesContractVersion { get; set; }

	internal Version ContractVersion
	{
		get
		{
			if (!string.IsNullOrEmpty(PropertiesContractVersion))
			{
				return new Version(PropertiesContractVersion);
			}
			return null;
		}
		set
		{
			PropertiesContractVersion = ((value == null) ? string.Empty : value.ToString());
		}
	}

	internal Version CurrentContractVersion => SPSearchUtility.O15ContractVersion;

	internal virtual int QueryTextMaxLength => 4096;

	object IReadOnlyPropertyCollection.this[string key] => _Properties[key];

	public QueryProperties()
	{
		EnsureInitialized();
	}

	internal QueryProperties(bool setDefaults)
	{
		if (setDefaults)
		{
			EnsureInitialized();
		}
		else
		{
			_PropertiesInitialized = true;
		}
	}

	public override string ToString()
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(GetType());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, this);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	internal void OptimizePropertySerialization()
	{
		RemainingDeserializationSkips = 2;
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
		if (RemainingDeserializationSkips > 0 && string.IsNullOrEmpty(SerializedPropertyBag))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(IDictionary<string, object>), GetQueryPropertiesKnownTypes());
			using MemoryStream memoryStream = new MemoryStream();
			dataContractSerializer.WriteObject(memoryStream, _Properties.GetDictionaryForSerialization());
			byte[] array = new byte[memoryStream.Length];
			Array.Copy(memoryStream.GetBuffer(), array, array.Length);
			SerializedPropertyBag = Encoding.UTF8.GetString(array);
		}
	}

	[OnDeserializing]
	private void OnDeserializingMethod(StreamingContext context)
	{
		_deserializing = true;
		EnsureInitialized(shouldInitializeVersion: false);
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		if (ContractVersion == null)
		{
			ContractVersion = SPSearchUtility.O14ContractVersion;
		}
		_deserializing = false;
		ValidatePropertiesAfterDeserialization();
		RemainingDeserializationSkips--;
		if (RemainingDeserializationSkips == 0 && !string.IsNullOrEmpty(SerializedPropertyBag))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(IDictionary<string, object>), GetQueryPropertiesKnownTypes());
			byte[] bytes = Encoding.UTF8.GetBytes(SerializedPropertyBag);
			using (MemoryStream stream = new MemoryStream(bytes))
			{
				Properties = (IDictionary<string, object>)dataContractSerializer.ReadObject(stream);
			}
			SerializedPropertyBag = null;
		}
	}

	protected virtual void ValidatePropertiesAfterDeserialization()
	{
		ValidateQueryTextMaxLength(QueryText.Length, "QueryText");
		ValidateQueryTextMaxLength(QueryTemplate.Length, "QueryTemplate");
		if (!ValidateTimeout(Timeout))
		{
			Timeout = 15000;
		}
		ValidateRowLimit(RowLimit);
	}

	private void SetDefaults(bool shouldInitializeVersion)
	{
		SetDefaultsCommon();
		if (shouldInitializeVersion)
		{
			SetDefaultVersion();
		}
	}

	private void SetDefaultVersion()
	{
		ContractVersion = CurrentContractVersion;
	}

	private void SetDefaultsCommon()
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		_Culture = Thread.CurrentThread.CurrentCulture;
		UILanguage = Thread.CurrentThread.CurrentCulture.LCID;
		_AuthenticationType = QueryAuthenticationType.NtAuthenticatedQuery;
		_EnableNicknames = false;
		_EnablePhonetic = false;
		_EnableStemming = true;
		_EnableOrderingHitHighlightedProperty = false;
		_HitHighlightedMultivaluePropertyLimit = -1;
		_HitHighlightedProperties = new StringCollection();
		_IgnoreAllNoiseQuery = true;
		_KeywordInclusion = Configuration.KeywordInclusion;
		_LCID = _Culture.LCID;
		_QueryHint = QueryHint.None;
		_QueryText = string.Empty;
		_QueryTemplate = string.Empty;
		_OriginalQueryText = string.Empty;
		_RankingModeId = string.Empty;
		_ResultTypes = ResultType.None;
		_RowLimit = 50;
		_Sid = string.Empty;
		_SiteId = Guid.Empty;
		_StartRow = 0;
		_SummaryLength = 180;
		_MaxSnippetLength = 180;
		_DesiredSnippetLength = 90;
		_TimeZoneID = -1;
		_Timeout = 15000;
		_TotalRowsExactMinimum = 0;
		_TrimDuplicates = true;
		_UrlZone = (SPUrlZone)0;
		GenerateBlockRankLog = false;
		BlockDedupeMode = 3;
		_AlertInfo = new AlertInfo
		{
			ChangeType = AlertChangeType.Discovered,
			LastUpdateTime = DateTime.MinValue
		};
		_WcfTimeout = 120000;
		_PersonalizationData = null;
		_DirectImsEndpointUri = null;
		_PagingCookie = null;
		_ResultsProvider = SearchProvider.Default;
		_QueryTag = string.Empty;
		ProcessBestBets = true;
		ProcessPersonalFavorites = true;
		_WebTemplate = string.Empty;
		_IsUserAdmin = false;
		_MaxRowLimit = 10000;
		_RootWebTemplate = string.Empty;
		_MaxTimeout = 0;
		_Properties = BuildBag();
		RemainingDeserializationSkips = -1;
		_UseOLSQuery = 0;
		_OLSQuerySession = null;
	}

	protected void EnsureInitialized()
	{
		EnsureInitialized(shouldInitializeVersion: true);
	}

	protected void EnsureInitialized(bool shouldInitializeVersion)
	{
		if (!_PropertiesInitialized)
		{
			Initialize(shouldInitializeVersion);
			_PropertiesInitialized = true;
		}
	}

	protected virtual void Initialize(bool shouldInitializeVersion)
	{
		SetDefaults(shouldInitializeVersion);
	}

	private static IEnumerable<Type> GetQueryPropertiesKnownTypes()
	{
		return PropertyBag.GetExplicitKnownTypes().Concat(new Type[2]
		{
			typeof(KeywordQueryProperties),
			typeof(FullTextSqlQueryProperties)
		});
	}

	internal virtual void SetConfigurableDefaults(ISearchQueryServiceApplication searchApplication)
	{
		Timeout = 15000;
		if (TimeoutOverrideAllowed(this))
		{
			MaxTimeout = 0;
		}
		else
		{
			_MaxTimeout = 60000;
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = searchApplication as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			return;
		}
		SearchServiceApplicationInfo cachedSearchServiceApplicationInfo = searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
		if (cachedSearchServiceApplicationInfo != null)
		{
			Timeout = cachedSearchServiceApplicationInfo.DefaultQueryTimeout;
			if (!TimeoutOverrideAllowed(this))
			{
				MaxTimeout = cachedSearchServiceApplicationInfo.MaxQueryTimeout;
			}
			if (IsEDiscoveryTemplate(this))
			{
				MaxRowLimit = cachedSearchServiceApplicationInfo.DiscoveryMaxRowLimit;
			}
			else
			{
				MaxRowLimit = cachedSearchServiceApplicationInfo.MaxRowLimit;
			}
			if (_RowLimit > _MaxRowLimit)
			{
				_RowLimit = _MaxRowLimit;
			}
			_SPHomeMaxQueryTextLength = cachedSearchServiceApplicationInfo.SPHomeMaxQueryTextLength;
		}
	}

	internal virtual bool ValidateConfigurableLimitsForResultBlockQuery(SearchServiceApplication searchApplication, IPropertyCollection overridenQueryProperties, IReadOnlyPropertyCollection originalQueryProperties)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1978449u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Search application is null");
			return false;
		}
		if (originalQueryProperties != null && originalQueryProperties.ContainsKey("MaxTimeout"))
		{
			MaxTimeout = (int)originalQueryProperties["MaxTimeout"];
		}
		else
		{
			MaxTimeout = searchApplication.MaxQueryTimeout;
		}
		bool flag = false;
		if (overridenQueryProperties != null && overridenQueryProperties.ContainsKey("Timeout"))
		{
			if (MaxTimeout != 0 && (Timeout == 0 || Timeout > MaxTimeout))
			{
				ULS.SendTraceTag(1978450u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Timeout {0} exceeded maximum value {1} for CorrelationId {2}, ParentCorrelationId {3}. Setting to default.", Timeout, MaxTimeout, CorrelationId.ToString(), ContainsKey("ParentCorrelationId") ? this["ParentCorrelationId"] : ((object)Guid.Empty));
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (originalQueryProperties != null && originalQueryProperties.ContainsKey("Timeout"))
			{
				Timeout = (int)originalQueryProperties["Timeout"];
			}
			else
			{
				Timeout = searchApplication.DefaultQueryTimeout;
			}
		}
		if (overridenQueryProperties != null && overridenQueryProperties.ContainsKey("RowLimit"))
		{
			int num = (int)overridenQueryProperties["RowLimit"];
			int num2 = ((originalQueryProperties != null && originalQueryProperties.ContainsKey("MaxRowLimit")) ? ((int)originalQueryProperties["MaxRowLimit"]) : MaxRowLimit);
			if (num < 0)
			{
				num = 0;
			}
			if (num > num2)
			{
				num = num2;
			}
			MaxRowLimit = num2;
			RowLimit = num;
		}
		return true;
	}

	internal bool ValidateClientType()
	{
		if (QueryClientTypeUtils.EDiscoveryClientTypes.Contains(ClientType) && !IsEDiscoveryTemplate(this))
		{
			return false;
		}
		return true;
	}

	protected virtual void InternalClone(QueryProperties clonedProperties)
	{
		clonedProperties.MaxTimeout = MaxTimeout;
		clonedProperties.MaxRowLimit = MaxRowLimit;
		foreach (KeyValuePair<string, object> item in _Properties.GetPropertiesUnrestricted())
		{
			object obj = null;
			if (item.Value == null || (!IsSupported(item.Value.GetType()) && !(item.Value is IDictionary<string, IList<RefinementInterval>>)))
			{
				continue;
			}
			if (item.Value is ICloneable)
			{
				obj = ((ICloneable)item.Value).Clone();
			}
			else if (item.Value is Dictionary<string, string>)
			{
				obj = new Dictionary<string, string>((Dictionary<string, string>)item.Value);
			}
			else if (item.Value is List<string>)
			{
				obj = new List<string>((List<string>)item.Value);
			}
			else if (item.Value is StringCollection)
			{
				StringCollection stringCollection = new StringCollection();
				StringEnumerator enumerator2 = ((StringCollection)item.Value).GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						stringCollection.Add(current2);
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				obj = stringCollection;
			}
			else if (item.Value is List<Guid>)
			{
				obj = new List<Guid>((List<Guid>)item.Value);
			}
			else if (item.Value is IDictionary<string, IList<RefinementInterval>>)
			{
				IDictionary<string, IList<RefinementInterval>> dictionary = new Dictionary<string, IList<RefinementInterval>>();
				foreach (KeyValuePair<string, IList<RefinementInterval>> item2 in (IDictionary<string, IList<RefinementInterval>>)item.Value)
				{
					IList<RefinementInterval> list = new List<RefinementInterval>();
					foreach (RefinementInterval item3 in item2.Value)
					{
						list.Add((RefinementInterval)item3.Clone());
					}
					dictionary.Add(item2.Key, list);
				}
				obj = dictionary;
			}
			else
			{
				obj = item.Value;
			}
			try
			{
				clonedProperties._Properties.SetPropertyUnrestricted(item.Key, obj);
			}
			catch (FieldAccessException ex)
			{
				ULS.SendTraceTag(2426817u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FieldAccessException when trying to copy query property {0}: {1}", item.Key, ex.ToString());
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(2426818u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ArgumentException when trying to copy query property {0}: {1}", item.Key, ex2.ToString());
			}
		}
	}

	public bool ContainsKey(string key)
	{
		return _Properties.ContainsKey(key);
	}

	public bool TryGetValue(string key, out object value)
	{
		return _Properties.TryGetValue(key, out value);
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return _Properties.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool IsSupported(Type type)
	{
		return _Properties.IsSupported(type);
	}

	internal abstract PropertyBag BuildBag();

	internal static bool IsDebugMode(IReadOnlyPropertyCollection properties)
	{
		if (properties != null && properties.ContainsKey("DebugMode") && properties["DebugMode"].GetType() == typeof(bool) && (bool)properties["DebugMode"])
		{
			return true;
		}
		return false;
	}

	private bool TimeoutOverrideAllowed(IReadOnlyPropertyCollection properties)
	{
		if (properties == null)
		{
			return false;
		}
		if ((properties.ContainsKey("IsUserAdmin") && (bool)properties["IsUserAdmin"]) || IsEDiscoveryTemplate(properties))
		{
			return true;
		}
		return false;
	}

	internal bool IsEDiscoveryTemplate(IReadOnlyPropertyCollection properties)
	{
		if (properties != null && properties.ContainsKey("WebTemplate"))
		{
			return Configuration.EDiscoveryTemplates.Contains(properties["WebTemplate"]);
		}
		return false;
	}

	internal bool IsSPHomeClientType()
	{
		if (!string.IsNullOrEmpty(ClientType))
		{
			return ClientType.StartsWith("sphome", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void ValidateRowLimit(int value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("RowLimit", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyBelowMinimumValue_Error), new object[1] { 0 }));
		}
	}

	internal void ValidateQueryTextMaxLength(int queryLength, string property)
	{
		if (QueryTextMaxLength != 0 && queryLength > QueryTextMaxLength && (!IsSPHomeClientType() || queryLength > _SPHomeMaxQueryTextLength))
		{
			throw new ArgumentOutOfRangeException(property, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyExceededMaximumValue_Error), new object[1] { QueryTextMaxLength }));
		}
	}

	private bool ValidateTimeout(int value)
	{
		if (value < 0 || (_MaxTimeout != 0 && value > _MaxTimeout))
		{
			if (_MaxTimeout != 0)
			{
				throw new ArgumentOutOfRangeException("Timeout", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyOutOfSpecifiedValidRange_Error), new object[2] { 0, _MaxTimeout }));
			}
			throw new ArgumentOutOfRangeException("Timeout", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryPropertyBelowMinimumValue_Error), new object[1] { 0 }));
		}
		if (_MaxTimeout == 0 || value != 0)
		{
			return true;
		}
		return false;
	}

	public virtual string GetFormattedString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		foreach (KeyValuePair<string, object> item in _Properties.GetPropertiesUnrestricted())
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			if (item.Value == null || (!IsSupported(item.Value.GetType()) && !(item.Value is IDictionary<string, IList<RefinementInterval>>)))
			{
				continue;
			}
			empty = item.Key;
			if (item.Value is Dictionary<string, string>)
			{
				foreach (KeyValuePair<string, string> item2 in (Dictionary<string, string>)item.Value)
				{
					stringBuilder2.AppendFormat("{0}={1} ", item2.Key, item2.Value);
				}
			}
			else if (item.Value is List<string>)
			{
				foreach (string item3 in (List<string>)item.Value)
				{
					stringBuilder2.AppendFormat("{0} ", item3);
				}
			}
			else if (item.Value is StringCollection)
			{
				new StringCollection();
				StringEnumerator enumerator4 = ((StringCollection)item.Value).GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						string current4 = enumerator4.Current;
						stringBuilder2.AppendFormat("{0} ", current4);
					}
				}
				finally
				{
					if (enumerator4 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			else if (item.Value is List<Guid>)
			{
				foreach (Guid item4 in (List<Guid>)item.Value)
				{
					stringBuilder2.AppendFormat("{0} ", item4.ToString());
				}
			}
			else if (item.Value is IDictionary<string, IList<RefinementInterval>>)
			{
				foreach (KeyValuePair<string, IList<RefinementInterval>> item5 in (IDictionary<string, IList<RefinementInterval>>)item.Value)
				{
					stringBuilder2.AppendFormat("{0}=", item5.Key);
					foreach (RefinementInterval item6 in item5.Value)
					{
						stringBuilder2.AppendFormat("{0} ", item6.ToString());
					}
				}
			}
			else
			{
				stringBuilder2.Append(item.Value.ToString());
			}
			stringBuilder.AppendFormat("{0}=[{1}]; ", empty, stringBuilder2.ToString());
		}
		return stringBuilder.ToString();
	}

	public abstract object Clone();

	internal void VerifySourceIdIsValidForLicenseContext()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		bool isLicensed2;
		if (_SourceId == new Guid("78B793CE-7956-4669-AA3B-451FC5DEFEBF") || _SourceId == new Guid(Source.LocalSharePointReportsAndDataSourceGuid))
		{
			if (TryVerifyIsUserLicensedForEnterpriseSearch(out var isLicensed) && !isLicensed)
			{
				throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissing", "core", (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { StringResourceManager.GetString(LocStringId.SearchLicensing_EntepriseSearchProductName) }));
			}
		}
		else if (_SourceId == new Guid(Source.ConversationsSourceGuid) && TryVerifyIsUserLicensedForMySites(out isLicensed2) && !isLicensed2)
		{
			SPUserEngagement.WriteLog("S0UserConversationsSearchAttempt", (Dictionary<string, object>)null);
			throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissing", "core", (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { SPResource.GetString(CultureInfo.CurrentUICulture, "Newsfeed_Title", new object[0]) }));
		}
	}

	private bool TryVerifyIsUserLicensedForEnterpriseSearch(out bool isLicensed)
	{
		isLicensed = false;
		return ContainsKey("_IsEntSearchLicensed") && this["_IsEntSearchLicensed"] != null && bool.TryParse(this["_IsEntSearchLicensed"].ToString(), out isLicensed);
	}

	private bool TryVerifyIsUserLicensedForMySites(out bool isLicensed)
	{
		isLicensed = false;
		return ContainsKey("_IsMySitesLicensed") && this["_IsMySitesLicensed"] != null && bool.TryParse(this["_IsMySitesLicensed"].ToString(), out isLicensed);
	}
}
