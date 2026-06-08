using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class UserPreference
{
	[Flags]
	public enum Settings : ulong
	{
		ShowPrequerySuggestion = 1uL,
		ShowPersonalSuggestions = 2uL,
		OpenDocumentsInClient = 4uL
	}

	private const int SublangDefault = 1;

	private const int LangChinese = 4;

	private const int LangSpanish = 10;

	private const int LangPortuguese = 22;

	private const int LangSerbian = 26;

	private const int SubLangChineseTraditional = 1;

	private const int SubLangChineseSimplified = 2;

	private const int SubLangChineseHongKong = 3;

	private const int SubLangChineseMacau = 5;

	private const int SubLangChineseTraditionalHant = 31;

	private const int SubLangSpanishModern = 3;

	private const int SubLangSpanishMexican = 2;

	private const int SubLangPortugueseBrazil = 1;

	private const int SubLangPortuguesePortugal = 2;

	private const int SubLangSerbianCroatian = 1;

	private const int SubLangSerbianLatin = 2;

	private const int SubLangSerbianCyrillic = 3;

	private const int SubLangSerbianBosniaHerzegovinaLatin = 6;

	private const int SubLangSerbianBosniaHerzegovinaCyrillic = 7;

	private const int SubLangSerbianMontenegroLatin = 11;

	private const int SubLangSerbianMontenegroCyrillic = 12;

	private const int SubLangSerbianSerbiaLatin = 9;

	private const int SubLangSerbianSerbiaCyrillic = 10;

	private const string EmptyValue = "0";

	private UserPreferenceSerializeHelper serializeHelper;

	private int[] searchLanguages;

	public int[] QueryLanguages
	{
		get
		{
			if (searchLanguages != null)
			{
				return searchLanguages;
			}
			return serializeHelper.QueryLanguages;
		}
		set
		{
			serializeHelper.QueryLanguages = value;
		}
	}

	public string CustomString
	{
		get
		{
			return serializeHelper.CustomString;
		}
		set
		{
			serializeHelper.CustomString = value;
		}
	}

	internal static int LangId(int lcid)
	{
		return (short)lcid & 0x3FF;
	}

	internal static int SubLangId(int lcid)
	{
		return (short)lcid >> 10;
	}

	internal static int MakeLCID(int primaryLangId, int subLangId)
	{
		return ((ushort)(short)subLangId << 10) | (ushort)primaryLangId;
	}

	internal static string GetWordBreakerLanguage(int lcid)
	{
		int lcid2 = NormalizeSearchLanguageLocale(lcid);
		if (lcid == 0)
		{
			return "en";
		}
		CultureInfo cultureInfo;
		try
		{
			cultureInfo = new CultureInfo(lcid);
		}
		catch (ArgumentException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(23598492u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Unable to lookup culture for locale: {0}", lcid.ToString());
			}
			cultureInfo = CultureInfo.InvariantCulture;
		}
		if (LangId(lcid2) != 4)
		{
			return cultureInfo.TwoLetterISOLanguageName;
		}
		return cultureInfo.Name.ToLower(CultureInfo.InvariantCulture);
	}

	internal static int NormalizeSearchLanguageLocale(int lcid)
	{
		int num = LangId(lcid);
		int num2 = SubLangId(lcid);
		int result = 0;
		switch (num)
		{
		case 4:
			result = ((num2 != 1 && num2 != 3 && num2 != 5 && num2 != 31) ? MakeLCID(4, 2) : MakeLCID(4, 1));
			break;
		case 10:
			result = ((num2 != 3 && num2 != 2) ? MakeLCID(10, 3) : lcid);
			break;
		case 22:
			result = ((num2 != 1 && num2 != 2) ? MakeLCID(22, 1) : lcid);
			break;
		case 26:
			switch (num2)
			{
			case 1:
			case 2:
			case 3:
				result = lcid;
				break;
			case 7:
			case 10:
			case 12:
				result = MakeLCID(26, 3);
				break;
			case 6:
			case 9:
			case 11:
				result = MakeLCID(26, 2);
				break;
			}
			break;
		default:
			result = MakeLCID(num, 1);
			break;
		}
		return result;
	}

	private UserPreference()
	{
	}

	private UserPreference(UserPreferenceSerializeHelper serializeHelper)
	{
		DataVerification.ThrowIfNull(serializeHelper, "serializeHelper");
		this.serializeHelper = serializeHelper;
	}

	private static Guid GetTenantIdFromContext(SPContext context)
	{
		Guid result = SearchObjectOwner.DefaultTenantId;
		if (context.SiteSubscription != null && context.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			result = context.SiteSubscription.Id.Id;
		}
		return result;
	}

	public void EnableSetting(Settings settingFlag)
	{
		serializeHelper.Settings = EnableBit(serializeHelper.Settings, (ulong)settingFlag);
	}

	public void DisableSetting(Settings settingFlag)
	{
		serializeHelper.Settings = DisableBit(serializeHelper.Settings, (ulong)settingFlag);
	}

	public bool IsSettingEnabled(Settings settingFlag)
	{
		return IsBitEnabled(serializeHelper.Settings, (ulong)settingFlag);
	}

	public void EnableCustomSetting(ulong settingFlag)
	{
		serializeHelper.CustomSettings = EnableBit(serializeHelper.CustomSettings, settingFlag);
	}

	public void DisableCustomSetting(ulong settingFlag)
	{
		serializeHelper.CustomSettings = DisableBit(serializeHelper.CustomSettings, settingFlag);
	}

	public bool IsCustomSettingEnabled(ulong settingFlag)
	{
		return IsBitEnabled(serializeHelper.CustomSettings, settingFlag);
	}

	public static UserPreference GetUserPreference()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UserPreference.GetUserPreference");
		try
		{
			DataVerification.ThrowIfNull(SPContext.Current, "SPContext.Current");
			return GetUserPreference(lookupFromCache: true, SPContext.Current);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static UserPreference GetUserPreference(bool lookupFromCache)
	{
		DataVerification.ThrowIfNull(SPContext.Current, "SPContext.Current");
		return GetUserPreference(lookupFromCache, SPContext.Current);
	}

	public static UserPreference GetUserPreference(bool lookupFromCache, SPContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UserPreference.GetUserPreference");
		try
		{
			DataVerification.ThrowIfNull(context, "context");
			ULS.SendTraceTag(1701590644u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Use cache: '{0}'.", lookupFromCache);
			if (SearchCommon.IsUserAnonymous)
			{
				ULS.SendTraceTag(1701590645u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Current user is anonymous, returning default perference.");
				return new UserPreference(new UserPreferenceSerializeHelper());
			}
			SPUser currentUser = context.Web.CurrentUser;
			if (currentUser == null)
			{
				ULS.SendTraceTag(1718837816u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Current user does not have permission to browser user info, returning default perference.");
				return new UserPreference(new UserPreferenceSerializeHelper());
			}
			byte[] binaryId = currentUser.GetBinaryId();
			DataVerification.ThrowIfNull(binaryId, "userID");
			SearchAdminUtils.GetCurrentUserName();
			UserPreference userPreference = null;
			HttpContext current = HttpContext.Current;
			if (current != null && lookupFromCache)
			{
				userPreference = GetFromCache(current, currentUser, context);
				if (userPreference != null)
				{
					ULS.SendTraceTag(1701590646u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Found object in cache. Object version is '{0}'.", userPreference.serializeHelper.Version);
					userPreference.UpdateSearchLanguages(context);
					return userPreference;
				}
			}
			UserPreferenceSerializeHelper userPreferenceSerializeHelper = null;
			ULS.SendTraceTag(1701590647u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Calling proxy.");
			SPMonitoredScope val2 = new SPMonitoredScope("SearchServiceApplicationProxy.GetUserPreferenceSerializeHelper");
			try
			{
				userPreferenceSerializeHelper = GetSearchServiceApplicationProxy(context.Web.Site).GetUserPreferenceSerializeHelperForTenant(GetTenantIdFromContext(context), binaryId);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (userPreferenceSerializeHelper != null)
			{
				userPreference = new UserPreference(userPreferenceSerializeHelper);
				ULS.SendTraceTag(1701590648u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - Retrieved user preference from DB. DB version is '{0}'.", userPreferenceSerializeHelper.Version);
			}
			else
			{
				userPreference = new UserPreference(new UserPreferenceSerializeHelper());
				ULS.SendTraceTag(1701590649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetUserPreference - User preference does not exist in DB yet.");
			}
			userPreference.UpdateSearchLanguages(context);
			if (current != null)
			{
				SetToCache(current, userPreference, currentUser, context);
			}
			return userPreference;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void UpdateSearchLanguages(SPContext context)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (context.Web.Site.CompatibilityLevel == 14)
		{
			return;
		}
		SPLanguageCollection preferredSearchLanguages = context.Web.CurrentUser.LanguageSettings.PreferredSearchLanguages;
		int[] array = new int[((SPBaseCollection)preferredSearchLanguages).Count];
		int num = 0;
		foreach (SPLanguage item in (SPBaseCollection)preferredSearchLanguages)
		{
			SPLanguage val = item;
			int num2 = NormalizeSearchLanguageLocale(val.LCID);
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (array[i] == num2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				array[num++] = num2;
			}
		}
		searchLanguages = new int[num];
		for (int j = 0; j < num; j++)
		{
			searchLanguages[j] = array[j];
		}
	}

	public static void SetUserPreference(UserPreference preference)
	{
		DataVerification.ThrowIfNull(SPContext.Current, "SPContext.Current");
		UpdatePreference(preference, fClearClickHistory: false, SPContext.Current);
	}

	public static void ClearUserClickHistory(UserPreference preference)
	{
		DataVerification.ThrowIfNull(SPContext.Current, "SPContext.Current");
		UpdatePreference(preference, fClearClickHistory: true, SPContext.Current);
	}

	internal static void UpdatePreference(UserPreference preference, bool fClearClickHistory, SPContext context)
	{
		DataVerification.ThrowIfNull(context, "context");
		DataVerification.ThrowIfNull(preference, "preference");
		ULS.SendTraceTag(1701590650u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetUserPreference - Object version is '{0}'.", preference.serializeHelper.Version);
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			SPUtility.EnsureAuthentication(context.Web);
		}
		SPUser currentUser = context.Web.CurrentUser;
		if (currentUser == null)
		{
			ULS.SendTraceTag(1718837817u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetUserPreference - Current user does not have permission to browser user info.");
			throw new UnauthorizedAccessException();
		}
		byte[] binaryId = currentUser.GetBinaryId();
		string currentUserName = SearchAdminUtils.GetCurrentUserName();
		DataVerification.ThrowIfNull(binaryId, "userID");
		ULS.SendTraceTag(1701590832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetUserPreference - Calling proxy.");
		int num = ((!fClearClickHistory) ? GetSearchServiceApplicationProxy(context.Web.Site).SetUserPreferenceSerializeHelperSuggestionSettings(GetTenantIdFromContext(context), binaryId, currentUserName, preference.IsSettingEnabled(Settings.ShowPrequerySuggestion), preference.IsSettingEnabled(Settings.ShowPersonalSuggestions), preference.serializeHelper) : GetSearchServiceApplicationProxy(context.Web.Site).ClearUserClickHistory(GetTenantIdFromContext(context), binaryId, currentUserName, preference.serializeHelper));
		if (num != preference.serializeHelper.Version + 1)
		{
			ULS.SendTraceTag(1701590833u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UserPreference::SetUserPreference - Update failed due to version mismatch. Object version is '{0}'", preference.serializeHelper.Version);
			throw new UpdatedConcurrencyException(StringResourceManager.GetString(LocStringId.UserPreference_DBUpdate_Failed));
		}
		ULS.SendTraceTag(1701590834u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetUserPreference - Updating object version from '{0}' to DB version '{1}'", preference.serializeHelper.Version, num);
		preference.serializeHelper.Version = num;
		if (current != null)
		{
			SetToCache(current, preference, currentUser, context);
		}
	}

	private static ulong EnableBit(ulong mask, ulong bit)
	{
		return mask | bit;
	}

	private static ulong DisableBit(ulong mask, ulong bit)
	{
		return mask & ~bit;
	}

	private static bool IsBitEnabled(ulong mask, ulong bit)
	{
		return (mask & bit) != 0;
	}

	private static SearchServiceApplicationProxy GetSearchServiceApplicationProxy(SPSite site)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetSearchServiceApplicationProxy", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DataVerification.ThrowIfNull(site, "site");
			SPServiceContext context = SPServiceContext.GetContext(site);
			DataVerification.ThrowIfNull(context, "serviceContext");
			SearchServiceApplicationProxy searchServiceApplicationProxy = SearchServiceApplicationProxy.GetProxy(context) as SearchServiceApplicationProxy;
			DataVerification.ThrowIfNull(searchServiceApplicationProxy, "proxy");
			return searchServiceApplicationProxy;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static UserPreference GetFromCache(HttpContext ct, SPUser user, SPContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UserPreference.GetFromCache");
		try
		{
			DataVerification.ThrowIfNull(ct, "ct");
			string cacheKey = GetCacheKey(user, context);
			ULS.SendTraceTag(1701590835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetFromCache - Cache key is '{0}'.", cacheKey);
			if (string.IsNullOrEmpty(cacheKey))
			{
				return null;
			}
			if (ct.Items[cacheKey] is UserPreference result)
			{
				ULS.SendTraceTag(1701590836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetFromCache - Found a cache copy in current HttpContext.");
				return result;
			}
			HttpCookie httpCookie = ct.Request.Cookies[cacheKey];
			if (httpCookie != null)
			{
				ULS.SendTraceTag(1701590837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetFromCache - Found a cookie.");
				UserPreference userPreference = null;
				string text = SPHttpUtility.UrlKeyValueDecode(httpCookie.Value);
				if (!string.IsNullOrEmpty(text))
				{
					if (string.Compare(text, "0", StringComparison.Ordinal) == 0)
					{
						ULS.SendTraceTag(1701590838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetFromCache - Cookie is for user preference with default values.");
						userPreference = new UserPreference(new UserPreferenceSerializeHelper());
					}
					else
					{
						ULS.SendTraceTag(1701590839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetFromCache - Cookie is for an actual user preference object.");
						try
						{
							userPreference = new UserPreference(UserPreferenceSerializeHelper.Deserialize(text));
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1731294517u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UserPreference::GetFromCache - Deserialize cookie failed: {0}", ex);
							return null;
						}
					}
					ct.Items[cacheKey] = userPreference;
					return userPreference;
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SetToCache(HttpContext ct, UserPreference pref, SPUser user, SPContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UserPreference.SetToCache");
		try
		{
			DataVerification.ThrowIfNull(ct, "ct");
			DataVerification.ThrowIfNull(pref, "pref");
			string cacheKey = GetCacheKey(user, context);
			ULS.SendTraceTag(1701590840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetToCache - Cache key is '{0}'. Object version is '{1}'.", cacheKey, pref.serializeHelper.Version);
			if (!string.IsNullOrEmpty(cacheKey))
			{
				HttpCookie httpCookie = null;
				if (pref.serializeHelper.Version == -1)
				{
					ULS.SendTraceTag(1701590841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetToCache - Cookie is for user preference with default values.");
					httpCookie = new HttpCookie(cacheKey, "0");
				}
				else
				{
					ULS.SendTraceTag(1701590881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::SetToCache - Cookie is for an actual user preference object");
					httpCookie = new HttpCookie(cacheKey, SPHttpUtility.UrlKeyValueEncode(pref.serializeHelper.Serialize()));
				}
				httpCookie.Expires = DateTime.Now.AddDays(1.0);
				httpCookie.HttpOnly = true;
				ct.Response.Cookies.Set(httpCookie);
				ct.Request.Cookies.Set(httpCookie);
				ct.Items[cacheKey] = pref;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetCacheKey(SPUser user, SPContext context)
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current != (SPServiceContext)null)
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = SearchServiceApplicationProxy.GetProxy(current) as SearchServiceApplicationProxy;
			if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null && ((SPPersistedObject)searchServiceApplicationProxy).Id != Guid.Empty)
			{
				Guid tenantIdFromContext = GetTenantIdFromContext(context);
				if (user != null && !string.IsNullOrEmpty(((SPPrincipal)user).LoginName))
				{
					return tenantIdFromContext.ToString("N", CultureInfo.InvariantCulture) + ((SPPersistedObject)searchServiceApplicationProxy).Id.ToString("N", CultureInfo.InvariantCulture) + SPHttpUtility.UrlKeyValueEncode(((SPPrincipal)user).LoginName);
				}
				ULS.SendTraceTag(1731355185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetCacheKey - User log in name not avialable.");
			}
			else
			{
				ULS.SendTraceTag(1731355186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetCacheKey - Search Service Proxy not available.");
			}
		}
		else
		{
			ULS.SendTraceTag(1731355187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreference::GetCacheKey - Service Context is null.");
		}
		return null;
	}
}
