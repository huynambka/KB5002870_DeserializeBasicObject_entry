using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData.UriParser;

public class ODataQueryOptionParser
{
	private readonly IEdmType targetEdmType;

	private readonly IDictionary<string, string> queryOptions;

	private FilterClause filterClause;

	private SelectExpandClause selectExpandClause;

	private OrderByClause orderByClause;

	private SearchClause searchClause;

	private ApplyClause applyClause;

	private ODataPathInfo odataPathInfo;

	public ODataUriParserSettings Settings => Configuration.Settings;

	public IDictionary<string, SingleValueNode> ParameterAliasNodes => Configuration.ParameterAliasValueAccessor.ParameterAliasValueNodesCached;

	public ODataUriResolver Resolver
	{
		get
		{
			return Configuration.Resolver;
		}
		set
		{
			Configuration.Resolver = value;
		}
	}

	internal ODataUriParserConfiguration Configuration { get; set; }

	public ODataQueryOptionParser(IEdmModel model, IEdmType targetEdmType, IEdmNavigationSource targetNavigationSource, IDictionary<string, string> queryOptions)
		: this(model, targetEdmType, targetNavigationSource, queryOptions, null)
	{
	}

	public ODataQueryOptionParser(IEdmModel model, IEdmType targetEdmType, IEdmNavigationSource targetNavigationSource, IDictionary<string, string> queryOptions, IServiceProvider container)
	{
		ExceptionUtils.CheckArgumentNotNull(queryOptions, "queryOptions");
		odataPathInfo = new ODataPathInfo(targetEdmType, targetNavigationSource);
		this.targetEdmType = odataPathInfo.TargetEdmType;
		this.queryOptions = queryOptions;
		Configuration = new ODataUriParserConfiguration(model, container)
		{
			ParameterAliasValueAccessor = new ParameterAliasValueAccessor(queryOptions.Where((KeyValuePair<string, string> _) => _.Key.StartsWith("@", StringComparison.Ordinal)).ToDictionary((KeyValuePair<string, string> _) => _.Key, (KeyValuePair<string, string> _) => _.Value))
		};
	}

	public ODataQueryOptionParser(IEdmModel model, ODataPath odataPath, IDictionary<string, string> queryOptions)
		: this(model, odataPath, queryOptions, null)
	{
	}

	public ODataQueryOptionParser(IEdmModel model, ODataPath odataPath, IDictionary<string, string> queryOptions, IServiceProvider container)
	{
		ExceptionUtils.CheckArgumentNotNull(odataPath, "odataPath");
		ExceptionUtils.CheckArgumentNotNull(queryOptions, "queryOptions");
		odataPathInfo = new ODataPathInfo(odataPath);
		targetEdmType = odataPathInfo.TargetEdmType;
		this.queryOptions = queryOptions;
		Configuration = new ODataUriParserConfiguration(model, container)
		{
			ParameterAliasValueAccessor = new ParameterAliasValueAccessor(queryOptions.Where((KeyValuePair<string, string> _) => _.Key.StartsWith("@", StringComparison.Ordinal)).ToDictionary((KeyValuePair<string, string> _) => _.Key, (KeyValuePair<string, string> _) => _.Value))
		};
	}

	public FilterClause ParseFilter()
	{
		if (filterClause != null)
		{
			return filterClause;
		}
		if (!TryGetQueryOption("$filter", out var value) || string.IsNullOrEmpty(value) || targetEdmType == null)
		{
			return null;
		}
		filterClause = ParseFilterImplementation(value, Configuration, odataPathInfo);
		return filterClause;
	}

	public ApplyClause ParseApply()
	{
		if (applyClause != null)
		{
			return applyClause;
		}
		if (!TryGetQueryOption("$apply", out var value) || string.IsNullOrEmpty(value) || targetEdmType == null)
		{
			return null;
		}
		applyClause = ParseApplyImplementation(value, Configuration, odataPathInfo);
		return applyClause;
	}

