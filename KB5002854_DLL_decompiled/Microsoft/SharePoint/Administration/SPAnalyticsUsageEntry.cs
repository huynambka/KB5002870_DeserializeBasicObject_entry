using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AnalyticsUsageEntry", ServerTypeId = "47228DF5-E073-47CA-97A8-A0537B77A1DF", ManagedClientNamespace = "Microsoft.SharePoint.Client.Analytics", ScriptClientNamespace = "SP.Analytics")]
[DataContract]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAnalyticsUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	internal const int MaxItemIdLength = 1000;

	internal const int MaxCustomDataSize = 500;

	internal const int MaxStringLength = 100;

	internal const int MinEventWeight = 1;

	internal const int MinEventId = 1;

	private int m_eventTypeId;

	private Guid m_appEventTypeId;

	private Guid m_webApplicationId;

	private Guid m_siteId;

	private Guid m_scopeId;

	private string m_itemId;

	private string m_sessionId;

	private int m_weight = 1;

	private string m_customData;

	[DataMember]
	public int EventTypeId
	{
		get
		{
			return m_eventTypeId;
		}
		set
		{
			if (!IsValidEventTypeId(value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_eventTypeId = value;
		}
	}

	[DataMember]
	public Guid AppEventTypeId
	{
		get
		{
			return m_appEventTypeId;
		}
		set
		{
			m_appEventTypeId = value;
		}
	}

	[DataMember]
	public Guid WebApplicationId
	{
		get
		{
			return m_webApplicationId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				throw new ArgumentNullException("value");
			}
			m_webApplicationId = value;
		}
	}

	[DataMember]
	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				throw new ArgumentNullException("value");
			}
			m_siteId = value;
		}
	}

	[DataMember]
	public Guid ScopeId
	{
		get
		{
			return m_scopeId;
		}
		set
		{
			m_scopeId = value;
		}
	}

	[DataMember]
	public string ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			SetStringValue(value, 1000, allowEmpty: false, out m_itemId);
		}
	}

	[DataMember]
	public override string User
	{
		get
		{
			return base.User;
		}
		set
		{
			SetStringValue(value, 100, allowEmpty: true, out var member);
			base.User = member;
		}
	}

	[DataMember]
	public string SessionId
	{
		get
		{
			return m_sessionId;
		}
		set
		{
			SetStringValue(value, 100, allowEmpty: true, out m_sessionId);
		}
	}

	[DataMember]
	public int Weight
	{
		get
		{
			return m_weight;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_weight = value;
		}
	}

	[DataMember]
	public string CustomData
	{
		get
		{
			return m_customData;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_customData = string.Empty;
				return;
			}
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			int byteCount = uTF8Encoding.GetByteCount(value);
			if (byteCount > 500)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_customData = value;
		}
	}

	public override Type ParentType => typeof(SPAnalyticsUsageDefinition);

	public static bool IsValidEventTypeId(int eventTypeId)
	{
		if ((eventTypeId < 1 || eventTypeId > 3) && (eventTypeId < 256 || eventTypeId > 267))
		{
			if (eventTypeId >= 512)
			{
				return eventTypeId <= 544;
			}
			return false;
		}
		return true;
	}

	public SPAnalyticsUsageEntry(int eventTypeId, string itemId, SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		EventTypeId = eventTypeId;
		AppEventTypeId = Guid.Empty;
		WebApplicationId = site.WebApplication.Id;
		if (site.SiteSubscription != null)
		{
			SiteSubscriptionId = site.SiteSubscription.Id;
		}
		SiteId = site.ID;
		ItemId = itemId;
	}

	public SPAnalyticsUsageEntry(Guid appEventTypeId, string itemId, SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_eventTypeId = 0;
		AppEventTypeId = appEventTypeId;
		WebApplicationId = site.WebApplication.Id;
		if (site.SiteSubscription != null)
		{
			SiteSubscriptionId = site.SiteSubscription.Id;
		}
		SiteId = site.ID;
		ItemId = itemId;
	}

	internal SPAnalyticsUsageEntry(int eventTypeId, string itemId, Guid siteId, Guid webApplicationId, Guid siteSubscriptionId)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("siteId");
		}
		if (webApplicationId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("webApplicationId");
		}
		SiteId = siteId;
		WebApplicationId = webApplicationId;
		EventTypeId = eventTypeId;
		AppEventTypeId = Guid.Empty;
		SiteSubscriptionId = siteSubscriptionId;
		ItemId = itemId;
	}

	internal SPAnalyticsUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<int>("EventTypeId", out m_eventTypeId);
		info.TryGetValue<Guid>("AppEventTypeId", out m_appEventTypeId);
		info.TryGetValue<Guid>("WebApplicationId", out m_webApplicationId);
		info.TryGetValue<Guid>("SiteId", out m_siteId);
		info.TryGetValue<Guid>("ScopeId", out m_scopeId);
		info.TryGetValue<string>("ItemId", out m_itemId);
		info.TryGetValue<string>("SessionId", out m_sessionId);
		info.TryGetValue<int>("Weight", out m_weight);
		info.TryGetValue<string>("CustomData", out m_customData);
	}

	public SPAnalyticsUsageEntry(object[] value)
		: base(value)
	{
		m_eventTypeId = (int)value[SPUsageEntry.CommonColumnCount];
		m_appEventTypeId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_webApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + 3];
		m_scopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 4];
		m_itemId = (string)value[SPUsageEntry.CommonColumnCount + 5];
		m_sessionId = (string)value[SPUsageEntry.CommonColumnCount + 6];
		m_weight = (int)value[SPUsageEntry.CommonColumnCount + 7];
		m_customData = (string)value[SPUsageEntry.CommonColumnCount + 8];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		GetBaseObjectData(info);
		info.AddValue("EventTypeId", m_eventTypeId);
		info.AddValue("AppEventTypeId", m_appEventTypeId);
		info.AddValue("WebApplicationId", m_webApplicationId);
		info.AddValue("SiteId", m_siteId);
		info.AddValue("ScopeId", m_scopeId);
		info.AddValue("ItemId", m_itemId);
		info.AddValue("SessionId", m_sessionId);
		info.AddValue("Weight", m_weight);
		info.AddValue("CustomData", m_customData);
	}

	private static void SetStringValue(string value, int maxLength, bool allowEmpty, out string member)
	{
		if (string.IsNullOrEmpty(value))
		{
			if (!allowEmpty)
			{
				throw new ArgumentNullException("value");
			}
		}
		else if (value.Length > maxLength)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		member = value;
	}

	private static void LogAnalyticsEventHelperForAnonCsom(int eventTypeId, Action<SPContext> code)
	{
		if (!IsValidEventTypeId(eventTypeId))
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		LogAnalyticsEventHelperForAnonCsomCore(code);
	}

	private static void LogAnalyticsEventHelperForAnonCsomCore(Action<SPContext> code)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
		{
			SPContext current = SPContext.Current;
			if (current == null)
			{
				string message = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage");
				throw new InvalidOperationException(message);
			}
			code(current);
		}
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public static void LogAnalyticsEvent(int eventTypeId, string itemId)
	{
		try
		{
			LogAnalyticsEventHelperForAnonCsom(eventTypeId, delegate(SPContext context)
			{
				LogAnalyticsEvent(eventTypeId, itemId, (context.Web == null) ? Guid.Empty : context.Web.ID, context.Site);
			});
		}
		catch (Exception arg)
		{
			ULS.SendTraceTag(7090626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"Encountered an Exception when attempting to log analytics event. Exception:{arg}");
		}
	}

	public static void LogAnalyticsEvent(int eventTypeId, string itemId, Guid rollupScopeId)
	{
		if (!IsValidEventTypeId(eventTypeId))
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			string message = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage");
			throw new InvalidOperationException(message);
		}
		LogAnalyticsEvent(eventTypeId, itemId, rollupScopeId, current.Site);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public static void LogAnalyticsEvent2(int eventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
	{
		LogAnalyticsEventHelperForAnonCsom(eventTypeId, delegate(SPContext context)
		{
			LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, itemId, context.Site)
			{
				ScopeId = rollupScopeId,
				SiteId = siteId,
				User = userId
			});
		});
	}

	public static void LogAnalyticsEvent(int eventTypeId, string itemId, SPSite site)
	{
		if (!IsValidEventTypeId(eventTypeId))
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, itemId, site));
	}

	public static void LogAnalyticsEvent(int eventTypeId, string itemId, Guid rollupScopeId, SPSite site)
	{
		if (!IsValidEventTypeId(eventTypeId))
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		SPAnalyticsUsageEntry sPAnalyticsUsageEntry = new SPAnalyticsUsageEntry(eventTypeId, itemId, site);
		sPAnalyticsUsageEntry.ScopeId = rollupScopeId;
		LogAnalyticsEvent(sPAnalyticsUsageEntry);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public static void LogAnalyticsAppEvent(Guid appEventTypeId, string itemId)
	{
		LogAnalyticsEventHelperForAnonCsomCore(delegate(SPContext context)
		{
			LogAnalyticsEvent(appEventTypeId, itemId, (context.Web == null) ? Guid.Empty : context.Web.ID, context.Site);
		});
	}

	public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, Guid rollupScopeId)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			string message = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage");
			throw new InvalidOperationException(message);
		}
		LogAnalyticsEvent(appEventTypeId, itemId, rollupScopeId, current.Site);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public static void LogAnalyticsAppEvent2(Guid appEventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
	{
		LogAnalyticsEventHelperForAnonCsomCore(delegate(SPContext context)
		{
			LogAnalyticsEvent(new SPAnalyticsUsageEntry(appEventTypeId, itemId, context.Site)
			{
				ScopeId = rollupScopeId,
				SiteId = siteId,
				User = userId
			});
		});
	}

	public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, SPSite site)
	{
		LogAnalyticsEvent(new SPAnalyticsUsageEntry(appEventTypeId, itemId, site));
	}

	public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, Guid rollupScopeId, SPSite site)
	{
		SPAnalyticsUsageEntry sPAnalyticsUsageEntry = new SPAnalyticsUsageEntry(appEventTypeId, itemId, site);
		sPAnalyticsUsageEntry.ScopeId = rollupScopeId;
		LogAnalyticsEvent(sPAnalyticsUsageEntry);
	}

	public static void LogGlobalAnalyticsEvent(int eventTypeId, Guid globalItemId, SPSite site)
	{
		if (!IsValidEventTypeId(eventTypeId))
		{
			throw new ArgumentOutOfRangeException("eventTypeId");
		}
		SPAnalyticsUsageEntry sPAnalyticsUsageEntry = new SPAnalyticsUsageEntry(eventTypeId, globalItemId.ToString("N"), site);
		sPAnalyticsUsageEntry.SiteSubscriptionId = globalItemId;
		sPAnalyticsUsageEntry.SiteId = globalItemId;
		LogAnalyticsEvent(sPAnalyticsUsageEntry);
	}

	public static void LogAnalyticsEvent(SPAnalyticsUsageEntry analyticsUsageEntry)
	{
		try
		{
			if (analyticsUsageEntry == null)
			{
				throw new ArgumentNullException("analyticsUsageEntry");
			}
			if (analyticsUsageEntry.SiteId == Guid.Empty)
			{
				throw new ArgumentException("analyticsUsageEntry.SiteId");
			}
			if (string.IsNullOrEmpty(analyticsUsageEntry.User))
			{
				analyticsUsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
			}
			else if (!analyticsUsageEntry.User.Equals(SPUtility.GetCurrentThreadUserLogin(), StringComparison.OrdinalIgnoreCase))
			{
				analyticsUsageEntry.CustomData = "userId_mismatch";
				ULS.SendTraceTag(4072788u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Encountered User ID mismatch for analytics event");
			}
			if (SPUtility.IsUserAnonymous)
			{
				if (string.IsNullOrEmpty(analyticsUsageEntry.User))
				{
					HttpContext current = HttpContext.Current;
					if (current != null)
					{
						analyticsUsageEntry.User = SPRequestModule.GetUsageIdCookie(current);
					}
				}
				analyticsUsageEntry.User = "anon:" + analyticsUsageEntry.User;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				throw new InvalidOperationException();
			}
			local.LogUsage(analyticsUsageEntry);
		}
		catch (Exception arg)
		{
			ULS.SendTraceTag(7090627u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"Encountered an Exception when attempting to log analytics event. Exception:{arg}");
		}
	}

	public static string RemapEventToDefaultZone(Guid siteId, string itemId)
	{
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
		if (sPSiteLookupInfo != null)
		{
			if (sPSiteLookupInfo.HostHeaderIsSiteName)
			{
				Uri result = null;
				Uri.TryCreate(itemId, UriKind.Absolute, out result);
				if (result != null)
				{
					Uri result2 = null;
					Uri.TryCreate(SPHostHeaderSiteUri.GetSchemeString(((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + sPSiteLookupInfo.Path, UriKind.Absolute, out result2);
					if (result2 != null)
					{
						return SPUrlUtility.CombineUrl(SPHostHeaderSiteUri.GetSchemeString(((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + result2.Authority, result.PathAndQuery);
					}
				}
			}
			else
			{
				Uri result3 = null;
				Uri.TryCreate(itemId, UriKind.Absolute, out result3);
				if (result3 != null)
				{
					SPAlternateUrl sPAlternateUrl = SPAlternateUrl.Lookup(result3);
					if (sPAlternateUrl != null)
					{
						SPAlternateUrl responseUrl = sPAlternateUrl.Collection.GetResponseUrl(SPUrlZone.Default);
						if (responseUrl != null)
						{
							return SPUrlUtility.CombineUrl(responseUrl.Uri.AbsoluteUri, result3.PathAndQuery);
						}
					}
				}
			}
		}
		return itemId;
	}
}
