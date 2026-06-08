using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class ExpandTermToken : QueryToken
{
	private readonly PathSegmentToken pathToNavProp;

	private readonly QueryToken filterOption;

	private readonly IEnumerable<OrderByToken> orderByOptions;

	private readonly long? topOption;

	private readonly long? skipOption;

	private readonly bool? countQueryOption;

	private readonly long? levelsOption;

	private readonly QueryToken searchOption;

	private readonly SelectToken selectOption;

	private readonly ExpandToken expandOption;

	public PathSegmentToken PathToNavProp => pathToNavProp;

	public QueryToken FilterOption => filterOption;

	public IEnumerable<OrderByToken> OrderByOptions => orderByOptions;

	public long? TopOption => topOption;

	public long? SkipOption => skipOption;

	public bool? CountQueryOption => countQueryOption;

	public long? LevelsOption => levelsOption;

	public QueryToken SearchOption => searchOption;

	public SelectToken SelectOption => selectOption;

	public ExpandToken ExpandOption => expandOption;

	public override QueryTokenKind Kind => QueryTokenKind.ExpandTerm;

	public ExpandTermToken(PathSegmentToken pathToNavProp)
		: this(pathToNavProp, null, null)
	{
	}

	public ExpandTermToken(PathSegmentToken pathToNavProp, SelectToken selectOption, ExpandToken expandOption)
		: this(pathToNavProp, null, null, null, null, null, null, null, selectOption, expandOption)
	{
	}

	public ExpandTermToken(PathSegmentToken pathToNavProp, QueryToken filterOption, IEnumerable<OrderByToken> orderByOptions, long? topOption, long? skipOption, bool? countQueryOption, long? levelsOption, QueryToken searchOption, SelectToken selectOption, ExpandToken expandOption)
	{
		ExceptionUtils.CheckArgumentNotNull(pathToNavProp, "property");
		this.pathToNavProp = pathToNavProp;
		this.filterOption = filterOption;
		this.orderByOptions = orderByOptions;
		this.topOption = topOption;
		this.skipOption = skipOption;
		this.countQueryOption = countQueryOption;
		this.levelsOption = levelsOption;
		this.searchOption = searchOption;
		this.selectOption = selectOption;
		this.expandOption = expandOption;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