	public SelectExpandClause ParseSelectAndExpand()
	{
		if (selectExpandClause != null)
		{
			return selectExpandClause;
		}
		if (((!TryGetQueryOption("$select", out var value) || value == null) & (!TryGetQueryOption("$expand", out var value2) || value2 == null)) || targetEdmType == null)
		{
			return null;
		}
		IEdmType obj = targetEdmType;
		IEdmStructuredType val = (IEdmStructuredType)(object)((obj is IEdmStructuredType) ? obj : null);
		if (val == null)
		{
			throw new ODataException(Strings.UriParser_TypeInvalidForSelectExpand(targetEdmType));
		}
		selectExpandClause = ParseSelectAndExpandImplementation(value, value2, Configuration, odataPathInfo);
		return selectExpandClause;
	}

	public OrderByClause ParseOrderBy()
	{
		if (orderByClause != null)
		{
			return orderByClause;
		}
		if (!TryGetQueryOption("$orderby", out var value) || string.IsNullOrEmpty(value) || targetEdmType == null)
		{
			return null;
		}
		orderByClause = ParseOrderByImplementation(value, Configuration, odataPathInfo);
		return orderByClause;
	}

	public long? ParseTop()
	{
		if (!TryGetQueryOption("$top", out var value))
		{
			return null;
		}
		return ParseTop(value);
	}

	public long? ParseSkip()
	{
		if (!TryGetQueryOption("$skip", out var value))
		{
			return null;
		}
		return ParseSkip(value);
	}

	public bool? ParseCount()
	{
		if (!TryGetQueryOption("$count", out var value))
		{
			return null;
		}
		return ParseCount(value);
	}

	public SearchClause ParseSearch()
	{
		if (searchClause != null)
		{
			return searchClause;
		}
		if (!TryGetQueryOption("$search", out var value) || value == null)
		{
			return null;
		}
		searchClause = ParseSearchImplementation(value, Configuration);
		return searchClause;
	}

	public string ParseSkipToken()
	{
		if (!TryGetQueryOption("$skiptoken", out var value))
		{
			return null;
		}
		return value;
	}

	public string ParseDeltaToken()
	{
		if (!TryGetQueryOption("$deltatoken", out var value))
		{
			return null;
		}
		return value;
	}

	private FilterClause ParseFilterImplementation(string filter, ODataUriParserConfiguration configuration, ODataPathInfo odataPathInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull(odataPathInfo, "odataPathInfo");
		ExceptionUtils.CheckArgumentNotNull(filter, "filter");
		UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(configuration.Settings.FilterLimit, configuration.EnableCaseInsensitiveUriFunctionIdentifier);
		QueryToken filter2 = uriQueryExpressionParser.ParseFilter(filter);
		BindingState bindingState = new BindingState(configuration, odataPathInfo.Segments.ToList());
		bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(odataPathInfo.TargetEdmType.ToTypeReference(), odataPathInfo.TargetNavigationSource);
		bindingState.RangeVariables.Push(bindingState.ImplicitRangeVariable);
		if (applyClause != null)
		{
			bindingState.AggregatedPropertyNames = applyClause.GetLastAggregatedPropertyNames();
		}
		MetadataBinder metadataBinder = new MetadataBinder(bindingState);
		FilterBinder filterBinder = new FilterBinder(metadataBinder.Bind, bindingState);
		return filterBinder.BindFilter(filter2);
	}

	private static ApplyClause ParseApplyImplementation(string apply, ODataUriParserConfiguration configuration, ODataPathInfo odataPathInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull(apply, "apply");
		UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(configuration.Settings.FilterLimit, configuration.EnableCaseInsensitiveUriFunctionIdentifier);
		IEnumerable<QueryToken> tokens = uriQueryExpressionParser.ParseApply(apply);
		BindingState bindingState = new BindingState(configuration, odataPathInfo.Segments.ToList());
		bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(odataPathInfo.TargetEdmType.ToTypeReference(), odataPathInfo.TargetNavigationSource);
		bindingState.RangeVariables.Push(bindingState.ImplicitRangeVariable);
		MetadataBinder metadataBinder = new MetadataBinder(bindingState);
		ApplyBinder applyBinder = new ApplyBinder(metadataBinder.Bind, bindingState);
		return applyBinder.BindApply(tokens);
	}

	private static SelectExpandClause ParseSelectAndExpandImplementation(string select, string expand, ODataUriParserConfiguration configuration, ODataPathInfo odataPathInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(configuration.Model, "model");
		SelectExpandSyntacticParser.Parse(select, expand, odataPathInfo.TargetStructuredType, configuration, out var expandTree, out var selectTree);
		SelectExpandSemanticBinder selectExpandSemanticBinder = new SelectExpandSemanticBinder();
		return selectExpandSemanticBinder.Bind(odataPathInfo, expandTree, selectTree, configuration);
	}

