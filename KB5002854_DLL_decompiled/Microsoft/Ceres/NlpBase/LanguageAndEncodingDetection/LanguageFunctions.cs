using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

[FunctionClassInfo(typeof(LanguageFunctions), "Language functions class")]
public static class LanguageFunctions
{
	private delegate string Cult2String(CultureInfo cult);

	private delegate void AddToCode(string something, string code);

	private delegate void AddCountry(string twoLetterISOLanguageName);

	private static Dictionary<string, string> ToLanguageMapping;

	private static Dictionary<string, string> ToCultureMapping;

	private static Dictionary<string, int> ToLCIDMapping;

	private static Dictionary<string, string> LangToCountryMapping;

	static LanguageFunctions()
	{
		Dictionary<int, string> languageOverrides = new Dictionary<int, string>();
		languageOverrides[4] = "zh-cn";
		languageOverrides[1028] = "zh-tw";
		languageOverrides[2052] = "zh-cn";
		languageOverrides[3076] = "zh-tw";
		languageOverrides[4100] = "zh-cn";
		languageOverrides[5124] = "zh-tw";
		languageOverrides[30724] = "zh-cn";
		languageOverrides[31748] = "zh-tw";
		languageOverrides[2074] = "hr";
		languageOverrides[9242] = "hr";
		languageOverrides[28698] = "hr";
		languageOverrides[11290] = "hr";
		languageOverrides[6170] = "hr";
		languageOverrides[5146] = "hr";
		languageOverrides[26650] = "hr";
		languageOverrides[30746] = "hr";
		languageOverrides[8218] = "sr";
		languageOverrides[25626] = "sr";
		Cult2String cult2String = (CultureInfo cult) => (!languageOverrides.ContainsKey(cult.LCID)) ? cult.TwoLetterISOLanguageName : languageOverrides[cult.LCID];
		IOrderedEnumerable<CultureInfo> orderedEnumerable = from c in CultureInfo.GetCultures(CultureTypes.AllCultures)
			orderby c.TwoLetterISOLanguageName, c.LCID
			select c;
		ToLanguageMapping = new Dictionary<string, string>();
		AddToCode addToCode = delegate(string somethingRaw, string codeRaw)
		{
			string key = somethingRaw.ToUpperInvariant().Trim();
			if (!ToLanguageMapping.ContainsKey(key))
			{
				ToLanguageMapping[key] = codeRaw.ToLowerInvariant().Trim();
			}
		};
		LangToCountryMapping = new Dictionary<string, string>();
		foreach (CultureInfo item in orderedEnumerable)
		{
			string text = cult2String(item);
			addToCode(text, text);
			addToCode(item.Name, text);
			addToCode(item.ThreeLetterISOLanguageName, text);
			addToCode("0x" + item.LCID.ToString("X4", CultureInfo.InvariantCulture), text);
			addToCode(item.LCID.ToString("D", CultureInfo.InvariantCulture), text);
			addToCode(item.LCID.ToString("X4", CultureInfo.InvariantCulture), text);
			addToCode(item.IetfLanguageTag, text);
			addToCode(item.EnglishName, text);
		}
		foreach (CultureInfo item2 in orderedEnumerable)
		{
			string code = cult2String(item2);
			addToCode(item2.ThreeLetterWindowsLanguageName, code);
			addToCode(item2.TwoLetterISOLanguageName, code);
		}
		AddCountry addCountry = delegate(string twoLetterISOLanguageName)
		{
			try
			{
				twoLetterISOLanguageName = twoLetterISOLanguageName.ToUpperInvariant().Trim();
				if (!twoLetterISOLanguageName.Equals("IV", StringComparison.OrdinalIgnoreCase))
				{
					CultureInfo cultureInfo = CultureInfo.CreateSpecificCulture(twoLetterISOLanguageName);
					RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
					if (regionInfo.TwoLetterISORegionName.Length == 2 && !LangToCountryMapping.ContainsKey(twoLetterISOLanguageName))
					{
						LangToCountryMapping[twoLetterISOLanguageName] = regionInfo.TwoLetterISORegionName.ToUpperInvariant().Trim();
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(50344258u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Meet exception when initializing the Lang2Country map, LanguageCode {0}, Exception {1}", new object[2] { twoLetterISOLanguageName, ex2 });
			}
		};
		LangToCountryMapping.Add("ZH-TW", "TW");
		LangToCountryMapping.Add("ZH-CN", "CN");
		foreach (CultureInfo item3 in orderedEnumerable)
		{
			addCountry(item3.TwoLetterISOLanguageName);
		}
		ToCultureMapping = new Dictionary<string, string>();
		ToLCIDMapping = new Dictionary<string, int>();
		foreach (string item4 in ToLanguageMapping.Values.Distinct())
		{
			try
			{
				ToCultureMapping.Add(item4.ToUpperInvariant(), CultureInfo.GetCultureInfo(item4).Name);
				ToLCIDMapping.Add(item4.ToUpperInvariant(), CultureInfo.GetCultureInfo(item4).LCID);
			}
			catch (CultureNotFoundException)
			{
			}
		}
	}

	[FunctionInfo("Convert a string to a language code.")]
	[Groups("Convert")]
	public static string ToLanguageCode([FunctionParameterInfo("Input language or culture code or LCID", "input")] string input)
	{
		string value = string.Empty;
		if (!string.IsNullOrEmpty(input))
		{
			ToLanguageMapping.TryGetValue(input.ToUpperInvariant().Trim(), out value);
		}
		return value ?? string.Empty;
	}

	[FunctionInfo("(PRELIMINARY: might change in M3!) Convert a language code into a Culture code.")]
	[Groups("Convert")]
	public static string ToCultureCode([FunctionParameterInfo("Input one ISO 639 language code", "input")] string input)
	{
		string value = string.Empty;
		if (!string.IsNullOrEmpty(input))
		{
			ToCultureMapping.TryGetValue(input.ToUpperInvariant().Trim(), out value);
		}
		return value ?? string.Empty;
	}

	[FunctionInfo("Convert a language code into a culture identifier (aka LCID).")]
	[Groups("Convert")]
	public static int ToCultureIdentifier([FunctionParameterInfo("Input one ISO 639 language code", "input")] string input)
	{
		int value = 0;
		if (!string.IsNullOrEmpty(input))
		{
			ToLCIDMapping.TryGetValue(input.ToUpperInvariant().Trim(), out value);
		}
		return value;
	}

	[FunctionInfo("Convert a string to a country code.")]
	[Groups("Convert")]
	public static string ToCountryCode([FunctionParameterInfo("Input one ISO 639 language code", "input")] string input)
	{
		string value = string.Empty;
		if (!string.IsNullOrEmpty(input))
		{
			LangToCountryMapping.TryGetValue(input.ToUpperInvariant().Trim(), out value);
		}
		return value ?? string.Empty;
	}
}
