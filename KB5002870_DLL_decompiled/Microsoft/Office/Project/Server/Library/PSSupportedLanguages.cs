using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

[Obsolete("The PSSupportedLanguages class has been deprecated")]
public class PSSupportedLanguages
{
	private static Dictionary<string, int> m_AllSupportedLanguages = new Dictionary<string, int>
	{
		{ "ar-sa", 1025 },
		{ "cs-cz", 1029 },
		{ "da-dk", 1030 },
		{ "de-de", 1031 },
		{ "el-gr", 1032 },
		{ "en-us", 1033 },
		{ "es-es", 3082 },
		{ "fi-fi", 1035 },
		{ "fr-fr", 1036 },
		{ "he-il", 1037 },
		{ "hu-hu", 1038 },
		{ "it-it", 1040 },
		{ "ja-jp", 1041 },
		{ "ko-kr", 1042 },
		{ "nb-no", 1044 },
		{ "nl-nl", 1043 },
		{ "pl-pl", 1045 },
		{ "pt-br", 1046 },
		{ "pt-pt", 2070 },
		{ "ro-ro", 1048 },
		{ "ru-ru", 1049 },
		{ "sk-sk", 1051 },
		{ "sv-se", 1053 },
		{ "tr-tr", 1055 },
		{ "sl-si", 1058 },
		{ "uk-ua", 1060 },
		{ "zh-cn", 2052 },
		{ "zh-tw", 1028 },
		{ "ar", 1025 },
		{ "cs", 1029 },
		{ "da", 1030 },
		{ "de", 1031 },
		{ "el", 1032 },
		{ "en", 1033 },
		{ "es", 3082 },
		{ "fi", 1035 },
		{ "fr", 1036 },
		{ "he", 1037 },
		{ "hu", 1038 },
		{ "it", 1040 },
		{ "ja", 1041 },
		{ "ko", 1042 },
		{ "nb", 1044 },
		{ "nl", 1043 },
		{ "pl", 1045 },
		{ "pt", 2070 },
		{ "ro", 1048 },
		{ "ru", 1049 },
		{ "sk", 1051 },
		{ "sv", 1053 },
		{ "tr", 1055 },
		{ "sl", 1058 },
		{ "uk", 1060 },
		{ "zh", 1028 }
	};

	private static Dictionary<int, int> m_AllSupportedLcidMapToDBLcid = new Dictionary<int, int>
	{
		{ 1025, 1025 },
		{ 1029, 1029 },
		{ 1030, 1030 },
		{ 1031, 1031 },
		{ 1032, 1032 },
		{ 1033, 1033 },
		{ 3082, 3082 },
		{ 1035, 1035 },
		{ 1036, 1036 },
		{ 1037, 1037 },
		{ 1038, 1038 },
		{ 1040, 1040 },
		{ 1041, 1041 },
		{ 1042, 1042 },
		{ 1044, 1044 },
		{ 1043, 1043 },
		{ 1045, 1045 },
		{ 1046, 1046 },
		{ 2070, 2070 },
		{ 1048, 1048 },
		{ 1049, 1049 },
		{ 1051, 1051 },
		{ 1053, 1053 },
		{ 1055, 1055 },
		{ 1058, 1058 },
		{ 1060, 1060 },
		{ 2052, 2052 },
		{ 1028, 1028 }
	};

	private static Dictionary<int, string> s_languageNameTokens = new Dictionary<int, string>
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

	public static string GetLanguageNameToken(int lcid)
	{
		s_languageNameTokens.TryGetValue(lcid, out var value);
		return value;
	}

	public static int GetSupportedLcidFromCulture(string cultureName)
	{
		if (cultureName == null)
		{
			return -1;
		}
		if (m_AllSupportedLanguages.TryGetValue(cultureName.ToLowerInvariant(), out var value))
		{
			return value;
		}
		CultureInfo cultureInfo;
		try
		{
			cultureInfo = CultureInfo.GetCultureInfo(cultureName);
		}
		catch (ArgumentException)
		{
			return -1;
		}
		if (m_AllSupportedLanguages.TryGetValue(cultureInfo.TwoLetterISOLanguageName.ToLowerInvariant(), out value))
		{
			return value;
		}
		return -1;
	}

	public static int GetSupportedLcidFromLcid(int lcid)
	{
		if (m_AllSupportedLcidMapToDBLcid.ContainsKey(lcid))
		{
			return lcid;
		}
		try
		{
			CultureInfo cultureInfo = new CultureInfo(lcid);
			return GetSupportedLcidFromCulture(cultureInfo.TwoLetterISOLanguageName);
		}
		catch (ArgumentOutOfRangeException)
		{
			return -1;
		}
		catch (ArgumentException)
		{
			return -1;
		}
	}

	public static bool IsSupportedLcid(int lcid)
	{
		return m_AllSupportedLcidMapToDBLcid.ContainsKey(lcid);
	}
}
