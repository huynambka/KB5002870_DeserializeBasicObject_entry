using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class ExpandedNavigationSelectItem : ExpandedReferenceSelectItem
{
	public SelectExpandClause SelectAndExpand { get; private set; }

	public LevelsClause LevelsOption { get; private set; }

	public ExpandedNavigationSelectItem(ODataExpandPath pathToNavigationProperty, IEdmNavigationSource navigationSource, SelectExpandClause selectExpandOption)
		: this(pathToNavigationProperty, navigationSource, selectExpandOption, null, null, null, null, null, null, null)
	{
	}

	public ExpandedNavigationSelectItem(ODataExpandPath pathToNavigationProperty, IEdmNavigationSource navigationSource, SelectExpandClause selectAndExpand, FilterClause filterOption, OrderByClause orderByOption, long? topOption, long? skipOption, bool? countOption, SearchClause searchOption, LevelsClause levelsOption)
		: base(pathToNavigationProperty, navigationSource, filterOption, orderByOption, topOption, skipOption, countOption, searchOption)
	{
		ExceptionUtils.CheckArgumentNotNull(pathToNavigationProperty, "pathToNavigationProperty");
		SelectAndExpand = selectAndExpand;
		LevelsOption = levelsOption;
	}

	public override T TranslateWith<T>(SelectItemTranslator<T> translator)
	{
		return translator.Translate(this);
	}

	public override void HandleWith(SelectItemHandler handler)
	{
		handler.Handle(this);
	}
}
