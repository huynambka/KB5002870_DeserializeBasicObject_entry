using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal static class LanguageUtility
{
	private static Dictionary<string, string> FallbackLanguageToDisplayLanguage = new Dictionary<string, string>
	{
		{ "az-latn-az", "en-us" },
		{ "bg-bg", "en-us" },
		{ "bs-latn-ba", "en-us" },
		{ "cy-gb", "en-us" },
		{ "et-ee", "en-us" },
		{ "ga-ie", "en-us" },
		{ "hi-in", "en-us" },
		{ "hr-hr", "en-us" },
		{ "id-id", "en-us" },
		{ "kk-kz", "en-us" },
		{ "lt-lt", "en-us" },
		{ "lv-lv", "en-us" },
		{ "mk-mk", "en-us" },
		{ "ms-my", "en-us" },
		{ "prs-af", "en-us" },
		{ "sr-cyrl-cs", "en-us" },
		{ "sr-cyrl-rs", "en-us" },
		{ "sr-latn-cs", "en-us" },
		{ "sr-latn-rs", "en-us" },
		{ "th-th", "en-us" },
		{ "vi-vn", "en-us" },
		{ "ca-es", "es-es" },
		{ "eu-es", "es-es" },
		{ "gl-es", "es-es" }
	};

	private static Dictionary<int, string> SupportedLanguageNameTokens = new Dictionary<int, string>
	{
		{ 1025, "PSLS_LNGNM_Arabic" },
		{ 1029, "PSLS_LNGNM_Czech" },
		{ 1030, "PSLS_LNGNM_Danish" },
		{ 1031, "PSLS_LNGNM_German" },
		{ 1032, "PSLS_LNGNM_Greek" },
		{ 1033, "PSLS_LNGNM_English" },
		{ 3082, "PSLS_LNGNM_Spanish" },
		{ 1035, "PSLS_LNGNM_Finnish" },
		{ 1036, "PSLS_LNGNM_French" },
		{ 1037, "PSLS_LNGNM_Hebrew" },
		{ 1038, "PSLS_LNGNM_Hungarian" },
		{ 1040, "PSLS_LNGNM_Italian" },
		{ 1041, "PSLS_LNGNM_Japanese" },
		{ 1042, "PSLS_LNGNM_Korean" },
		{ 1044, "PSLS_LNGNM_Norwegian" },
		{ 1043, "PSLS_LNGNM_Dutch" },
		{ 1045, "PSLS_LNGNM_Polish" },
		{ 1046, "PSLS_LNGNM_PortugueseBrazil" },
		{ 2070, "PSLS_LNGNM_PortugueseIberian" },
		{ 1048, "PSLS_LNGNM_Romanian" },
		{ 1049, "PSLS_LNGNM_Russian" },
		{ 1051, "PSLS_LNGNM_Slovak" },
		{ 1053, "PSLS_LNGNM_Swedish" },
		{ 1055, "PSLS_LNGNM_Turkish" },
		{ 1058, "PSLS_LNGNM_Ukrainian" },
		{ 1060, "PSLS_LNGNM_Slovenian" },
		{ 2052, "PSLS_LNGNM_ChineseSimplified" },
		{ 1028, "PSLS_LNGNM_ChineseTraditional" }
	};

	private static Dictionary<int, int> AllowedLcidToDisplayLcid = SupportedLanguageNameTokens.ToDictionary((KeyValuePair<int, string> pair) => pair.Key, (KeyValuePair<int, string> pair) => pair.Key).AppendDictionary(FallbackLanguageToDisplayLanguage.ToDictionary((KeyValuePair<string, string> pair) => CultureInfo.GetCultureInfo(pair.Key).LCID, (KeyValuePair<string, string> pair) => CultureInfo.GetCultureInfo(pair.Value).LCID)) as Dictionary<int, int>;

	internal static int GetDisplayLcid(int lcid)
	{
		if (AllowedLcidToDisplayLcid.TryGetValue(lcid, out var value))
		{
			return value;
		}
		return -1;
	}

	internal static int GetInternalLcid(int displayLcid, IPJContext context)
	{
		int[] installedLanguages = GetInstalledLanguages(context);
		if (installedLanguages.Contains(displayLcid))
		{
			return displayLcid;
		}
		Array.Sort(installedLanguages);
		int[] array = installedLanguages;
		foreach (int num in array)
		{
			if (GetDisplayLcid(num) == displayLcid)
			{
				return num;
			}
		}
		return displayLcid;
	}

	internal static string GetLanguageNameToken(int lcid)
	{
		SupportedLanguageNameTokens.TryGetValue(lcid, out var value);
		return value;
	}

	internal static int[] GetInstalledLanguages(IPJContext context)
	{
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(context.Site.CompatibilityLevel);
		return (from lang in ((IEnumerable)globalInstalledLanguages).OfType<SPLanguage>()
			select lang.LCID).ToArray();
	}

	internal static bool IsInstalledLcid(int lcid, IPJContext context)
	{
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(context.Site.CompatibilityLevel);
		return ((IEnumerable)globalInstalledLanguages).OfType<SPLanguage>().Any((SPLanguage lang) => lang.LCID == lcid);
	}
}