	private OrderByClause ParseOrderByImplementation(string orderBy, ODataUriParserConfiguration configuration, ODataPathInfo odataPathInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(configuration.Model, "model");
		ExceptionUtils.CheckArgumentNotNull(orderBy, "orderBy");
		UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(configuration.Settings.OrderByLimit, configuration.EnableCaseInsensitiveUriFunctionIdentifier);
		IEnumerable<OrderByToken> orderByTokens = uriQueryExpressionParser.ParseOrderBy(orderBy);
		BindingState bindingState = new BindingState(configuration, odataPathInfo.Segments.ToList());
		bindingState.ImplicitRangeVariable = NodeFactory.CreateImplicitRangeVariable(odataPathInfo.TargetEdmType.ToTypeReference(), odataPathInfo.TargetNavigationSource);
		bindingState.RangeVariables.Push(bindingState.ImplicitRangeVariable);
		if (applyClause != null)
		{
			bindingState.AggregatedPropertyNames = applyClause.GetLastAggregatedPropertyNames();
		}
		MetadataBinder metadataBinder = new MetadataBinder(bindingState);
		OrderByBinder orderByBinder = new OrderByBinder(metadataBinder.Bind);
		return orderByBinder.BindOrderBy(bindingState, orderByTokens);
	}

	private static long? ParseTop(string topQuery)
	{
		if (topQuery == null)
		{
			return null;
		}
		if (!long.TryParse(topQuery, out var result) || result < 0)
		{
			throw new ODataException(Strings.SyntacticTree_InvalidTopQueryOptionValue(topQuery));
		}
		return result;
	}

	private static long? ParseSkip(string skipQuery)
	{
		if (skipQuery == null)
		{
			return null;
		}
		if (!long.TryParse(skipQuery, out var result) || result < 0)
		{
			throw new ODataException(Strings.SyntacticTree_InvalidSkipQueryOptionValue(skipQuery));
		}
		return result;
	}

	private static bool? ParseCount(string count)
	{
		if (count == null)
		{
			return null;
		}
		return count.Trim() switch
		{
			"true" => true, 
			"false" => false, 
			_ => throw new ODataException(Strings.ODataUriParser_InvalidCount(count)), 
		};
	}

	private static SearchClause ParseSearchImplementation(string search, ODataUriParserConfiguration configuration)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		ExceptionUtils.CheckArgumentNotNull(search, "search");
		SearchParser searchParser = new SearchParser(configuration.Settings.SearchLimit);
		QueryToken search2 = searchParser.ParseSearch(search);
		BindingState initialState = new BindingState(configuration);
		MetadataBinder metadataBinder = new MetadataBinder(initialState);
		SearchBinder searchBinder = new SearchBinder(metadataBinder.Bind);
		return searchBinder.BindSearch(search2);
	}

	private bool TryGetQueryOption(string name, out string value)
	{
		value = null;
		if (name == null)
		{
			return false;
		}
		string trimmedName = name.Trim();
		bool enableCaseInsensitive = Resolver.EnableCaseInsensitive;
		bool enableNoDollarQueryOptions = Configuration.EnableNoDollarQueryOptions;
		if (!enableCaseInsensitive && !enableNoDollarQueryOptions)
		{
			return queryOptions.TryGetValue(trimmedName, out value);
		}
		StringComparison stringComparison = (enableCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
		string nameWithoutDollarPrefix = ((enableNoDollarQueryOptions && trimmedName.StartsWith("$", StringComparison.Ordinal)) ? trimmedName.Substring(1) : null);
		List<KeyValuePair<string, string>> list = queryOptions.Where((KeyValuePair<string, string> pair) => string.Equals(trimmedName, pair.Key, stringComparison) || (nameWithoutDollarPrefix != null && string.Equals(nameWithoutDollarPrefix, pair.Key, stringComparison))).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		if (list.Count == 1)
		{
			value = list.First().Value;
			return true;
		}
		throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(enableNoDollarQueryOptions ? string.Format(CultureInfo.InvariantCulture, "${0}/{0}", new object[1] { nameWithoutDollarPrefix ?? trimmedName }) : trimmedName));
	}
}
