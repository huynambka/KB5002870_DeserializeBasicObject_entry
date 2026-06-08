using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/09")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsTenantConfig
{
	private const string UrlPrefix = "url:";

	private const string UserAgentPrefix = "user-agent:";

	private const string UserPrefix = "user:";

	[DataMember(Name = "Settings")]
	private AnalyticsTenantSettingsData _ts;

	private AnalyticsEventTypeDefinitionCollection _eventTypeDefinitionCollection;

	private bool _loadedEventFilters;

	private List<string> _eventUrlFilters;

	private List<string> _eventUserAgentFilters;

	private List<string> _eventUserFilters;

	private IAnalyticsServiceApplication _service;

	private SPSite _contextSite;

	private BinaryFormatter _formatter;

	private BinaryFormatter _analyticsEventTypeDefinitionFormatter;

	private BinaryFormatter _listStringFormatter;

	private SerializationBinder AnalyticsEventTypeDefinitionBinder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<AnalyticsEventTypeDefinitionCollection>("DeserializeAnalyticsEventTypeDefinitionCollection");

	private SerializationBinder ListStringBinder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<List<string>>("DeserializeListOfString");

	internal IAnalyticsServiceApplication Service
	{
		get
		{
			return _service;
		}
		set
		{
			_service = value;
		}
	}

	internal SPSite ContextSite
	{
		get
		{
			return _contextSite;
		}
		set
		{
			_contextSite = value;
		}
	}

	public Guid TenantId
	{
		get
		{
			return _ts.TenantId;
		}
		set
		{
			_ts.TenantId = value;
		}
	}

	internal Guid RawTenantId
	{
		get
		{
			return _ts.RawTenantId;
		}
		set
		{
			_ts.RawTenantId = value;
		}
	}

	internal int Version
	{
		get
		{
			return _ts.Version;
		}
		set
		{
			_ts.Version = value;
		}
	}

	private BinaryFormatter Formatter
	{
		get
		{
			if (_formatter == null)
			{
				_formatter = new BinaryFormatter();
			}
			return _formatter;
		}
	}

	private BinaryFormatter AnalyticsEventTypeDefinitionFormatter
	{
		get
		{
			if (_analyticsEventTypeDefinitionFormatter == null)
			{
				_analyticsEventTypeDefinitionFormatter = new BinaryFormatter();
			}
			return _analyticsEventTypeDefinitionFormatter;
		}
	}

	private BinaryFormatter ListStringFormatter
	{
		get
		{
			if (_listStringFormatter == null)
			{
				_listStringFormatter = new BinaryFormatter();
			}
			return _listStringFormatter;
		}
	}

	public AnalyticsEventTypeDefinitionCollection EventTypeDefinitions
	{
		get
		{
			if (_eventTypeDefinitionCollection == null)
			{
				if (_ts.EventTypeDefinitions != null)
				{
					using MemoryStream memoryStream = new MemoryStream(_ts.EventTypeDefinitions);
					AnalyticsEventTypeDefinitionFormatter.Binder = AnalyticsEventTypeDefinitionBinder;
					try
					{
						_eventTypeDefinitionCollection = (AnalyticsEventTypeDefinitionCollection)AnalyticsEventTypeDefinitionFormatter.Deserialize(memoryStream);
					}
					catch (Exception e)
					{
						_eventTypeDefinitionCollection = DeserializeEventTypeDefinitionWithVersionConversion(e, memoryStream);
					}
				}
				else
				{
					_eventTypeDefinitionCollection = new AnalyticsEventTypeDefinitionCollection(TenantId);
				}
			}
			return _eventTypeDefinitionCollection;
		}
	}

	public IList<string> EventUrlFilters
	{
		get
		{
			DeserializeEventFilters();
			return _eventUrlFilters;
		}
	}

	public IList<string> EventUserAgentFilters
	{
		get
		{
			DeserializeEventFilters();
			return _eventUserAgentFilters;
		}
	}

	public IList<string> EventUserFilters
	{
		get
		{
			DeserializeEventFilters();
			return _eventUserFilters;
		}
	}

	public AnalyticsTenantSettingOptions Options
	{
		get
		{
			return _ts.Options;
		}
		set
		{
			_ts.Options = value;
		}
	}

	private AnalyticsEventTypeDefinitionCollection DeserializeEventTypeDefinitionWithVersionConversion(Exception e, MemoryStream originStream)
	{
		try
		{
			byte[] array = originStream.ToArray();
			StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.AppendFormat("{0:X2}", b);
			}
			string replacedHex = stringBuilder.ToString().Replace("56657273696F6E3D31352E302E302E30", "56657273696F6E3D31362E302E302E30");
			array = (from x in Enumerable.Range(0, replacedHex.Length)
				where x % 2 == 0
				select Convert.ToByte(replacedHex.Substring(x, 2), 16)).ToArray();
			using MemoryStream serializationStream = new MemoryStream(array);
			return (AnalyticsEventTypeDefinitionCollection)AnalyticsEventTypeDefinitionFormatter.Deserialize(serializationStream);
		}
		catch (Exception)
		{
			throw e;
		}
	}

	private void DeserializeEventFilters()
	{
		if (_loadedEventFilters)
		{
			return;
		}
		_eventUrlFilters = new List<string>();
		_eventUserAgentFilters = new List<string>();
		_eventUserFilters = new List<string>();
		List<string> list = null;
		if (_ts.EventFilters != null)
		{
			using MemoryStream serializationStream = new MemoryStream(_ts.EventFilters);
			ListStringFormatter.Binder = ListStringBinder;
			list = (List<string>)ListStringFormatter.Deserialize(serializationStream);
		}
		if (list != null && list.Count > 0)
		{
			foreach (string item in list)
			{
				if (item.StartsWith("url:", StringComparison.Ordinal))
				{
					_eventUrlFilters.Add(item.Substring("url:".Length));
				}
				else if (item.StartsWith("user-agent:", StringComparison.Ordinal))
				{
					_eventUserAgentFilters.Add(item.Substring("user-agent:".Length));
				}
				else if (item.StartsWith("user:", StringComparison.Ordinal))
				{
					_eventUserFilters.Add(item.Substring("user:".Length));
				}
			}
		}
		_loadedEventFilters = true;
	}

	private byte[] SerializeEventFilters()
	{
		List<string> list = new List<string>();
		DeserializeEventFilters();
		SerializeEventFilters(list, _eventUrlFilters, "url:");
		SerializeEventFilters(list, _eventUserAgentFilters, "user-agent:");
		SerializeEventFilters(list, _eventUserFilters, "user:");
		if (list.Count > 0)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Formatter.Serialize(memoryStream, list);
				return memoryStream.ToArray();
			}
		}
		return null;
	}

	private static void SerializeEventFilters(IList<string> serializedEventFilters, IList<string> eventFilters, string prefix)
	{
		if (eventFilters == null)
		{
			return;
		}
		foreach (string eventFilter in eventFilters)
		{
			serializedEventFilters.Add(prefix + eventFilter);
		}
	}

	internal AnalyticsTenantConfig(Guid tenantId)
		: this(new AnalyticsTenantSettingsData(tenantId))
	{
	}

	internal AnalyticsTenantConfig(AnalyticsTenantSettingsData ts)
	{
		_ts = ts;
	}

	public void Update(IAnalyticsServiceApplication service)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (!SPFarm.Local.CurrentUserIsAdministrator(true))
		{
			if (_contextSite == null)
			{
				ULS.SendTraceTag(2364231u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsTenantConfig.Update: UnauthorizedAccessException - No ContextSite. Tenant = {0}", TenantId);
				throw new UnauthorizedAccessException();
			}
			if ((int)_contextSite.AdministrationSiteType != 1)
			{
				ULS.SendTraceTag(2364232u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsTenantConfig.Update: UnauthorizedAccessException - Not a TenantAdministration context site. Tenant = {0}, Site = {1}", TenantId, _contextSite.Url);
				throw new UnauthorizedAccessException();
			}
		}
		if (EventTypeDefinitions != null && EventTypeDefinitions.Count > 0)
		{
			using MemoryStream memoryStream = new MemoryStream();
			Formatter.Serialize(memoryStream, _eventTypeDefinitionCollection);
			_ts.EventTypeDefinitions = memoryStream.ToArray();
		}
		else
		{
			_ts.EventTypeDefinitions = null;
		}
		_ts.EventFilters = SerializeEventFilters();
		service.UpsertRawAnalyticsTenantSettings(_ts);
		_ts.Version += 1;
	}

	internal static int GetCustomEventTypeIdFromApplicationEventTypeId(SearchServiceApplicationProxy proxy, Guid tenantId, Guid appEventTypeId)
	{
		AnalyticsTenantSettingsCache analyticsTenantSettingsCache = AnalyticsTenantSettingsCacheManager.GetAnalyticsTenantSettingsCache(proxy);
		AnalyticsTenantConfig analyticsTenantConfig = analyticsTenantSettingsCache[tenantId];
		if (analyticsTenantConfig != null)
		{
			AnalyticsEventTypeDefinition analyticsEventTypeDefinition = analyticsTenantConfig.EventTypeDefinitions[appEventTypeId];
			if (analyticsEventTypeDefinition != null)
			{
				return analyticsEventTypeDefinition.EventTypeId;
			}
		}
		else if (!analyticsTenantSettingsCache.PreFetchSucceeded)
		{
			ULS.SendTraceTag(2376912u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "GetCustomEventTypeIdFromApplicationEventTypeId: Tenant settings could not be loaded.");
		}
		throw new ArgumentException(StringResourceManager.GetString((LocStringId)4135));
	}

	private static int FindFirstAvailableEventTypeId(AnalyticsEventTypeDefinitionCollection tenantEventTypeDefCollection)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 256; i <= 267; i++)
		{
			if (tenantEventTypeDefCollection[i] == null)
			{
				return i;
			}
		}
		throw new SPException(StringResourceManager.GetString((LocStringId)3369));
	}

	public AnalyticsEventTypeDefinition RegisterEventType(Guid customEventTypeId, string eventName, string appName)
	{
		if (customEventTypeId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("customEventTypeId");
		}
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = EventTypeDefinitions[customEventTypeId];
		if (analyticsEventTypeDefinition != null)
		{
			if (string.CompareOrdinal(analyticsEventTypeDefinition.ApplicationName, appName) == 0 && string.CompareOrdinal(analyticsEventTypeDefinition.EventName, eventName) == 0)
			{
				return analyticsEventTypeDefinition;
			}
			throw new ArgumentException("customEventTypeId");
		}
		int eventTypeId = FindFirstAvailableEventTypeId(EventTypeDefinitions);
		analyticsEventTypeDefinition = new AnalyticsEventTypeDefinition(eventTypeId, TenantId);
		analyticsEventTypeDefinition.AppEventTypeId = customEventTypeId;
		analyticsEventTypeDefinition.EventName = eventName;
		analyticsEventTypeDefinition.ApplicationName = appName;
		EventTypeDefinitions.AddEventTypeDefinition(analyticsEventTypeDefinition);
		return analyticsEventTypeDefinition;
	}

	public void UnregisterEventType(Guid customEventTypeId)
	{
		if (customEventTypeId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("customEventTypeId");
		}
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = EventTypeDefinitions[customEventTypeId];
		if (analyticsEventTypeDefinition != null)
		{
			EventTypeDefinitions.DeleteEventTypeDefinition(analyticsEventTypeDefinition.EventTypeId);
			return;
		}
		throw new ArgumentOutOfRangeException("customEventTypeId");
	}
}
