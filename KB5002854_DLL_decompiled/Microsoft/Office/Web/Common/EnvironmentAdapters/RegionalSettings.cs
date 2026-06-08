using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.Serialization;
using System.Web;
using System.Web.Hosting;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[DataContract]
[Serializable]
public class RegionalSettings
{
	private const int OfficeCustomCultureLcid = 3072;

	private const string UiParamName = "ui";

	private const string OmexUiParamName = "omkt";

	private const string DataParamName = "rs";

	private const string AdParamName = "ad";

	private const string c_cookieName = "DcLcid";

	private const string c_cookieUiKey = "ui";

	private const string c_cookieDataKey = "data";

	private const string c_cookiePseudoKey = "p";

	private const string c_cookiePseudoEnabled = "1";

	private const string c_cookiePseudoDisabled = "0";

	private const string _cultureForJaJpPseudo = "ES-PA";

	private const string _cultureForJaJpHashid = "ES-PR";

	private const string _cultureForArSaPseudo = "AR-QA";

	private static readonly object _langaugeDictionaryUpdateLock = new object();

	private static readonly ConcurrentDictionary<string, CultureInfo> _dataCultureDictionary = new ConcurrentDictionary<string, CultureInfo>(StringComparer.OrdinalIgnoreCase);

	private static Dictionary<string, CultureInfo> _languageDictionary;

	private CultureInfo _UICulture;

	private CultureInfo _AdCulture;

	private CultureInfo _DataCulture;

	[DataMember]
	private string _Pseudo;

	public static Dictionary<string, CultureInfo> LanguageDictionary
	{
		get
		{
			if (_languageDictionary == null)
			{
				lock (_langaugeDictionaryUpdateLock)
				{
					if (_languageDictionary == null)
					{
						_languageDictionary = CreateLanguageDictionary();
					}
				}
			}
			return _languageDictionary;
		}
	}

	public CultureInfo UICulture => _UICulture;

	[DataMember]
	private int UILcid
	{
		get
		{
			return UICulture.LCID;
		}
		set
		{
			_UICulture = CultureInfo.GetCultureInfo(value);
		}
	}

	public string UIQueryParameter => string.Concat(_UICulture, _Pseudo);

	public CultureInfo UICultureForResx
	{
		get
		{
			if (_Pseudo == null)
			{
				return _UICulture;
			}
			switch (UICulture.LCID)
			{
			case 1041:
				if (_Pseudo.Equals(".hashid", StringComparison.OrdinalIgnoreCase))
				{
					return CultureInfo.CreateSpecificCulture("ES-PR");
				}
				return CultureInfo.CreateSpecificCulture("ES-PA");
			case 1025:
				return CultureInfo.CreateSpecificCulture("AR-QA");
			default:
				return _UICulture;
			}
		}
	}

	public CultureInfo AdCulture => _AdCulture;

	[DataMember]
	private int AdLcid
	{
		get
		{
			return AdCulture.LCID;
		}
		set
		{
			_AdCulture = CultureInfo.GetCultureInfo(value);
		}
	}

	public CultureInfo DataCulture => _DataCulture;

	[DataMember]
	private int DataLcid
	{
		get
		{
			return DataCulture.LCID;
		}
		set
		{
			_DataCulture = CultureInfo.GetCultureInfo(value);
		}
	}

	public bool IsUIRtl => _UICulture.TextInfo.IsRightToLeft;

	public bool IsPseudo => _Pseudo != null;

	public string UIResourceSubDirectory
	{
		get
		{
			if (_Pseudo == null)
			{
				return _UICulture.LCID + "/";
			}
			return _UICulture.LCID + _Pseudo + "/";
		}
	}

	[DataMember]
	public int RequestedUILcid { get; private set; }

	public RegionalSettings(int UILcid, int DataLcid)
	{
		_UICulture = CultureInfo.GetCultureInfo(UILcid);
		RequestedUILcid = UILcid;
		_AdCulture = _UICulture;
		_DataCulture = CultureInfo.GetCultureInfo(DataLcid);
	}

	public RegionalSettings(string UICulture, string DataCulture)
	{
		_UICulture = CultureInfo.GetCultureInfo(UICulture);
		RequestedUILcid = _UICulture.LCID;
		_AdCulture = _UICulture;
		_DataCulture = CultureInfo.GetCultureInfo(DataCulture);
	}

	public RegionalSettings(HttpRequest pageRequest, CultureInfo fallbackCulture, bool skipLanguageDictionary = false)
		: this((pageRequest == null) ? null : new HttpRequestWrapper(pageRequest), fallbackCulture, skipLanguageDictionary)
	{
	}

