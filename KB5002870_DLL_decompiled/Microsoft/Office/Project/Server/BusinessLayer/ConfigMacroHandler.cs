using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ConfigMacroHandler
{
	private const string RegExForExtractingMacros = "\\$\\((.{0,}?)\\)";

	private const int WholeMacroGroupIndex = 0;

	private const int MacroNameGroupIndex = 1;

	private CultureInfo culture;

	public static ConfigMacroHandler GetInstance(CultureInfo cultureInfo)
	{
		return new ConfigMacroHandler(cultureInfo);
	}

	protected ConfigMacroHandler(CultureInfo cultureInfo)
	{
		culture = cultureInfo;
	}

	protected virtual MacroProvider GetProviderInstance(string providerName)
	{
		return MacroProvider.GetInstance(providerName, culture);
	}

	private static string ReplaceMacros(string stringToBeUpdated, Dictionary<string, string> replacements)
	{
		foreach (string key in replacements.Keys)
		{
			stringToBeUpdated = stringToBeUpdated.Replace(key, replacements[key]);
		}
		return stringToBeUpdated;
	}

	public string ReplaceMacros(string providerName, string originalString)
	{
		MacroProvider providerInstance = GetProviderInstance(providerName);
		Dictionary<string, string> replacements = MacrosToBeReplaced(originalString, providerInstance);
		return ReplaceMacros(originalString, replacements);
	}

	private static Dictionary<string, string> MacrosToBeReplaced(string originalString, MacroProvider provider)
	{
		Regex regex = new Regex("\\$\\((.{0,}?)\\)", RegexOptions.Compiled);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Match match = regex.Match(originalString);
		while (match.Success)
		{
			AddMatchToDictionary(dictionary, match, provider);
			match = match.NextMatch();
		}
		return dictionary;
	}

	private static void AddMatchToDictionary(Dictionary<string, string> replacements, Match match, MacroProvider provider)
	{
		string value = match.Groups[0].Value;
		if (!replacements.ContainsKey(value))
		{
			string value2 = match.Groups[1].Value;
			replacements.Add(value, provider.GetReplacementString(value2));
		}
	}
}
