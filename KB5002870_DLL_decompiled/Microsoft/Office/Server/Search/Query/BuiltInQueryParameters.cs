using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal static class BuiltInQueryParameters
{
	public const string SearchTerms = "searchTerms";

	public const string SearchBoxQuery = "searchboxquery";

	public const string SubjectTerms = "subjectTerms";

	public const string StartIndex = "startIndex";

	public const string StartItem = "startItem";

	public const string StartPage = "startPage";

	public const string Count = "count";

	public const string ItemsPerPage = "itemsPerPage";

	public const string Language = "language";

	public const string InputEncoding = "inputEncoding";

	public const string OutputEncoding = "outputEncoding";

	public const string TodayDate = "TODAY";

	public static List<string> ResultTitleUrlTemplateParametersToIgnore = new List<string> { "resultsurl" };
}
