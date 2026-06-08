using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Timers;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UserContextManagement
{
	internal const double DEFAULT_CACHE_TIMEOUT = 21600000.0;

	private const double SSA_PROPERTIES_CACHE_TIME = 120000.0;

	private const string DEFAULT_USER_PROPERTIES_FOR_CONTEXT = "SPS-Location,SPS-Responsibility";

	private SearchServiceApplication searchApplication;

	private SearchServiceApplicationProxy searchApplicationProxy;

	private UserProfileManager um;

	private static Dictionary<string, UserContextManagement> instances;

	private static object instancesDictionaryCreatorLock;

	private static object instancesLock;

	private UserContextCache cache;

	private double currentTimeout = 21600000.0;

	private System.Timers.Timer propertiesSynchTimer;

	private string CONTEXT_KEYWORD_PROPERTIES = "CONTEXT_KEYWORD_PROPERTIES";

	private static object InstancesDictionaryCreatorLock
	{
		get
		{
			if (instancesDictionaryCreatorLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref instancesDictionaryCreatorLock, value, null);
			}
			return instancesDictionaryCreatorLock;
		}
	}

	private static object InstancesLock
	{
		get
		{
			if (instancesLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref instancesLock, value, null);
			}
			return instancesLock;
		}
	}

	internal static string DefaultUserContextProperites => "SPS-Location,SPS-Responsibility";

	internal static Dictionary<string, UserContextManagement> Instances
	{
		get
		{
			lock (InstancesDictionaryCreatorLock)
			{
				if (instances == null)
				{
					instances = new Dictionary<string, UserContextManagement>();
				}
			}
			return instances;
		}
	}

	private UserProfileManager UserProfileManager
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			string text = "UserContextManagement::UserProfileManager";
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				if (um == null)
				{
					SPServiceContext current = SPServiceContext.Current;
					if (current != (SPServiceContext)null)
					{
						um = new UserProfileManager(current, IgnoreUserPrivacy: true);
					}
				}
				return um;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private string[] UserContextPropertyNames => InternalGetUserContextPropertyNames().Split(',');

	internal List<Property> UserContextProperties
	{
		get
		{
			List<Property> list = null;
			if (cache != null)
			{
				list = cache.GetObject(CONTEXT_KEYWORD_PROPERTIES) as List<Property>;
			}
			if (list == null)
			{
				list = new List<Property>();
				string[] userContextPropertyNames = UserContextPropertyNames;
				string[] array = userContextPropertyNames;
				foreach (string strPropName in array)
				{
					UserProfileManager userProfileManager = UserProfileManager;
					if (userProfileManager == null)
					{
						continue;
					}
					try
					{
						Property propertyByName = userProfileManager.Properties.GetPropertyByName(strPropName);
						if (propertyByName != null)
						{
							list.Add(propertyByName);
						}
					}
					catch (PropertyNotDefinedException ex)
					{
						ULS.SendTraceTag(1731487848u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "UserContextManagement::UserContextProperties--Property not found: {0}. Ex: {1}", "<PII propertyName>", ex.GetType());
					}
				}
				if (cache != null)
				{
					cache.Add(CONTEXT_KEYWORD_PROPERTIES, list);
				}
			}
			return list;
		}
	}

	private double CacheTimeout
	{
		get
		{
			return currentTimeout;
		}
		set
		{
			currentTimeout = value;
		}
	}

	private static double SecondsToNextFullUpdateMinute => 120.0 - (double)DateTime.Now.Second;

	internal static UserContextManagement GetInstance(SearchServiceApplicationProxy searchAppProxy)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		ULS.SendTraceTag(1719034672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Enter UserContextManagement::GetInstance({0})", searchAppProxy);
		if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAppProxy");
		}
		string text = string.Concat("UserContextManagement::GetInstance(", searchAppProxy, ")");
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string key = CreateKey(searchAppProxy);
			lock (InstancesLock)
			{
				UserContextManagement value = null;
				if (!Instances.TryGetValue(key, out value))
				{
					ULS.SendTraceTag(1719034673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::New Instance with for {0}. Not existing yet!", searchAppProxy);
					value = new UserContextManagement(searchAppProxy);
					Instances.Add(key, value);
				}
				CheckAndUpdateCacheTimeoutIfNeeded(value);
				value.searchApplicationProxy = searchAppProxy;
				return value;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static UserContextManagement GetInstance(SearchServiceApplication searchApp)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		ULS.SendTraceTag(1719034674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Enter UserContextManagement::GetInstance({0})", searchApp);
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		string text = string.Concat("UserContextManagement::GetInstance(", searchApp, ")");
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string key = CreateKey(searchApp);
			lock (InstancesLock)
			{
				UserContextManagement value = null;
				if (!Instances.TryGetValue(key, out value))
				{
					ULS.SendTraceTag(1719034675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::New Instance with for {0}. Not existing yet!", searchApp);
					value = new UserContextManagement(searchApp);
					Instances.Add(key, value);
				}
				value.searchApplication = searchApp;
				return value;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void CheckAndUpdateCacheTimeoutIfNeeded(UserContextManagement cmreturn)
	{
		double num = cmreturn.ReadCacheTimeout();
		if (num == cmreturn.CacheTimeout)
		{
			return;
		}
		ULS.SendTraceTag(1719034676u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::Cache timeout changed. Updating cache! Was {0}. Now {1}. ", cmreturn.CacheTimeout, num);
		if (cmreturn.cache == null && num > 0.0)
		{
			cmreturn.CacheTimeout = num;
			cmreturn.InitCacheAndUpdateTimer();
		}
		else if (cmreturn.cache != null && num <= 0.0)
		{
			cmreturn.cache = null;
		}
		else if (cmreturn.cache != null && num > 0.0)
		{
			if (num < cmreturn.CacheTimeout)
			{
				cmreturn.cache.Clear();
			}
			cmreturn.cache.DefaultCacheItemExpirationInMilliSeconds = cmreturn.CacheTimeout;
		}
		cmreturn.CacheTimeout = num;
	}

	private static string CreateKey(SearchServiceApplication searchApp)
	{
		return ((SPPersistedObject)searchApp).Id.ToString();
	}

	private static string CreateKey(SearchServiceApplicationProxy searchAppProxy)
	{
		return ((SPPersistedObject)searchAppProxy).Id.ToString();
	}

	public void CleanCache()
	{
		if (cache != null)
		{
			cache.Clear();
		}
	}

	private UserContextManagement(SearchServiceApplicationProxy searchAppProxy)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::Construct({0})", new object[1] { searchAppProxy });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			searchApplicationProxy = searchAppProxy;
			InitCacheAndUpdateTimer();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private UserContextManagement(SearchServiceApplication searchApp)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::Construct({0})", new object[1] { searchApp });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			searchApplication = searchApp;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void InitCacheAndUpdateTimer()
	{
		ULS.SendTraceTag(1719034677u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::InitCacheAndUpdateTimer Create Cache with timeout {0}", CacheTimeout);
		cache = new UserContextCache(CacheTimeout);
		SetupPropertiesSynchTimer();
	}

	private string CachedUserProperties(string userName)
	{
		return ((cache == null) ? null : cache[userName]) as string;
	}

	internal string GetUserContextURLParameter(UserProfile user)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (SearchCommon.IsUserAnonymousOrGuest)
		{
			ULS.SendTraceTag(1731292515u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::GetUserContextURLParameterInternal - Current user is anonymous.");
			return string.Empty;
		}
		if (user == null)
		{
			return string.Empty;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::GetUserContextURLParameter({0})", new object[1] { user.ID.ToString() });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string text2 = CachedUserProperties(user.ID.ToString());
			if (text2 == null)
			{
				ULS.SendTraceTag(1719034678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::GetUserContextURLParameter -> Parameter not in cache!");
				text2 = GetUserContextURLParameterInternal(user);
				if (cache != null)
				{
					cache.Add(user.ID.ToString(), text2);
				}
			}
			return text2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal string GetUserContextURLParameter(Guid userGuid)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (SearchCommon.IsUserAnonymousOrGuest)
		{
			ULS.SendTraceTag(1731292516u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::GetUserContextURLParameterInternal - Current user is anonymous.");
			return string.Empty;
		}
		if (userGuid == Guid.Empty)
		{
			return string.Empty;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::GetUserContextURLParameter({0})", new object[1] { userGuid.ToString() });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string text2 = CachedUserProperties(userGuid.ToString());
			if (text2 == null)
			{
				ULS.SendTraceTag(1731292517u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::GetUserContextURLParameter -> Parameter not in cache!");
				UserProfile currentUserProfile = SearchCommon.CurrentUserProfile;
				if (currentUserProfile != null && currentUserProfile.ID == userGuid)
				{
					text2 = GetUserContextURLParameterInternal(currentUserProfile);
					if (cache != null)
					{
						cache.Add(currentUserProfile.ID.ToString(), text2);
					}
				}
				else
				{
					text2 = string.Empty;
				}
			}
			return text2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal string GetUserContextURLParameterInternal(UserProfile up)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::GetUserContextURLParameterInternal({0})", new object[1] { up });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			try
			{
				string text2 = null;
				string[] userContextPropertyNames = UserContextPropertyNames;
				foreach (string text3 in userContextPropertyNames)
				{
					try
					{
						text2 = string.Empty;
						if (text3 != null)
						{
							text2 = text3.Trim();
						}
						if (up != null && up[text2] != null)
						{
							UserProfileValueCollection userProfileValueCollection = up[text2];
							string text4 = "";
							string value = userProfileValueCollection.Value as string;
							if (userProfileValueCollection.ProfileSubtypeProperty.CoreProperty.IsMultivalued)
							{
								text4 = userProfileValueCollection.ProfileSubtypeProperty.CoreProperty.Separator switch
								{
									MultiValueSeparator.Semicolon => ";", 
									MultiValueSeparator.Comma => ",", 
									MultiValueSeparator.Newline => "\n", 
									_ => "", 
								};
								StringBuilder stringBuilder2 = new StringBuilder();
								bool flag = false;
								foreach (object item in userProfileValueCollection)
								{
									if (item != null)
									{
										if (flag)
										{
											stringBuilder2.Append(text4);
										}
										stringBuilder2.Append(item as string);
										flag = true;
									}
								}
								value = stringBuilder2.ToString();
							}
							stringBuilder.Append(text2 + ":" + text4 + ":" + EscapeSpecialCharacters(value) + "|");
						}
						else
						{
							stringBuilder.Append(text2 + "::|");
						}
					}
					catch (PropertyNotDefinedException ex)
					{
						ULS.SendTraceTag(1731487845u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Property (ManagedProperty): {0} does not exist in user profile. Ex: {1}", text2, ex.GetType());
					}
				}
				return stringBuilder.ToString();
			}
			catch (ArgumentNullException ex2)
			{
				ULS.SendTraceTag(1731487846u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Could not build User Context properties for user {0}. Ex: {1}", (up != null) ? "<PII up.ID.ToString()>" : null, ex2.GetType());
			}
			catch (ArgumentOutOfRangeException ex3)
			{
				ULS.SendTraceTag(1731487847u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Could not build User Context properties for user {0}. Ex: {1}", (up != null) ? "<PII up.ID.ToString()>" : null, ex3.GetType());
			}
			return "";
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string EscapeSpecialCharacters(object value)
	{
		string text = value as string;
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return text.Trim().Replace("|", "\\|").Replace(":", "\\:");
	}

	private string InternalGetUserContextPropertyNames()
	{
		if (!(GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchContextProperties) is string text) || string.IsNullOrEmpty(text.Trim()))
		{
			return "SPS-Location,SPS-Responsibility";
		}
		return text;
	}

	internal double ReadCacheTimeout()
	{
		if (GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchContextCacheTimeout) is string text)
		{
			try
			{
				if (text.Trim().Length > 0)
				{
					double num = double.Parse(text, NumberFormatInfo.InvariantInfo);
					if (num > 0.0)
					{
						return num;
					}
				}
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(1731487849u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "UserContextManagement::ReadCacheTimeout - Could not convert the configured value '" + ((text == null) ? string.Empty : ((text.Length < 100) ? text : (text.Substring(0, 99) + "..."))) + "' to a double value. Ex: {0}", ex.GetType());
			}
			catch (OverflowException ex2)
			{
				ULS.SendTraceTag(1731487850u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "USerContextManagement::ReadCacheTimeout - Could not convert the configured value '" + ((text == null) ? string.Empty : ((text.Length < 100) ? text : (text.Substring(0, 99) + "..."))) + "' to a double value. Ex: {0}", ex2.GetType());
			}
		}
		return CacheTimeout;
	}

	private void SetupPropertiesSynchTimer()
	{
		double secondsToNextFullUpdateMinute = SecondsToNextFullUpdateMinute;
		ULS.SendTraceTag(1719034679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::SetupPropertiesSynchTimer - Sync SSA properties in {0}ms again.", 1000.0 * secondsToNextFullUpdateMinute);
		if (propertiesSynchTimer != null)
		{
			propertiesSynchTimer.Stop();
			propertiesSynchTimer = null;
		}
		propertiesSynchTimer = new System.Timers.Timer(1000.0 * secondsToNextFullUpdateMinute);
		propertiesSynchTimer.Elapsed += PropertiesSynchTimer_Elapsed;
		propertiesSynchTimer.Start();
	}

	private void PropertiesSynchTimer_Elapsed(object sender, ElapsedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "UserContextManagement::PropertiesSynchTimer_Elapsed - Updating properties!";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (propertiesSynchTimer == null)
			{
				return;
			}
			propertiesSynchTimer.Enabled = false;
			if (cache == null)
			{
				ULS.SendTraceTag(1719034680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::PropertiesSynchTimer_Elapsed -> Cache not available anymore! Not updating properties anymore!");
				propertiesSynchTimer = null;
				return;
			}
			RefreshConfigProperties();
			ULS.SendTraceTag(1719034681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::PropertiesSynchTimer_Elapsed -> Do next update in {0}s", SecondsToNextFullUpdateMinute);
			propertiesSynchTimer.Interval = 1000.0 * SecondsToNextFullUpdateMinute;
			propertiesSynchTimer.Start();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LogCacheStatistics();
	}

	private void LogCacheStatistics()
	{
		if (cache != null)
		{
			long cacheMisses = cache.CacheMisses;
			long cacheHits = cache.CacheHits;
			ULS.SendTraceTag(1719034928u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserContextManagement::LogCacheStatistics Cache -> Entries:{0} Hits:{1} Misses:{2}", cache.Count, cacheHits, cacheMisses);
		}
	}

	private void RefreshConfigProperties()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "Enter UserContextManagement::RefreshConfigProperties";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (cache == null)
			{
				return;
			}
			ULS.SendTraceTag(1719034929u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Enter UserContextManagement::Cache is existing. Update Cache with FAST properites from SSA");
			string[] names = Enum.GetNames(typeof(FastServiceApplicationProperties));
			if ((SPPersistedObject)(object)searchApplication != (SPPersistedObject)null)
			{
				string[] array = names;
				foreach (string text2 in array)
				{
					cache.Add(text2, GetFSSearchServiceApplicationProperty(text2, string.Empty), 120000.0);
				}
				return;
			}
			Dictionary<string, string> propertyBag = searchApplicationProxy.GetSearchServiceApplicationInfo().PropertyBag;
			string[] array2 = names;
			foreach (string text3 in array2)
			{
				cache.Add(text3, GetFSSearchServiceApplicationProxyProperty(propertyBag, text3, string.Empty), 120000.0);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static object GetFSSearchServiceApplicationProxyProperty(Dictionary<string, string> bag, string property, object defaultValue)
	{
		if (bag == null)
		{
			return defaultValue;
		}
		string value = null;
		if (bag.TryGetValue(property, out value))
		{
			return value;
		}
		return defaultValue;
	}

	private object GetFSSearchServiceApplicationProperty(string property, object defaultValue)
	{
		if ((SPPersistedObject)(object)searchApplication != (SPPersistedObject)null)
		{
			if (((SPPersistedObject)searchApplication).Properties.ContainsKey(property))
			{
				object obj = ((SPPersistedObject)searchApplication).Properties[property];
				if (obj != null)
				{
					return obj;
				}
			}
		}
		else if ((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null)
		{
			Dictionary<string, string> propertyBag = searchApplicationProxy.GetSearchServiceApplicationInfo().PropertyBag;
			string value = null;
			if (propertyBag.TryGetValue(property, out value))
			{
				return value;
			}
		}
		return defaultValue;
	}

	internal object GetCachedSearchServiceAppProperty(FastServiceApplicationProperties key)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "UserContextManagement::GetCachedSearchServiceAppProperty({0})", new object[1] { key });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			string propertyString = FastServiceApplicationPropertiesHelper.GetPropertyString(key);
			object obj = null;
			if (cache != null)
			{
				obj = cache.GetObject(propertyString);
			}
			if (obj == null)
			{
				ULS.SendTraceTag(1719034930u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text + " -> Not in cache! getting from SSA/SSA-Proxy!");
				if (cache != null)
				{
					RefreshConfigProperties();
					obj = cache.GetObject(propertyString);
				}
				else
				{
					obj = GetFSSearchServiceApplicationProperty(propertyString, "");
				}
				if (cache != null)
				{
					if (obj != null)
					{
						cache.Add(propertyString, obj, 120000.0);
					}
					else
					{
						obj = "";
						cache.Add(propertyString, obj, 120000.0);
					}
				}
				return obj;
			}
			return obj;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
