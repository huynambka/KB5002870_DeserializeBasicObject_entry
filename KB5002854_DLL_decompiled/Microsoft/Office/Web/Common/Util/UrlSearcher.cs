using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.Util;

public class UrlSearcher : IPiiSearcher
{
	public const string UrlRegexPatternDefaultValue = "https?(:|%|\\\\)[^\\s\"]*[^\\s\\]'\",.;?!\\\\]";

	internal string UrlRegexPattern;

	internal Regex UrlRegex;

	private readonly ILogSanitizationSettings _settings;

	public UrlSearcher(ILogSanitizationSettings settings)
	{
		_settings = settings;
		_settings.SearcherUrlRegexPatternChanged += delegate
		{
			OnSettingsChanged();
		};
		OnSettingsChanged();
	}

	private void OnSettingsChanged()
	{
		if (UrlRegexPattern != _settings.SearcherUrlRegexPattern)
		{
			UrlRegexPattern = _settings.SearcherUrlRegexPattern;
			UrlRegex = new Regex(UrlRegexPattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
		}
	}

	public List<GenericPiiMatch> GetMatches(string input)
	{
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		Match match = UrlRegex.Match(input);
		while (match.Success)
		{
			list.Add(new GenericPiiMatch(match.Index, checked(match.Index + match.Length)));
			match = match.NextMatch();
		}
		return list;
	}
}
