namespace Microsoft.Office.Web.Common.Util;

public interface ISanitizationRule
{
	PiiSearcherType Type { get; }

	SearcherDelegate Searcher { get; }

	SanitizerDelegate Sanitizer { get; }
}