	public RegionalSettings(HttpRequestBase pageRequest, CultureInfo fallbackCulture, bool skipLanguageDictionary = false)
	{
		if (pageRequest == null)
		{
			throw new ArgumentException("HttpRequest cannot be null.");
		}
		string text = pageRequest.QueryString["omkt"] ?? pageRequest.QueryString["ui"];
		string text2 = pageRequest.QueryString["ad"];
		string requestedLanguage = pageRequest.QueryString["rs"];
		if (string.IsNullOrEmpty(text))
		{
			HttpCookie httpCookie = pageRequest.Cookies["DcLcid"];
			if (httpCookie != null && int.TryParse(httpCookie["ui"], out var result) && int.TryParse(httpCookie["data"], out var result2))
			{
				if (PseudoEnabled() && httpCookie["p"] == "1")
				{
					_Pseudo = ".pseudo";
				}
				try
				{
					_UICulture = CultureInfo.GetCultureInfo(result);
				}
				catch (ArgumentException ex)
				{
					Log.TraceTag(4297039u, (LogCategory)395, Log.Level.Warning, "Error creating RegionalSettings from cookie. [requested ui = {0}, requested data = {1}, Exception = {2}, Fallback culture = {3}]", result, result2, ex.Message, fallbackCulture);
					_UICulture = fallbackCulture;
				}
				_AdCulture = _UICulture;
				try
				{
					_DataCulture = CultureInfo.GetCultureInfo(result2);
				}
				catch (ArgumentException ex2)
				{
					Log.TraceTag(4297040u, (LogCategory)395, Log.Level.Warning, "Creating Regional Settings from Cookie throw exceptions and culture will fall back to {3}. requested ui = {0}, requested data = {1}, Exception = {2}.", result, result2, ex2.Message, fallbackCulture);
					_DataCulture = fallbackCulture;
				}
				Log.TraceTag(4297041u, (LogCategory)395, Log.Level.Verbose, "Regional Settings created from Cookie with ui = {0} and data = {1}, requested ui = {2}, requested data = {3}.", _UICulture.IetfLanguageTag, _DataCulture.IetfLanguageTag, result, result2);
				return;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			CultureInfo cultureFromOmexCookie = GetCultureFromOmexCookie(pageRequest, skipLanguageDictionary);
			if (cultureFromOmexCookie != null)
			{
				_UICulture = (_DataCulture = (_AdCulture = cultureFromOmexCookie));
				return;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			CultureInfo firstValidUserLanguage = GetFirstValidUserLanguage(pageRequest, allowUnsupportedUserLanguages: false);
			if (firstValidUserLanguage != null)
			{
				text = firstValidUserLanguage.IetfLanguageTag;
			}
		}
		text = ((!string.IsNullOrEmpty(text)) ? text.ToLowerInvariant() : "en-us");
		AdjustLanguageForPseudo(ref text, ref _Pseudo);
		CultureInfo cultureInfo;
		try
		{
			cultureInfo = CultureInfo.GetCultureInfo(text);
			RequestedUILcid = cultureInfo.LCID;
			Log.TraceTag(4297042u, (LogCategory)395, Log.Level.Verbose, "User culture (before fallback) identified as {0} ({1})", text, RequestedUILcid);
		}
		catch (ArgumentException)
		{
			Log.TraceTag(4297043u, (LogCategory)395, Log.Level.Info, "Could not load CultureInfo for UI parameter value '{0}', using \"[Custom Culture]\" value, and culture will fall back to {1}", text, fallbackCulture);
			cultureInfo = fallbackCulture;
			RequestedUILcid = 3072;
		}
		if (skipLanguageDictionary)
		{
			_UICulture = cultureInfo;
		}
		else
		{
			_UICulture = GetUICultureFromLanguage(text);
		}
		text2 = ((!string.IsNullOrEmpty(text2)) ? text2.ToLowerInvariant() : text);
		AdjustLanguageForPseudo(ref text2, ref _Pseudo);
		try
		{
			_AdCulture = CultureInfo.GetCultureInfo(text2);
		}
		catch (ArgumentException)
		{
			_AdCulture = CultureInfo.InvariantCulture;
		}
		if (skipLanguageDictionary)
		{
			if (string.IsNullOrEmpty(requestedLanguage))
			{
				_DataCulture = _UICulture;
			}
			else
			{
				requestedLanguage = requestedLanguage.ToLowerInvariant();
				AdjustLanguageForPseudo(ref requestedLanguage, ref _Pseudo);
				try
				{
					_DataCulture = CultureInfo.GetCultureInfo(requestedLanguage);
				}
				catch (ArgumentException)
				{
					_DataCulture = _UICulture;
				}
			}
		}
		else
		{
			_DataCulture = GetDataCultureFromLanguage(requestedLanguage, _UICulture);
		}
		Log.TraceTag(4297044u, (LogCategory)395, Log.Level.Verbose, "Regional Settings created with ui = {0} and data = {1}, requested ui = {2}, requested data = {3}.", _UICulture.IetfLanguageTag, _DataCulture.IetfLanguageTag, text, requestedLanguage);
	}

	private static CultureInfo GetDataCultureFromLanguage(string dataLanguage, CultureInfo fallbackCulture)
	{
		CultureInfo value;
		if (string.IsNullOrEmpty(dataLanguage))
		{
			value = fallbackCulture;
		}
		else if (!_dataCultureDictionary.TryGetValue(dataLanguage, out value))
		{
			try
			{
				value = CultureInfo.CreateSpecificCulture(dataLanguage);
				_dataCultureDictionary.TryAdd(dataLanguage, value);
			}
			catch (ArgumentException)
			{
				value = fallbackCulture;
			}
		}
		return value;
	}

	private static CultureInfo GetCultureFromOmexCookie(HttpRequestBase pageRequest, bool skipLanguageDictionary)
	{
		HttpCookie httpCookie = pageRequest.Cookies["omkt"];
		CultureInfo cultureInfo = null;
		if (httpCookie != null)
		{
			try
			{
				cultureInfo = ((!skipLanguageDictionary) ? GetUICultureFromLanguage(httpCookie.Value, fallBackToEnUs: false) : CultureInfo.GetCultureInfo(httpCookie.Value));
				if (cultureInfo != null)
				{
					Log.TraceTag(5017883u, (LogCategory)395, Log.Level.Verbose, "Regional Settings created from OMEX Cookie with language = {0}", cultureInfo.IetfLanguageTag);
					return cultureInfo;
				}
			}
			catch (ArgumentException ex)
			{
				Log.TraceTag(5017884u, (LogCategory)395, Log.Level.Warning, "Error creating RegionalSettings from OMEX cookie. [cookie value = {0}, Exception = {1}]", httpCookie.Value, ex.Message);
			}
		}
		return null;
	}

	public HttpCookie SaveToCookie()
	{
		HttpCookie httpCookie = new HttpCookie("DcLcid");
		httpCookie.Values["ui"] = Convert.ToString(UICulture.LCID, NumberFormatInfo.InvariantInfo);
		httpCookie.Values["data"] = Convert.ToString(DataCulture.LCID, NumberFormatInfo.InvariantInfo);
		if (PseudoEnabled())
		{
			httpCookie.Values["p"] = ((_Pseudo == null) ? "0" : "1");
		}
		httpCookie.HttpOnly = true;
		httpCookie.Secure = HttpHelper.IsRequestSsl(HttpContext.Current.Request);
		return httpCookie;
	}

	public static RegionalSettings RegionalSettingsFromUserLanguage(HttpRequest request, bool respectUserLanguage = false)
	{
		if (!string.IsNullOrEmpty(request.QueryString["ui"]) || !string.IsNullOrEmpty(request.QueryString["omkt"]))
		{
			return new RegionalSettings(request, CultureInfo.GetCultureInfo("en-us"));
		}
		CultureInfo cultureInfo = GetFirstValidUserLanguage(new HttpRequestWrapper(request), respectUserLanguage);
		if (cultureInfo == null)
		{
			Log.TraceTag(4297045u, (LogCategory)395, Log.Level.Verbose, "Unable to determine UI culture from HttpRequest.UserLanguages.  Defaulting to en-us.");
			cultureInfo = CultureInfo.GetCultureInfo("en-us");
		}
		CultureInfo dataCultureFromLanguage = GetDataCultureFromLanguage(request.QueryString["rs"], cultureInfo);
		return new RegionalSettings(cultureInfo.LCID, dataCultureFromLanguage.LCID);
	}

	public static CultureInfo GetUICultureFromLanguage(string uiCulture)
	{
		return GetUICultureFromLanguage(uiCulture, fallBackToEnUs: true);
	}

	public static CultureInfo GetUICultureFromLanguage(string uiCulture, bool fallBackToEnUs)
	{
		return GetUiCultureFromLanguageInternal(uiCulture, fallBackToEnUs, LanguageDictionary);
	}

	private static CultureInfo GetUiCultureFromLanguageInternal(string uiCulture, bool fallBackToEnUs, Dictionary<string, CultureInfo> languageDictionary)
	{
		if (languageDictionary.TryGetValue(uiCulture, out var value))
		{
			return value;
		}
		int num = uiCulture.LastIndexOf('-');
		if (num != -1 && languageDictionary.TryGetValue(uiCulture.Substring(0, num), out value))
		{
			return value;
		}
		int num2 = uiCulture.IndexOf('-');
		if (num2 != -1 && num2 != num && languageDictionary.TryGetValue(uiCulture.Substring(0, num2), out value))
		{
			return value;
		}
		if (fallBackToEnUs)
		{
			return languageDictionary["en-us"];
		}
		return null;
	}

	private static CultureInfo GetFirstValidUserLanguage(HttpRequestBase request, bool allowUnsupportedUserLanguages)
	{
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		if (request.UserLanguages != null)
		{
			for (int i = 0; i < request.UserLanguages.Length; i = checked(i + 1))
			{
				if (cultureInfo != null)
				{
					break;
				}
				string text = request.UserLanguages[i];
				int num = text.IndexOf(';');
				if (num > -1)
				{
					text = text.Substring(0, num);
				}
				cultureInfo = GetUICultureFromLanguage(text, fallBackToEnUs: false);
				if (allowUnsupportedUserLanguages && cultureInfo2 == null)
				{
					try
					{
						cultureInfo2 = CultureInfo.GetCultureInfo(text);
					}
					catch
					{
					}
				}
			}
		}
		if (cultureInfo == null && cultureInfo2 != null && allowUnsupportedUserLanguages)
		{
			cultureInfo = cultureInfo2;
		}
		return cultureInfo;
	}

	public static string GetUIQueryParameterFromRequestedLanguage(string requestedLanguage)
	{
		string pseudo = string.Empty;
		requestedLanguage = (string.IsNullOrEmpty(requestedLanguage) ? string.Empty : requestedLanguage.ToLowerInvariant());
		AdjustLanguageForPseudo(ref requestedLanguage, ref pseudo);
		CultureInfo uICultureFromLanguage = GetUICultureFromLanguage(requestedLanguage, fallBackToEnUs: false);
		if (uICultureFromLanguage == null)
		{
			return null;
		}
		return string.Concat(uICultureFromLanguage, pseudo);
	}

	private static string GetLanguageSettingFromOverride(string overrideName, string currentSettingValue)
	{
		string clusterSpecificValue = Config.GetClusterSpecificValue(overrideName, "");
		if (!string.IsNullOrEmpty(clusterSpecificValue))
		{
			Log.TraceTag(23438098u, (LogCategory)395, Log.Level.Info, "LanguageSettingFromOverride: {0}; cluster specific value", clusterSpecificValue);
			return clusterSpecificValue;
		}
		Log.TraceTag(23438099u, (LogCategory)395, Log.Level.Info, "LanguageSettingFromOverride: {0}; couldn't find cluster specific value", currentSettingValue);
		return currentSettingValue;
	}

	private static Dictionary<string, CultureInfo> CreateLanguageDictionary()
	{
		Dictionary<string, CultureInfo> dictionary = new Dictionary<string, CultureInfo>(StringComparer.OrdinalIgnoreCase);
		CreateDirectCultureMapping(dictionary, "en-us");
		string languageSettingFromOverride = GetLanguageSettingFromOverride("EnabledLanguagesInProductionOverride", "EnabledLanguagesInProduction");
		if (Config.TryGetValue<List<string>>(languageSettingFromOverride, out var value))
		{
			foreach (string item in value)
			{
				CreateDirectCultureMapping(dictionary, item);
			}
		}
		if (!Config.IsProductionEnvironment())
		{
			string languageSettingFromOverride2 = GetLanguageSettingFromOverride("EnabledLanguagesInTestEnvironmentOnlyOverride", "EnabledLanguagesInTestEnvironmentOnly");
			if (Config.TryGetValue<List<string>>(languageSettingFromOverride2, out value))
			{
				foreach (string item2 in value)
				{
					CreateDirectCultureMapping(dictionary, item2);
				}
			}
		}
		string languageSettingFromOverride3 = GetLanguageSettingFromOverride("LanguageMappingsInProductionOverride", "LanguageMappingsInProduction");
		if (Config.TryGetValue<Dictionary<string, string>>(languageSettingFromOverride3, out var value2))
		{
			foreach (string key in value2.Keys)
			{
				CreateFallbackCultureMapping(dictionary, key, value2[key]);
			}
		}
		if (!Config.IsProductionEnvironment())
		{
			string languageSettingFromOverride4 = GetLanguageSettingFromOverride("LanguageMappingsInTestEnvironmentOnlyOverride", "LanguageMappingsInTestEnvironmentOnly");
			if (Config.TryGetValue<Dictionary<string, string>>(languageSettingFromOverride4, out value2))
			{
				foreach (string key2 in value2.Keys)
				{
					CreateFallbackCultureMapping(dictionary, key2, value2[key2]);
				}
			}
		}
		return dictionary;
	}

	private static void CreateDirectCultureMapping(IDictionary<string, CultureInfo> languageDictionary, string culture)
	{
		languageDictionary[culture] = CultureInfo.CreateSpecificCulture(culture);
	}

	private static void CreateFallbackCultureMapping(IDictionary<string, CultureInfo> languageDictionary, string culture, string cultureOverride)
	{
		if (!languageDictionary.ContainsKey(culture))
		{
			if (languageDictionary.ContainsKey(cultureOverride))
			{
				languageDictionary[culture] = languageDictionary[cultureOverride];
			}
			else
			{
				languageDictionary[culture] = languageDictionary["en-us"];
			}
		}
	}

	public static string GetLocalizedString(ResourceManager resourceManager, string name, CultureInfo culture, string relativePathToResources)
	{
		string text = DetermineLocalizedDirForPseudo(culture);
		if (text != null)
		{
			ResourceSet pseudoResourceSet = GetPseudoResourceSet(resourceManager, text, relativePathToResources);
			if (pseudoResourceSet != null)
			{
				return pseudoResourceSet.GetString(name);
			}
		}
		return resourceManager.GetString(name, culture);
	}

	public static ResourceSet GetLocalizedResourceSet(ResourceManager resourceManager, CultureInfo culture, string relativePathToResources)
	{
		string text = DetermineLocalizedDirForPseudo(culture);
		if (text != null)
		{
			return GetPseudoResourceSet(resourceManager, text, relativePathToResources);
		}
		return resourceManager.GetResourceSet(culture, createIfNotExists: true, tryParents: true);
	}

	private static void AdjustLanguageForPseudo(ref string requestedLanguage, ref string pseudo)
	{
		checked
		{
			if (PseudoEnabled())
			{
				if (requestedLanguage.EndsWith(".pseudo", StringComparison.OrdinalIgnoreCase))
				{
					pseudo = ".pseudo";
					requestedLanguage = requestedLanguage.Remove(requestedLanguage.Length - ".pseudo".Length);
				}
				else if (requestedLanguage.EndsWith(".hashid", StringComparison.OrdinalIgnoreCase))
				{
					pseudo = ".hashid";
					requestedLanguage = requestedLanguage.Remove(requestedLanguage.Length - ".hashid".Length);
				}
			}
		}
	}

	private static string DetermineLocalizedDirForPseudo(CultureInfo culture)
	{
		string result = null;
		if (PseudoEnabled())
		{
			switch (culture.ToString().ToUpperInvariant())
			{
			case "ES-PA":
				result = "ja-jp.pseudo";
				break;
			case "ES-PR":
				result = "ja-jp.hashid";
				break;
			case "AR-QA":
				result = "ar-sa.pseudo";
				break;
			}
		}
		return result;
	}

	private static ResourceSet GetPseudoResourceSet(ResourceManager resourceManager, string localizedDir, string relativePathToResources)
	{
		string applicationPhysicalPath = HostingEnvironment.ApplicationPhysicalPath;
		applicationPhysicalPath = Path.Combine(applicationPhysicalPath, relativePathToResources);
		applicationPhysicalPath = Path.Combine(applicationPhysicalPath, localizedDir);
		applicationPhysicalPath = Path.Combine(applicationPhysicalPath, resourceManager.BaseName + ".resources.dll");
		Assembly assembly = Assembly.LoadFile(applicationPhysicalPath);
		if (assembly != null)
		{
			string[] manifestResourceNames = assembly.GetManifestResourceNames();
			if (manifestResourceNames.Length > 0 && !string.IsNullOrEmpty(manifestResourceNames[0]))
			{
				Stream manifestResourceStream = assembly.GetManifestResourceStream(manifestResourceNames[0]);
				if (manifestResourceStream != null)
				{
					return new ResourceSet(manifestResourceStream);
				}
			}
		}
		return null;
	}

	private static bool PseudoEnabled()
	{
		if (Config.IsProductionEnvironment())
		{
			return false;
		}
		return Config.GetValue("GlobalizationSupportpseudoSxS", defaultValue: false);
	}
}
