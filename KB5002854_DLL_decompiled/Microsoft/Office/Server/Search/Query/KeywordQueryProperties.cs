using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class KeywordQueryProperties : QueryProperties
{
	private StringCollection _SelectProperties;

	private SortCollection _SortCollection;

	private ReorderingRuleCollection _ReorderingRuleCollection;

	private string _HiddenConstraints;

	private bool _EnableUrlSmashing;

	private bool _HiddenConstraintInterpretted;

	private StringCollection _RefinementFilters;

	private bool _EnableSorting;

	private string _TrimDuplicatesOnProperty;

	private int _TrimDuplicatesKeepCount;

	private long _TrimDuplicatesIncludeId;

	private SpellcheckMode _EnableSpellcheck;

	private bool _EnableFQL;

	private string _Refiners;

	private IDictionary<string, IList<RefinementInterval>> _CustomRefinementIntervals;

	private int _MaxShallowRefinementHits;

	private int _MaxSummaryLength;

	private int _MaxUrlLength;

	private ResubmitFlag _ResubmitFlags;

	private string _SimilarTo;

	private SimilarType _SimilarType;

	private bool _SortSimilar;

	private string _ContextGroupID;

	private string _UserContextData;

	private string _CollapseSpecification;

	private long _GenerationId;

	private bool _IsCachable;

	private int _MaxKeywordQueryTextLength;

	private Stopwatch _SerializationStopwatch;

	private Stopwatch _DeserializationStopwatch;

	internal override int QueryTextMaxLength => MaxKeywordQueryTextLength;

	[DataMember]
	public StringCollection SelectProperties
	{
		get
		{
			return _SelectProperties;
		}
		internal set
		{
			_SelectProperties = value;
		}
	}

	[DataMember]
	public SortCollection SortList
	{
		get
		{
			return _SortCollection;
		}
		internal set
		{
			_SortCollection = value;
		}
	}

	[DataMember]
	public ReorderingRuleCollection ReorderingRules
	{
		get
		{
			return _ReorderingRuleCollection;
		}
		internal set
		{
			_ReorderingRuleCollection = value;
		}
	}

	[DataMember]
	public string HiddenConstraints
	{
		get
		{
			return _HiddenConstraints;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_HiddenConstraints = string.Empty;
				return;
			}
			if (!_deserializing)
			{
				ValidateQueryTextMaxLength(value.Length, "HiddenConstraints");
			}
			_HiddenConstraints = value;
			_HiddenConstraintInterpretted = false;
		}
	}

	[DataMember]
	public bool EnableUrlSmashing
	{
		get
		{
			return _EnableUrlSmashing;
		}
		set
		{
			_EnableUrlSmashing = value;
		}
	}

	[DataMember]
	public StringCollection RefinementFilters
	{
		get
		{
			return _RefinementFilters;
		}
		set
		{
			_RefinementFilters = value;
		}
	}

	internal bool HiddenConstraintInterpretted
	{
		get
		{
			return _HiddenConstraintInterpretted;
		}
		set
		{
			_HiddenConstraintInterpretted = value;
		}
	}

	[PropertyBagDataMember]
	public bool EnableSorting
	{
		get
		{
			EnsureInitialized();
			return _EnableSorting;
		}
		internal set
		{
			EnsureInitialized();
			_EnableSorting = value;
		}
	}

	[PropertyBagDataMember]
	public int MaxKeywordQueryTextLength
	{
		get
		{
			return _MaxKeywordQueryTextLength;
		}
		internal set
		{
			_MaxKeywordQueryTextLength = value;
		}
	}

	[DataMember]
	public string TrimDuplicatesOnProperty
	{
		get
		{
			return _TrimDuplicatesOnProperty;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_TrimDuplicatesOnProperty = string.Empty;
			}
			else
			{
				_TrimDuplicatesOnProperty = value;
			}
		}
	}

	[DataMember]
	public int TrimDuplicatesKeepCount
	{
		get
		{
			return _TrimDuplicatesKeepCount;
		}
		set
		{
			_TrimDuplicatesKeepCount = value;
		}
	}

	[DataMember]
	public long TrimDuplicatesIncludeId
	{
		get
		{
			return _TrimDuplicatesIncludeId;
		}
		set
		{
			_TrimDuplicatesIncludeId = value;
		}
	}

	[DataMember]
	public bool EnableFQL
	{
		get
		{
			return _EnableFQL;
		}
		set
		{
			_EnableFQL = value;
		}
	}

	[DataMember]
	public string Refiners
	{
		get
		{
			return _Refiners;
		}
		set
		{
			_Refiners = value;
		}
	}

	[DataMember]
	public IDictionary<string, IList<RefinementInterval>> CustomRefinementIntervals
	{
		get
		{
			return _CustomRefinementIntervals;
		}
		set
		{
			_CustomRefinementIntervals = value;
		}
	}

	[DataMember]
	public int MaxShallowRefinementHits
	{
		get
		{
			return _MaxShallowRefinementHits;
		}
		set
		{
			_MaxShallowRefinementHits = value;
		}
	}

	[DataMember]
	public int MaxSummaryLength
	{
		get
		{
			return _MaxSummaryLength;
		}
		set
		{
			_MaxSummaryLength = value;
		}
	}

	[DataMember]
	public int MaxUrlLength
	{
		get
		{
			return _MaxUrlLength;
		}
		set
		{
			_MaxUrlLength = value;
		}
	}

	[DataMember]
	public ResubmitFlag ResubmitFlags
	{
		get
		{
			return _ResubmitFlags;
		}
		set
		{
			_ResubmitFlags = value;
		}
	}

	[DataMember]
	public SimilarType SimilarType
	{
		get
		{
			return _SimilarType;
		}
		set
		{
			_SimilarType = value;
		}
	}

	[DataMember]
	public string SimilarTo
	{
		get
		{
			return _SimilarTo;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_SimilarTo = string.Empty;
			}
			else
			{
				_SimilarTo = value;
			}
		}
	}

	[DataMember]
	public bool SortSimilar
	{
		get
		{
			return _SortSimilar;
		}
		set
		{
			_SortSimilar = value;
		}
	}

	[DataMember]
	public SpellcheckMode EnableSpellcheck
	{
		get
		{
			return _EnableSpellcheck;
		}
		set
		{
			_EnableSpellcheck = value;
		}
	}

	[DataMember]
	public string UserContextGroupID
	{
		get
		{
			return _ContextGroupID;
		}
		set
		{
			_ContextGroupID = value;
		}
	}

	[DataMember]
	public string UserContextData
	{
		get
		{
			return _UserContextData;
		}
		set
		{
			_UserContextData = value;
		}
	}

	[DataMember]
	public long GenerationId
	{
		get
		{
			return _GenerationId;
		}
		set
		{
			_GenerationId = value;
		}
	}

	[DataMember]
	public bool IsCachable
	{
		get
		{
			return _IsCachable;
		}
		set
		{
			_IsCachable = value;
		}
	}

	[PropertyBagDataMember]
	public string CollapseSpecification
	{
		get
		{
			if (!string.IsNullOrEmpty(_CollapseSpecification))
			{
				return _CollapseSpecification;
			}
			if (!string.IsNullOrEmpty(TrimDuplicatesOnProperty))
			{
				return TrimDuplicatesOnProperty;
			}
			if (!base.TrimDuplicates)
			{
				return "";
			}
			return "DocumentSignature";
		}
		set
		{
			_CollapseSpecification = value;
		}
	}

	public KeywordQueryProperties()
	{
	}

	internal KeywordQueryProperties(bool setDefaults)
		: base(setDefaults)
	{
	}

	protected override void Initialize(bool shouldInitializeVersion)
	{
		base.Initialize(shouldInitializeVersion);
		SetKeywordPropertiesDefaults();
	}

	internal override PropertyBag BuildBag()
	{
		return new PropertyBag<KeywordQueryProperties>(this);
	}

	private void SetKeywordPropertiesDefaults()
	{
		_SelectProperties = new StringCollection();
		_SortCollection = new SortCollection();
		_ReorderingRuleCollection = new ReorderingRuleCollection();
		_HiddenConstraints = string.Empty;
		_EnableUrlSmashing = true;
		_HiddenConstraintInterpretted = false;
		_EnableSorting = true;
		_TrimDuplicatesOnProperty = string.Empty;
		_TrimDuplicatesKeepCount = 1;
		_TrimDuplicatesIncludeId = 0L;
		_EnableFQL = false;
		_EnableSpellcheck = SpellcheckMode.Suggest;
		_MaxShallowRefinementHits = 100;
		_MaxSummaryLength = 185;
		_MaxUrlLength = 2048;
		_Refiners = string.Empty;
		_CustomRefinementIntervals = new Dictionary<string, IList<RefinementInterval>>(0);
		_RefinementFilters = new StringCollection();
		_ResubmitFlags = ResubmitFlag.NoResubmit;
		_SimilarTo = string.Empty;
		_SimilarType = SimilarType.None;
		_SortSimilar = true;
		_GenerationId = 9223372036854775806L;
		_IsCachable = false;
		_MaxKeywordQueryTextLength = 0;
	}

	internal override void SetConfigurableDefaults(ISearchQueryServiceApplication searchApplication)
	{
		base.SetConfigurableDefaults(searchApplication);
		_MaxKeywordQueryTextLength = 4096;
		SearchServiceApplicationProxy searchServiceApplicationProxy = searchApplication as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			return;
		}
		SearchServiceApplicationInfo cachedSearchServiceApplicationInfo = searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
		if (cachedSearchServiceApplicationInfo != null)
		{
			_MaxKeywordQueryTextLength = cachedSearchServiceApplicationInfo.MaxKeywordQueryTextLength;
			if (IsEDiscoveryTemplate(this))
			{
				_MaxKeywordQueryTextLength = cachedSearchServiceApplicationInfo.DiscoveryMaxKeywordQueryTextLength;
			}
		}
	}

	internal override bool ValidateConfigurableLimitsForResultBlockQuery(SearchServiceApplication searchApplication, IPropertyCollection overridenQueryProperties, IReadOnlyPropertyCollection originalQueryProperties)
	{
		if (!base.ValidateConfigurableLimitsForResultBlockQuery(searchApplication, overridenQueryProperties, originalQueryProperties))
		{
			return false;
		}
		if (originalQueryProperties != null && originalQueryProperties.ContainsKey("MaxKeywordQueryTextLength"))
		{
			MaxKeywordQueryTextLength = (int)originalQueryProperties["MaxKeywordQueryTextLength"];
		}
		else
		{
			MaxKeywordQueryTextLength = searchApplication.MaxKeywordQueryTextLength;
		}
		if (base.QueryText.Length > QueryTextMaxLength)
		{
			ULS.SendTraceTag(1978451u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query Text length {0} exceeded maximum value {1}", base.QueryText.Length, QueryTextMaxLength);
			return false;
		}
		return true;
	}

	public override object Clone()
	{
		KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties();
		keywordQueryProperties.MaxKeywordQueryTextLength = MaxKeywordQueryTextLength;
		InternalClone(keywordQueryProperties);
		return keywordQueryProperties;
	}

	protected override void ValidatePropertiesAfterDeserialization()
	{
		base.ValidatePropertiesAfterDeserialization();
		ValidateQueryTextMaxLength(HiddenConstraints.Length, "HiddenConstraints");
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			_SerializationStopwatch = Stopwatch.StartNew();
		}
	}

	[OnSerialized]
	private void OnSerializedMethod(StreamingContext context)
	{
		if (_SerializationStopwatch != null)
		{
			_SerializationStopwatch.Stop();
			Guid correlationId = base.CorrelationId;
			ULS.SendTraceTag(1978452u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "KeywordQueryProperties serialization took {0} ms {1}", _SerializationStopwatch.ElapsedMilliseconds, (correlationId != Guid.Empty) ? correlationId.ToString() : string.Empty);
			_SerializationStopwatch = null;
		}
	}

	[OnDeserializing]
	private void OnDeserializingMethod(StreamingContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			_DeserializationStopwatch = Stopwatch.StartNew();
		}
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		if (_DeserializationStopwatch != null)
		{
			_DeserializationStopwatch.Stop();
			Guid correlationId = base.CorrelationId;
			ULS.SendTraceTag(1978453u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "KeywordQueryProperties deserialization took {0} ms {1}", _DeserializationStopwatch.ElapsedMilliseconds, (correlationId != Guid.Empty) ? correlationId.ToString() : string.Empty);
			_DeserializationStopwatch = null;
		}
	}
}
