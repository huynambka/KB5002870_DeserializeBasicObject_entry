using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class ExpandedReferenceSelectItem : SelectItem
{
	public ODataExpandPath PathToNavigationProperty { get; private set; }

	public IEdmNavigationSource NavigationSource { get; private set; }

	public FilterClause FilterOption { get; private set; }

	public SearchClause SearchOption { get; private set; }

	public OrderByClause OrderByOption { get; private set; }

	public long? TopOption { get; private set; }

	public long? SkipOption { get; private set; }

	public bool? CountOption { get; private set; }

	public ExpandedReferenceSelectItem(ODataExpandPath pathToNavigationProperty, IEdmNavigationSource navigationSource)
		: this(pathToNavigationProperty, navigationSource, null, null, null, null, null, null)
	{
	}

	public ExpandedReferenceSelectItem(ODataExpandPath pathToNavigationProperty, IEdmNavigationSource navigationSource, FilterClause filterOption, OrderByClause orderByOption, long? topOption, long? skipOption, bool? countOption, SearchClause searchOption)
	{
		ExceptionUtils.CheckArgumentNotNull(pathToNavigationProperty, "pathToNavigationProperty");
		PathToNavigationProperty = pathToNavigationProperty;
		NavigationSource = navigationSource;
		FilterOption = filterOption;
		OrderByOption = orderByOption;
		TopOption = topOption;
		SkipOption = skipOption;
		CountOption = countOption;
		SearchOption = searchOption;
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
