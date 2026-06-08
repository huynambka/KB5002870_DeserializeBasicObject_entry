using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class SearchServiceApplicationInfo
{
	private Guid _SsaId;

	private bool _QueryLoggingEnabled;

	private int _QueryLoggingDailyLimit;

	private bool _QuerySuggestionsEnabled;

	private bool _PersonalQuerySuggestionsEnabled;

	private string _SearchCenterUrl;

	private string _SharedSearchBoxSettings;

	private bool _UseSimpleSchemaUI;

	private Dictionary<string, string> _SearchApplicationPropertyBag;

	private SearchProvider _DefaultSearchProvider = SearchProvider.SharepointSearch;

	private int _DefaultQueryTimeout;

	private int _MaxQueryTimeout;

	private int _MinimumPartialQueryTimeout;

	private int _MaxKeywordQueryTextLength;

	private int _DiscoveryMaxKeywordQueryTextLength;

	private bool _AlertsEnabled;

	private int _DiscoveryMaxRowLimit;

	private int _MaxRowLimit;

	private int _SPHomeMaxQueryTextLength = 16384;

	[DataMember]
	public bool QueryLoggingEnabled
	{
		get
		{
			return _QueryLoggingEnabled;
		}
		internal set
		{
			_QueryLoggingEnabled = value;
		}
	}

	[DataMember]
	public int QueryLoggingDailyLimit
	{
		get
		{
			return _QueryLoggingDailyLimit;
		}
		internal set
		{
			_QueryLoggingDailyLimit = value;
		}
	}

	[DataMember]
	public bool QuerySuggestionsEnabled
	{
		get
		{
			return _QuerySuggestionsEnabled;
		}
		internal set
		{
			_QuerySuggestionsEnabled = value;
		}
	}

	[DataMember]
	public bool PersonalQuerySuggestionsEnabled
	{
		get
		{
			return _PersonalQuerySuggestionsEnabled;
		}
		internal set
		{
			_PersonalQuerySuggestionsEnabled = value;
		}
	}

	[DataMember]
	public bool AlertsEnabled
	{
		get
		{
			return _AlertsEnabled;
		}
		internal set
		{
			_AlertsEnabled = value;
		}
	}

	[DataMember]
	public string SearchCenterUrl
	{
		get
		{
			return _SearchCenterUrl;
		}
		internal set
		{
			_SearchCenterUrl = value;
		}
	}

	[DataMember]
	public string SharedSearchBoxSettings
	{
		get
		{
			return _SharedSearchBoxSettings;
		}
		internal set
		{
			_SharedSearchBoxSettings = value;
		}
	}

	[DataMember]
	public Dictionary<string, string> PropertyBag
	{
		get
		{
			return _SearchApplicationPropertyBag;
		}
		internal set
		{
			_SearchApplicationPropertyBag = value;
		}
	}

	[DataMember]
	public SearchProvider DefaultSearchProvider
	{
		get
		{
			return _DefaultSearchProvider;
		}
		internal set
		{
			_DefaultSearchProvider = value;
		}
	}

	[DataMember]
	public Guid SearchServiceApplicationId
	{
		get
		{
			return _SsaId;
		}
		set
		{
			_SsaId = value;
		}
	}

	[DataMember(Order = 2)]
	public bool UseSimpleSchemaUI
	{
		get
		{
			return _UseSimpleSchemaUI;
		}
		set
		{
			_UseSimpleSchemaUI = value;
		}
	}

	[DataMember(Order = 2)]
	public int DefaultQueryTimeout
	{
		get
		{
			return _DefaultQueryTimeout;
		}
		set
		{
			_DefaultQueryTimeout = value;
		}
	}

	[DataMember(Order = 2)]
	public int MaxQueryTimeout
	{
		get
		{
			return _MaxQueryTimeout;
		}
		set
		{
			_MaxQueryTimeout = value;
		}
	}

	[DataMember(Order = 2)]
	public int MinimumPartialQueryTimeout
	{
		get
		{
			return _MinimumPartialQueryTimeout;
		}
		set
		{
			_MinimumPartialQueryTimeout = value;
		}
	}

	[DataMember(Order = 2)]
	public int MaxKeywordQueryTextLength
	{
		get
		{
			return _MaxKeywordQueryTextLength;
		}
		set
		{
			_MaxKeywordQueryTextLength = value;
		}
	}

	[DataMember(Order = 2)]
	public int InstallLanguageLCID { get; set; }

	[DataMember(Order = 2)]
	public List<int> InstalledLanguages { get; set; }

	[DataMember(Order = 2)]
	public int DiscoveryMaxKeywordQueryTextLength
	{
		get
		{
			return _DiscoveryMaxKeywordQueryTextLength;
		}
		set
		{
			_DiscoveryMaxKeywordQueryTextLength = value;
		}
	}

	[DataMember(Order = 2)]
	public int DiscoveryMaxRowLimit
	{
		get
		{
			return _DiscoveryMaxRowLimit;
		}
		set
		{
			_DiscoveryMaxRowLimit = value;
		}
	}

	[DataMember(Order = 2)]
	public int MaxRowLimit
	{
		get
		{
			return _MaxRowLimit;
		}
		set
		{
			_MaxRowLimit = value;
		}
	}

	[DataMember(Order = 2)]
	public int SPHomeMaxQueryTextLength
	{
		get
		{
			return _SPHomeMaxQueryTextLength;
		}
		set
		{
			_SPHomeMaxQueryTextLength = value;
		}
	}

	public SearchServiceApplicationInfo(Guid searchServiceApplicationId, bool queryLoggingEnabled, bool querySuggestionsEnabled, bool personalQuerySuggestionsEnabled, bool UseSimpleSchemaUI, Dictionary<string, string> properties, SearchProvider defaultSearchProvider, int defaultQueryTimeout, int maxQueryTimeout, int minimumPartialQueryTimeout, int maxKeywordQueryTextLength, int installLanguage, List<int> installedlanguages, string searchcenterUrl, string sharedSearchBoxSettings, int discoveryMaxKeywordQueryTextLength, int queryLoggingDailyLimit, bool alertsEnabled, int discoveryMaxRowLimit, int maxRowLimit, int spHomeMaxQueryTextLength)
	{
		_SsaId = searchServiceApplicationId;
		_QueryLoggingEnabled = queryLoggingEnabled;
		_QueryLoggingDailyLimit = queryLoggingDailyLimit;
		_QuerySuggestionsEnabled = querySuggestionsEnabled;
		_PersonalQuerySuggestionsEnabled = personalQuerySuggestionsEnabled;
		_SearchCenterUrl = searchcenterUrl;
		_SharedSearchBoxSettings = sharedSearchBoxSettings;
		_SearchApplicationPropertyBag = properties;
		_DefaultSearchProvider = defaultSearchProvider;
		_UseSimpleSchemaUI = UseSimpleSchemaUI;
		_DefaultQueryTimeout = defaultQueryTimeout;
		_MaxQueryTimeout = maxQueryTimeout;
		_MinimumPartialQueryTimeout = minimumPartialQueryTimeout;
		_MaxKeywordQueryTextLength = maxKeywordQueryTextLength;
		InstallLanguageLCID = installLanguage;
		InstalledLanguages = installedlanguages;
		DiscoveryMaxKeywordQueryTextLength = discoveryMaxKeywordQueryTextLength;
		AlertsEnabled = alertsEnabled;
		DiscoveryMaxRowLimit = discoveryMaxRowLimit;
		MaxRowLimit = maxRowLimit;
		SPHomeMaxQueryTextLength = spHomeMaxQueryTextLength;
	}
}
