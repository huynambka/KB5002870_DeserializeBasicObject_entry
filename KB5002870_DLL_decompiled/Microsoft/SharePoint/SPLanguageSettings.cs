using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPLanguageSettings
{
	private delegate bool TryParseLanguageTagDelegate(string cultureTag, out SPLanguage language);

	private const short s_ClientLanguage = 1000;

	private const short s_ClientLanguageOverride = 1001;

	internal const string s_langFollowDisplayLanguages = "ui-ui";

	private static object s_syncRoot = new object();

	private static TryParseLanguageTagDelegate[] s_languageParserDelegates = new TryParseLanguageTagDelegate[2] { TryParseLanguageTag, TryParseLanguageTagBestEffort };

	private bool m_bIsDirty;

	private static Dictionary<string, SPLanguage> s_languageTagToLCIDMappings;

	private static SPFallbackCollection<uint> s_languageFallbackCollection;

	private static SPFallback<uint> s_languageFallback;

	private Dictionary<short, SPLanguageCollection> m_languagePreferences = new Dictionary<short, SPLanguageCollection>();

	private static SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>> s_installedLanguageCache = new SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>>();

	private static SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>> s_languageCache = new SPVolatileCache<int, SPVolatileCache<uint, SPLanguageCollection>>();

	private SPLanguageCollection m_preferredDisplayLanguages;

	private SPLanguageCollection m_preferredContentLanguages;

	private SPLanguageCollection m_preferredSearchLanguages;

	internal SPLanguageCollection this[SPLanguagePreferenceType type]
	{
		get
		{
			if (!m_languagePreferences.ContainsKey((short)type) || m_languagePreferences[(short)type] == null)
			{
				return new SPLanguageCollection(new SPLanguage[0]);
			}
			return m_languagePreferences[(short)type];
		}
		set
		{
			m_languagePreferences[(short)type] = value;
			m_preferredDisplayLanguages = null;
			m_preferredContentLanguages = null;
			m_preferredSearchLanguages = null;
			m_bIsDirty = true;
		}
	}

	internal bool IsDirty
	{
		get
		{
			return m_bIsDirty;
		}
		set
		{
			m_bIsDirty = value;
		}
	}

	internal SPLanguageCollection MUILanguages
	{
		get
		{
			return this[SPLanguagePreferenceType.MUILanguages];
		}
		set
		{
			this[SPLanguagePreferenceType.MUILanguages] = value;
		}
	}

	internal SPLanguageCollection ContentLanguages
	{
		get
		{
			return this[SPLanguagePreferenceType.ContentLanguages];
		}
		set
		{
			this[SPLanguagePreferenceType.ContentLanguages] = value;
		}
	}

	internal static SPFallback<uint> GlobalLanguageFallback
	{
		get
		{
			if (s_languageFallback == null)
			{
				lock (s_syncRoot)
				{
					if (s_languageFallback == null && s_languageFallbackCollection == null)
					{
						using SPRequestAny sPRequestAny = SPFarm.RequestAny;
						s_languageFallbackCollection = new SPFallbackCollection<uint>();
						uint[] array = (uint[])sPRequestAny.Request.GetSupportedLanguages();
						uint[] array2 = array;
						foreach (uint num in array2)
						{
							sPRequestAny.Request.GetFallbackLanguage(num, out var lcidFallback);
							if (lcidFallback != 0)
							{
								s_languageFallbackCollection.AddFallback(num, lcidFallback);
							}
						}
					}
					s_languageFallback = new SPFallback<uint>(s_languageFallbackCollection);
				}
			}
			return s_languageFallback;
		}
	}

	public SPLanguageCollection ClientLanguages
	{
		get
		{
			if (m_languagePreferences.TryGetValue(1000, out var value))
			{
				return value;
			}
			return new SPLanguageCollection(new SPLanguage[0]);
		}
		internal set
		{
			m_languagePreferences[1000] = value;
		}
	}

	public SPLanguageCollection ClientLanguagesOverride
	{
		get
		{
			if (m_languagePreferences.TryGetValue(1001, out var value))
			{
				return value;
			}
			return new SPLanguageCollection(new SPLanguage[0]);
		}
		internal set
		{
			m_languagePreferences[1001] = value;
		}
	}

	public SPLanguageCollection PreferredDisplayLanguages
	{
		get
		{
			if (m_preferredDisplayLanguages != null)
			{
				return m_preferredDisplayLanguages;
			}
			m_preferredDisplayLanguages = GetPreferredDisplayLanguages(ClientLanguagesOverride, MUILanguages, ClientLanguages);
			return m_preferredDisplayLanguages;
		}
	}

	public SPLanguageCollection PreferredDisplayLanguagesNoClient
	{
		get
		{
			if (m_preferredDisplayLanguages != null)
			{
				return m_preferredDisplayLanguages;
			}
			m_preferredDisplayLanguages = GetPreferredDisplayLanguages(ClientLanguagesOverride, MUILanguages, ClientLanguages, useClientLangs: false);
			return m_preferredDisplayLanguages;
		}
	}

	public SPLanguageCollection PreferredContentLanguages
	{
		get
		{
			if (m_preferredContentLanguages != null)
			{
				return m_preferredContentLanguages;
			}
			HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
			foreach (SPLanguage contentLanguage in ContentLanguages)
			{
				if (!hashSet.Contains(contentLanguage))
				{
					hashSet.Add(contentLanguage);
				}
			}
			m_preferredContentLanguages = new SPLanguageCollection(hashSet.ToArray());
			return m_preferredContentLanguages;
		}
	}

	public SPLanguageCollection PreferredSearchLanguages
	{
		get
		{
			if (m_preferredSearchLanguages != null)
			{
				return m_preferredSearchLanguages;
			}
			HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
			if (ContentLanguages != null)
			{
				foreach (SPLanguage contentLanguage in ContentLanguages)
				{
					if (contentLanguage.LanguageTag.Equals("ui-ui", StringComparison.OrdinalIgnoreCase))
					{
						if (this[SPLanguagePreferenceType.MUILanguages] == null)
						{
							continue;
						}
						foreach (SPLanguage item4 in this[SPLanguagePreferenceType.MUILanguages])
						{
							if (!hashSet.Contains(item4))
							{
								hashSet.Add(item4);
							}
						}
					}
					else if (!hashSet.Contains(contentLanguage))
					{
						hashSet.Add(contentLanguage);
					}
				}
			}
			if (hashSet.Count == 0)
			{
				if (MUILanguages != null)
				{
					foreach (SPLanguage mUILanguage in MUILanguages)
					{
						if (!hashSet.Contains(mUILanguage))
						{
							hashSet.Add(mUILanguage);
						}
					}
				}
				if (ClientLanguages != null)
				{
					foreach (SPLanguage clientLanguage in ClientLanguages)
					{
						if (!hashSet.Contains(clientLanguage))
						{
							hashSet.Add(clientLanguage);
						}
					}
				}
			}
			if (hashSet.Count == 0 && HttpContext.Current != null)
			{
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				if (web != null)
				{
					int language = (int)web.Language;
					foreach (SPLanguage globalInstalledLanguage in GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
					{
						if (globalInstalledLanguage.LCID == language)
						{
							hashSet.Add(globalInstalledLanguage);
							break;
						}
					}
				}
			}
			m_preferredSearchLanguages = new SPLanguageCollection(hashSet.ToArray());
			return m_preferredSearchLanguages;
		}
	}

	internal SPLanguageSettings()
	{
	}

	internal SPLanguageSettings(string[] arrLanguagePreferences)
	{
		if (arrLanguagePreferences == null)
		{
			return;
		}
		foreach (SPLanguagePreferenceType value in Enum.GetValues(typeof(SPLanguagePreferenceType)))
		{
			m_languagePreferences[(short)value] = SPUtility.CreateLanguageCollectionFromBcp47String(arrLanguagePreferences[(int)value]);
		}
	}

	internal SPLanguageSettings(SPLanguageSettings languageSettings)
	{
		if (languageSettings == null)
		{
			throw new ArgumentNullException("languageSettings");
		}
		foreach (SPLanguagePreferenceType value in Enum.GetValues(typeof(SPLanguagePreferenceType)))
		{
			this[value] = languageSettings[value];
		}
		ClientLanguages = languageSettings.ClientLanguages;
		ClientLanguagesOverride = languageSettings.ClientLanguagesOverride;
	}

	internal static SPLanguageCollection GetPreferredDisplayLanguages(SPLanguageCollection clientLanguagesOverride, SPLanguageCollection userMUILanguages, SPLanguageCollection clientLanguages, bool useClientLangs = true)
	{
		HashSet<SPLanguage> hashSet = new HashSet<SPLanguage>();
		if (SPUtility.ContextCompatibilityLevel < 15 && clientLanguagesOverride != null)
		{
			foreach (SPLanguage item4 in clientLanguagesOverride)
			{
				if (!hashSet.Contains(item4))
				{
					hashSet.Add(item4);
				}
			}
		}
		if (userMUILanguages != null)
		{
			foreach (SPLanguage userMUILanguage in userMUILanguages)
			{
				if (!hashSet.Contains(userMUILanguage))
				{
					hashSet.Add(userMUILanguage);
				}
			}
		}
		if (useClientLangs && clientLanguages != null)
		{
			foreach (SPLanguage clientLanguage in clientLanguages)
			{
				if (!hashSet.Contains(clientLanguage))
				{
					hashSet.Add(clientLanguage);
				}
			}
		}
		return new SPLanguageCollection(hashSet.ToArray());
	}

	internal static bool TryDetermineLanguage(uint[] supportedLcids, uint[] desiredLcids, LanguageDecisionOptions options, out uint bestMatchedLcid)
	{
		if (GlobalLanguageFallback.TryDetermineBestMatch(supportedLcids, desiredLcids, delegate(uint supported, uint desired)
		{
			using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
			{
				sPRequestAny.Request.GetLanguageGroupTag(supported, out var pbstrLanguageGroup);
				sPRequestAny.Request.GetLanguageGroupTag(desired, out var pbstrLanguageGroup2);
				if (!string.IsNullOrEmpty(pbstrLanguageGroup) && pbstrLanguageGroup.Equals(pbstrLanguageGroup2, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}, options, out bestMatchedLcid))
		{
			return true;
		}
		bestMatchedLcid = 0u;
		return false;
	}

	internal static bool TryParseLanguageTag(string languageTag, out SPLanguage language)
	{
		bool result = false;
		language = null;
		if (s_languageTagToLCIDMappings == null)
		{
			lock (s_syncRoot)
			{
				if (s_languageTagToLCIDMappings == null)
				{
					s_languageTagToLCIDMappings = new Dictionary<string, SPLanguage>();
					using SPRequestAny sPRequestAny = SPFarm.RequestAny;
					uint[] array = (uint[])sPRequestAny.Request.GetSupportedLanguages();
					uint[] array2 = array;
					foreach (uint lcid in array2)
					{
						string pbstrLanguageTag = null;
						sPRequestAny.Request.GetLanguageTag(lcid, out pbstrLanguageTag);
						s_languageTagToLCIDMappings.Add(pbstrLanguageTag.ToUpperInvariant(), new SPLanguage((int)lcid, string.Empty, pbstrLanguageTag));
					}
				}
			}
		}
		if (s_languageTagToLCIDMappings.ContainsKey(languageTag.ToUpperInvariant()))
		{
			language = s_languageTagToLCIDMappings[languageTag.ToUpperInvariant()];
			result = true;
		}
		return result;
	}

	internal static bool TryParseLanguageTagBestEffort(string languageTag, out SPLanguage language)
	{
		string text = languageTag;
		bool result = false;
		language = null;
		while (!string.IsNullOrEmpty(text) && !(result = TryParseLanguageTag(text, out language)))
		{
			int num = text.LastIndexOf('-');
			text = ((num <= 0) ? null : text.Substring(0, num));
		}
		return result;
	}

	internal static bool TryGetLanguageGroup(string cultureTag, out string languageGroup)
	{
		bool result = false;
		languageGroup = null;
		if (TryParseLanguageTag(cultureTag, out var language))
		{
			using SPRequestAny sPRequestAny = SPFarm.RequestAny;
			sPRequestAny.Request.GetLanguageGroupTag((uint)language.LCID, out languageGroup);
			if (!string.IsNullOrEmpty(languageGroup))
			{
				result = true;
			}
		}
		return result;
	}

	public static bool TryDetermineLanguage(string[] supportedLanguages, string[] desiredLanguages, out string language)
	{
		return TryDetermineLanguage(supportedLanguages, desiredLanguages, LanguageDecisionOptions.None, out language);
	}

	public static bool TryDetermineLanguage(string[] supportedLanguages, string[] desiredLanguages, LanguageDecisionOptions options, out string language)
	{
		bool result = false;
		language = null;
		if (supportedLanguages == null)
		{
			throw new ArgumentNullException("supportedLanguages");
		}
		if (desiredLanguages == null)
		{
			throw new ArgumentNullException("desiredLanguages");
		}
		List<uint> list = new List<uint>();
		SPLanguage language2;
		foreach (string languageTag in supportedLanguages)
		{
			if (TryParseLanguageTag(languageTag, out language2))
			{
				list.Add((uint)language2.LCID);
			}
		}
		if (list.Count > 0)
		{
			List<uint> list2 = new List<uint>();
			TryParseLanguageTagDelegate[] array = s_languageParserDelegates;
			foreach (TryParseLanguageTagDelegate tryParseLanguageTagDelegate in array)
			{
				list2.Clear();
				foreach (string text in desiredLanguages)
				{
					string pbstrLanguageTagOut;
					using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
					{
						sPRequestAny.Request.GetNLSLanguageTag(text, out pbstrLanguageTagOut);
					}
					if (string.IsNullOrEmpty(pbstrLanguageTagOut))
					{
						pbstrLanguageTagOut = text;
					}
					if (tryParseLanguageTagDelegate(pbstrLanguageTagOut, out language2))
					{
						list2.Add((uint)language2.LCID);
					}
				}
				if (list2.Count == 0 || !TryDetermineLanguage(list.ToArray(), list2.ToArray(), options, out var bestMatchedLcid))
				{
					continue;
				}
				using SPRequestAny sPRequestAny2 = SPFarm.RequestAny;
				sPRequestAny2.Request.GetLanguageTag(bestMatchedLcid, out language);
				if (!string.IsNullOrEmpty(language))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static SPLanguageCollection GetLanguages(SPRequest req, string url, int compatibilityLevel, uint lcid)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new ArgumentOutOfRangeException("compatibilityLevel");
		}
		SPLanguageCollection sPLanguageCollection = null;
		SPVolatileCache<uint, SPLanguageCollection> sPVolatileCache = s_languageCache[compatibilityLevel];
		if (sPVolatileCache == null)
		{
			s_languageCache[compatibilityLevel] = new SPVolatileCache<uint, SPLanguageCollection>();
			sPVolatileCache = s_languageCache[compatibilityLevel];
		}
		sPLanguageCollection = sPVolatileCache[lcid];
		if (sPLanguageCollection == null)
		{
			try
			{
				sPLanguageCollection = new SPLanguageCollection((object[,])req.ListRegionalOptions(2u, 0u, compatibilityLevel, url));
			}
			catch (SPException)
			{
				ULS.SendTraceTag(1683712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Languages for compatibility level {0} could not be found", compatibilityLevel);
				sPLanguageCollection = new SPLanguageCollection(new SPLanguage[0]);
			}
			sPVolatileCache[lcid] = sPLanguageCollection;
		}
		return sPLanguageCollection;
	}

	internal static SPLanguageCollection GetInstalledLanguages(SPRequest req, string url, int compatibilityLevel, uint lcid)
	{
		if (!SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new ArgumentOutOfRangeException("compatibilityLevel");
		}
		SPLanguageCollection sPLanguageCollection = null;
		SPVolatileCache<uint, SPLanguageCollection> sPVolatileCache = s_installedLanguageCache[compatibilityLevel];
		if (sPVolatileCache == null)
		{
			s_installedLanguageCache[compatibilityLevel] = new SPVolatileCache<uint, SPLanguageCollection>();
			sPVolatileCache = s_installedLanguageCache[compatibilityLevel];
		}
		sPLanguageCollection = sPVolatileCache[lcid];
		if (sPLanguageCollection == null)
		{
			try
			{
				sPLanguageCollection = new SPLanguageCollection((object[,])req.ListRegionalOptions(2u, 2u, compatibilityLevel, url));
			}
			catch (SPException)
			{
				ULS.SendTraceTag(1070411u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Installed languages for compatibility level {0} could not be found", compatibilityLevel);
				sPLanguageCollection = new SPLanguageCollection(new SPLanguage[0]);
			}
			sPVolatileCache[lcid] = sPLanguageCollection;
		}
		return sPLanguageCollection;
	}

	public static SPLanguageCollection GetGlobalInstalledLanguages(int compatibilityLevel)
	{
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		return GetInstalledLanguages(sPRequestAny.Request, null, compatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);
	}

	public static SPLanguageCollection GetGlobalLanguages(int compatibilityLevel)
	{
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		return GetLanguages(sPRequestAny.Request, null, compatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);
	}
}
