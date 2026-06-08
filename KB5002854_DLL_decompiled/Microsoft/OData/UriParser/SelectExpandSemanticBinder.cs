namespace Microsoft.OData.UriParser;

internal sealed class SelectExpandSemanticBinder
{
	public SelectExpandClause Bind(ODataPathInfo odataPathInfo, ExpandToken expandToken, SelectToken selectToken, ODataUriParserConfiguration configuration)
	{
		ExpandToken treeToNormalize = SelectExpandSyntacticUnifier.Combine(expandToken, selectToken);
		ExpandTreeNormalizer expandTreeNormalizer = new ExpandTreeNormalizer();
		ExpandToken tokenIn = expandTreeNormalizer.NormalizeExpandTree(treeToNormalize);
		SelectExpandBinder selectExpandBinder = new SelectExpandBinder(configuration, odataPathInfo);
		SelectExpandClause selectExpandClause = selectExpandBinder.Bind(tokenIn);
		SelectExpandClauseFinisher.AddExplicitNavPropLinksWhereNecessary(selectExpandClause);
		new ExpandDepthAndCountValidator(configuration.Settings.MaximumExpansionDepth, configuration.Settings.MaximumExpansionCount).Validate(selectExpandClause);
		return selectExpandClause;
	}
}
