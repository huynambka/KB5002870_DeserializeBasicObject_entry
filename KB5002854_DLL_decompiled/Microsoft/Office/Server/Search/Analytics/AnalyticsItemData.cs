using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "AnalyticsItemData", ServerTypeId = "{B8C478A6-A4CD-474D-803A-A002E185EE46}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AnalyticsItemData : IAnalyticsItemData
{
	internal const int MaxDays = 15;

	internal const int MaxMonths = 37;

	private int _eventType;

	private Guid _siteId;

	private Guid? _scopeId = null;

	private Guid _rawTenantId;

	private Guid _tenantId;

	private string _itemId;

	private DateTime _lastProcessingTime;

	private int _totalHitsCount;

	private int _totalUUsCount;

	private int _lastProcessingHitsCount;

	private int _lastProcessingUUsCount;

	private DateTime _lastDate;

	private int[] _dayHits;

	private int[] _dayUUs;

	private int[] _monthHits;

	private int[] _monthUUs;

	public static int DailyHistoryLimit => 15;

	public static int MonthlyHistoryLimit => 37;

	[DataMember]
	public int EventType
	{
		get
		{
			return _eventType;
		}
		internal set
		{
			_eventType = value;
		}
	}

	[DataMember]
	public Guid SiteId
	{
		get
		{
			return _siteId;
		}
		internal set
		{
			_siteId = value;
		}
	}

	[DataMember]
	public Guid? ScopeId
	{
		get
		{
			return _scopeId;
		}
		internal set
		{
			_scopeId = value;
		}
	}

	internal Guid RawTenantId
	{
		get
		{
			return _rawTenantId;
		}
		set
		{
			_rawTenantId = value;
		}
	}

	[DataMember]
	public Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		internal set
		{
			_tenantId = value;
		}
	}

	[DataMember]
	public string ItemId
	{
		get
		{
			return _itemId;
		}
		internal set
		{
			_itemId = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public DateTime LastProcessingTime
	{
		get
		{
			return _lastProcessingTime;
		}
		internal set
		{
			_lastProcessingTime = value;
		}
	}

	[DataMember]
	public DateTime CurrentDate
	{
		get
		{
			return _lastDate;
		}
		internal set
		{
			_lastDate = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int TotalHits
	{
		get
		{
			return _totalHitsCount;
		}
		internal set
		{
			_totalHitsCount = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int TotalUniqueUsers
	{
		get
		{
			return _totalUUsCount;
		}
		internal set
		{
			_totalUUsCount = value;
		}
	}

	[DataMember]
	public int LastProcessingHits
	{
		get
		{
			return _lastProcessingHitsCount;
		}
		internal set
		{
			_lastProcessingHitsCount = value;
		}
	}

	[DataMember]
	public int LastProcessingUniqueUsers
	{
		get
		{
			return _lastProcessingUUsCount;
		}
		internal set
		{
			_lastProcessingUUsCount = value;
		}
	}

	[DataMember]
	internal int[] DailyHits
	{
		get
		{
			return _dayHits;
		}
		set
		{
			_dayHits = value;
		}
	}

	[DataMember]
	internal int[] DailyUniqueUsers
	{
		get
		{
			return _dayUUs;
		}
		set
		{
			_dayUUs = value;
		}
	}

	[DataMember]
	internal int[] MonthlyHits
	{
		get
		{
			return _monthHits;
		}
		set
		{
			_monthHits = value;
		}
	}

	[DataMember]
	internal int[] MonthlyUniqueUsers
	{
		get
		{
			return _monthUUs;
		}
		set
		{
			_monthUUs = value;
		}
	}

	public AnalyticsItemData()
	{
		_eventType = 0;
		_siteId = Guid.Empty;
		_itemId = string.Empty;
		_scopeId = Guid.Empty;
		_rawTenantId = Guid.Empty;
		_tenantId = Guid.Empty;
		_dayHits = new int[15];
		_dayUUs = new int[15];
		_monthHits = new int[37];
		_monthUUs = new int[37];
		_lastProcessingTime = DateTime.UtcNow;
		_totalHitsCount = 0;
		_totalUUsCount = 0;
		_lastProcessingHitsCount = 0;
		_lastProcessingUUsCount = 0;
		_lastDate = DateTime.UtcNow.Date;
	}

	internal AnalyticsItemData(int eventType, Guid siteId, string itemId)
	{
		_eventType = eventType;
		_siteId = siteId;
		_itemId = itemId;
		_dayHits = new int[15];
		_dayUUs = new int[15];
		_monthHits = new int[37];
		_monthUUs = new int[37];
		_lastDate = DateTime.UtcNow.Date;
	}

	private int GetDailySlot(DateTime date)
	{
		DateTime lastDate = _lastDate;
		TimeSpan timeSpan = lastDate.Date.Subtract(date.Date);
		if (timeSpan > new TimeSpan(14, 0, 0, 0) || lastDate.Date < date.Date)
		{
			throw new ArgumentOutOfRangeException("date");
		}
		return timeSpan.Days;
	}

	private int GetMonthlySlot(DateTime date)
	{
		DateTime lastDate = _lastDate;
		if (lastDate.Date < date.Date)
		{
			throw new ArgumentOutOfRangeException("date");
		}
		int num = (lastDate.Year - date.Year) * 12 + lastDate.Month - date.Month;
		if (num > 36)
		{
			throw new ArgumentOutOfRangeException("date");
		}
		return num;
	}

	public void GetDailyData(DateTime day, out int hits, out int uniqueUsers)
	{
		int dailySlot = GetDailySlot(day);
		hits = _dayHits[dailySlot];
		uniqueUsers = _dayUUs[dailySlot];
	}

	public void GetMonthlyData(DateTime month, out int hits, out int uniqueUsers)
	{
		int monthlySlot = GetMonthlySlot(month);
		hits = _monthHits[monthlySlot];
		uniqueUsers = _monthUUs[monthlySlot];
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int GetHitCountForDay(DateTime day)
	{
		GetDailyData(day, out var hits, out var _);
		return hits;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int GetUniqueUsersCountForDay(DateTime day)
	{
		GetDailyData(day, out var _, out var uniqueUsers);
		return uniqueUsers;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int GetHitCountForMonth(DateTime month)
	{
		GetMonthlyData(month, out var hits, out var _);
		return hits;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int GetUniqueUsersCountForMonth(DateTime month)
	{
		GetMonthlyData(month, out var _, out var uniqueUsers);
		return uniqueUsers;
	}
}
