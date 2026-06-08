using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AnalyticsEventTypeDefinition
{
	private const int DefaultTailTrimming = 0;

	private const short UnsetEventTypeId = -1;

	private const short MaxRecWeight = 10;

	private const short MaxRelevanceWeight = 10;

	private const short MaxRecentPopularityInterval = 14;

	private const short MaxNameLength = 256;

	private const EventCountType DefaultCountType = EventCountType.Count;

	private const EventProcessingFrequency DefaultProcessingFrequency = EventProcessingFrequency.Daily;

	private const EventRollups DefaultRollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;

	[Persisted]
	private Guid _tenantId;

	[Persisted]
	private int _eventTypeId;

	[Persisted]
	private EventCountType _countType;

	[Persisted]
	private EventRollups _rollups;

	[Persisted]
	private int _tailTrimming;

	[Persisted]
	private EventOptions _options;

	[Persisted]
	private int _recWeight;

	[Persisted]
	private int _relevanceWeight;

	[Persisted]
	private int _recentPopularityInterval;

	[Persisted]
	private string _eventName;

	[Persisted]
	private string _appName;

	[Persisted]
	private Guid _customEventTypeId;

	[NonSerialized]
	private bool _isNew;

	[NonSerialized]
	private bool? _readOnly;

	[DataMember]
	internal Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		set
		{
			_tenantId = value;
		}
	}

	[DataMember]
	public Guid AppEventTypeId
	{
		get
		{
			return _customEventTypeId;
		}
		internal set
		{
			_customEventTypeId = value;
		}
	}

	[DataMember]
	public int EventTypeId
	{
		get
		{
			return _eventTypeId;
		}
		internal set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_eventTypeId = value;
		}
	}

	[DataMember]
	public string EventName
	{
		get
		{
			if (!string.IsNullOrEmpty(_eventName))
			{
				return HandleResourceString(_eventName);
			}
			if (IsStandardEventTypeId(EventTypeId))
			{
				StandardEventTypeId eventTypeId = (StandardEventTypeId)EventTypeId;
				return eventTypeId switch
				{
					StandardEventTypeId.View => StringResourceManager.GetString((LocStringId)1734), 
					StandardEventTypeId.RecommendationView => StringResourceManager.GetString((LocStringId)1735), 
					StandardEventTypeId.RecommendationClick => StringResourceManager.GetString((LocStringId)1736), 
					StandardEventTypeId.Search => StringResourceManager.GetString((LocStringId)1737), 
					_ => eventTypeId.ToString(), 
				};
			}
			if (IsCustomEventTypeId(EventTypeId))
			{
				CustomEventTypeId eventTypeId2 = (CustomEventTypeId)EventTypeId;
				return eventTypeId2.ToString();
			}
			if (IsInternalEventTypeId(EventTypeId))
			{
				InternalEventTypeId eventTypeId3 = (InternalEventTypeId)EventTypeId;
				return eventTypeId3.ToString();
			}
			return string.Empty;
		}
		internal set
		{
			if (!string.IsNullOrEmpty(value) && value.Length > 256)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_eventName = value;
		}
	}

	public string LifeTimeManagedPropertyName => GetLifeTimeAnalyticsSearchManagedProperty(_eventTypeId);

	public string RecentManagedPropertyName => GetRecentAnalyticsSearchManagedProperty(_eventTypeId);

	[DataMember]
	public string ApplicationName
	{
		get
		{
			if (!string.IsNullOrEmpty(_appName))
			{
				return HandleResourceString(_appName);
			}
			return string.Empty;
		}
		internal set
		{
			if (!string.IsNullOrEmpty(value) && value.Length > 256)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_appName = value;
		}
	}

	[DataMember]
	public int RecommendationWeight
	{
		get
		{
			return _recWeight;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			if (value < 0 || value > 10)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_recWeight = value;
		}
	}

	[DataMember]
	public int RelevanceWeight
	{
		get
		{
			return _relevanceWeight;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			if (value < 0 || value > 10)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_relevanceWeight = value;
		}
	}

	[DataMember]
	public int RecentPopularityTimeframe
	{
		get
		{
			return _recentPopularityInterval;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			if (value < 0 || value > 14)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_recentPopularityInterval = value;
		}
	}

	[DataMember]
	public EventCountType AggregationType
	{
		get
		{
			return _countType;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			_countType = value;
		}
	}

	[DataMember]
	public EventRollups Rollups
	{
		get
		{
			return _rollups;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			_rollups = value;
		}
	}

	[DataMember]
	public int TailTrimming
	{
		get
		{
			return _tailTrimming;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_tailTrimming = value;
		}
	}

	[DataMember]
	public EventOptions Options
	{
		get
		{
			return _options;
		}
		set
		{
			if (IsReadOnly)
			{
				throw new UnauthorizedAccessException();
			}
			_options = value;
		}
	}

	internal bool IsNew
	{
		get
		{
			return _isNew;
		}
		set
		{
			_isNew = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (IsNew)
			{
				return false;
			}
			if (!_readOnly.HasValue)
			{
				_readOnly = false;
			}
			return _readOnly == true;
		}
	}

	public AnalyticsEventTypeDefinition()
	{
		_eventTypeId = -1;
		Initialize();
	}

	internal AnalyticsEventTypeDefinition(int eventTypeId)
	{
		if (eventTypeId <= 0)
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		_isNew = true;
		_eventTypeId = eventTypeId;
		Initialize();
	}

	internal AnalyticsEventTypeDefinition(int eventTypeId, Guid tenantId)
	{
		if (eventTypeId <= 0)
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		_isNew = true;
		_eventTypeId = eventTypeId;
		Initialize();
		_tenantId = tenantId;
	}

	internal static bool IsValidEventTypeId(int eventTypeId)
	{
		if (!IsStandardEventTypeId(eventTypeId) && !IsCustomEventTypeId(eventTypeId))
		{
			return IsInternalEventTypeId(eventTypeId);
		}
		return true;
	}

	internal static bool IsStandardEventTypeId(int eventTypeId)
	{
		if (eventTypeId >= 1)
		{
			return eventTypeId <= 4;
		}
		return false;
	}

	internal static bool IsCustomEventTypeId(int eventTypeId)
	{
		if (eventTypeId >= 256)
		{
			return eventTypeId <= 267;
		}
		return false;
	}

	internal static bool IsInternalEventTypeId(int eventTypeId)
	{
		if (eventTypeId >= 512)
		{
			return eventTypeId <= 544;
		}
		return false;
	}

	private static string HandleResourceString(string str)
	{
		return str;
	}

	private void Initialize()
	{
		Initialize(Guid.Empty);
	}

	private void Initialize(Guid tenantId)
	{
		_countType = EventCountType.Count;
		_rollups = EventRollups.SiteSubscriptionId | EventRollups.SiteId | EventRollups.ScopeId;
		_tailTrimming = 0;
		_tenantId = tenantId;
		_relevanceWeight = 1;
		_recentPopularityInterval = 14;
	}

	internal void Clone(AnalyticsEventTypeDefinition eventTypeDef)
	{
		_recWeight = eventTypeDef.RecommendationWeight;
		_recentPopularityInterval = eventTypeDef.RecentPopularityTimeframe;
		_countType = eventTypeDef.AggregationType;
		_relevanceWeight = eventTypeDef.RelevanceWeight;
	}

	public static string GetLifeTimeAnalyticsSearchManagedProperty(int eventTypeId)
	{
		return eventTypeId switch
		{
			1 => "ViewsLifeTime", 
			3 => "RecsClickedLifeTime", 
			256 => "UsageEvent1LifeTime", 
			257 => "UsageEvent2LifeTime", 
			258 => "UsageEvent3LifeTime", 
			259 => "UsageEvent4LifeTime", 
			260 => "UsageEvent5LifeTime", 
			261 => "UsageEvent6LifeTime", 
			262 => "UsageEvent7LifeTime", 
			263 => "UsageEvent8LifeTime", 
			264 => "UsageEvent9LifeTime", 
			265 => "UsageEvent10LifeTime", 
			266 => "UsageEvent11LifeTime", 
			267 => "UsageEvent12LifeTime", 
			_ => null, 
		};
	}

	public static string GetRecentAnalyticsSearchManagedProperty(int eventTypeId)
	{
		return eventTypeId switch
		{
			1 => "ViewsRecent", 
			3 => "RecsClickedRecent", 
			256 => "UsageEvent1Recent", 
			257 => "UsageEvent2Recent", 
			258 => "UsageEvent3Recent", 
			259 => "UsageEvent4Recent", 
			260 => "UsageEvent5Recent", 
			261 => "UsageEvent6Recent", 
			262 => "UsageEvent7Recent", 
			263 => "UsageEvent8Recent", 
			264 => "UsageEvent9Recent", 
			265 => "UsageEvent10Recent", 
			266 => "UsageEvent11Recent", 
			267 => "UsageEvent12Recent", 
			_ => null, 
		};
	}
}
