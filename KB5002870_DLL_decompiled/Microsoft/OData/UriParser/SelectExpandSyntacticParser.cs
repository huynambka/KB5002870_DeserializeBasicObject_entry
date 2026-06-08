using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class SelectExpandSyntacticParser
{
	public static void Parse(string selectClause, string expandClause, IEdmStructuredType parentEntityType, ODataUriParserConfiguration configuration, out ExpandToken expandTree, out SelectToken selectTree)
	{
		SelectExpandParser selectExpandParser = new SelectExpandParser(selectClause, configuration.Settings.SelectExpandLimit, configuration.EnableCaseInsensitiveUriFunctionIdentifier);
		selectExpandParser.MaxPathDepth = configuration.Settings.PathLimit;
		SelectExpandParser selectExpandParser2 = selectExpandParser;
		selectTree = selectExpandParser2.ParseSelect();
		SelectExpandParser selectExpandParser3 = new SelectExpandParser(configuration.Resolver, expandClause, parentEntityType, configuration.Settings.SelectExpandLimit, configuration.EnableCaseInsensitiveUriFunctionIdentifier, configuration.EnableNoDollarQueryOptions);
		selectExpandParser3.MaxPathDepth = configuration.Settings.PathLimit;
		selectExpandParser3.MaxFilterDepth = configuration.Settings.FilterLimit;
		selectExpandParser3.MaxOrderByDepth = configuration.Settings.OrderByLimit;
		selectExpandParser3.MaxSearchDepth = configuration.Settings.SearchLimit;
		SelectExpandParser selectExpandParser4 = selectExpandParser3;
		expandTree = selectExpandParser4.ParseExpand();
	}
}
