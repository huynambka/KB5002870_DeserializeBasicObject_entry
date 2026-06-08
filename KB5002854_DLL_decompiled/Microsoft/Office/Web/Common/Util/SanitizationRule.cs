namespace Microsoft.Office.Web.Common.Util;

public class SanitizationRule : ISanitizationRule
{
	public PiiSearcherType Type { get; }

	public SearcherDelegate Searcher { get; }

	public SanitizerDelegate Sanitizer { get; }

	public SanitizationRule(PiiSearcherType type, SearcherDelegate searcher, SanitizerDelegate sanitizer)
	{
		Type = type;
		Searcher = searcher;
		Sanitizer = sanitizer;
	}
}
