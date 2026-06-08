using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query.Validators;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

[ODataQueryParameterBinding]
public class ODataQueryOptions
{
	private static readonly MethodInfo _limitResultsGenericMethod = typeof(ODataQueryOptions).GetMethod("LimitResults");

	private ETag _etagIfMatch;

	private bool _etagIfMatchChecked;

	private ETag _etagIfNoneMatch;

	private bool _etagIfNoneMatchChecked;

	private ODataQueryOptionParser _queryOptionParser;

	private AllowedQueryOptions _ignoreQueryOptions;

	public ODataQueryContext Context { get; private set; }

	public HttpRequestMessage Request { get; private set; }

	public ODataRawQueryOptions RawValues { get; private set; }

	public SelectExpandQueryOption SelectExpand { get; private set; }

	public ApplyQueryOption Apply { get; private set; }

	public FilterQueryOption Filter { get; private set; }

	public OrderByQueryOption OrderBy { get; private set; }

	public SkipQueryOption Skip { get; private set; }

	public TopQueryOption Top { get; private set; }

	public CountQueryOption Count { get; private set; }

	public ODataQueryValidator Validator { get; set; }

	public virtual ETag IfMatch
	{
		get
		{
			if (!_etagIfMatchChecked && _etagIfMatch == null)
			{
				EntityTagHeaderValue etagHeaderValue = Request.Headers.IfMatch.SingleOrDefault();
				_etagIfMatch = GetETag(etagHeaderValue);
				_etagIfMatchChecked = true;
			}
			return _etagIfMatch;
		}
	}

	public virtual ETag IfNoneMatch
	{
		get
		{
			if (!_etagIfNoneMatchChecked && _etagIfNoneMatch == null)
			{
				EntityTagHeaderValue etagHeaderValue = Request.Headers.IfNoneMatch.SingleOrDefault();
				_etagIfNoneMatch = GetETag(etagHeaderValue);
				if (_etagIfNoneMatch != null)
				{
					_etagIfNoneMatch.IsIfNoneMatch = true;
				}
				_etagIfNoneMatchChecked = true;
			}
			return _etagIfNoneMatch;
		}
	}

	public ODataQueryOptions(ODataQueryContext context, HttpRequestMessage request)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		context.RequestContainer = request.GetRequestContainer();
		Context = context;
		Request = request;
		RawValues = new ODataRawQueryOptions();
		IDictionary<string, string> oDataQueryParameters = GetODataQueryParameters();
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, oDataQueryParameters);
		_queryOptionParser.Resolver = ServiceProviderServiceExtensions.GetRequiredService<ODataUriResolver>(request.GetRequestContainer());
		BuildQueryOptions(oDataQueryParameters);
		Validator = ODataQueryValidator.GetODataQueryValidator(context);
	}

	public static bool IsSystemQueryOption(string queryOptionName)
	{
		switch (queryOptionName)
		{
		default:
			return queryOptionName == "$apply";
		case "$orderby":
		case "$filter":
		case "$top":
		case "$skip":
		case "$count":
		case "$expand":
		case "$select":
		case "$format":
		case "$skiptoken":
		case "$deltatoken":
			return true;
		}
	}

	public bool IsSupportedQueryOption(string queryOptionName)
	{
		if (!_queryOptionParser.Resolver.EnableCaseInsensitive)
		{
			return IsSystemQueryOption(queryOptionName);
		}
		string queryOptionName2 = queryOptionName.ToLowerInvariant();
		return IsSystemQueryOption(queryOptionName2);
	}

	public virtual IQueryable ApplyTo(IQueryable query)
	{
		return ApplyTo(query, new ODataQuerySettings());
	}

	public virtual IQueryable ApplyTo(IQueryable query, AllowedQueryOptions ignoreQueryOptions)
	{
		_ignoreQueryOptions = ignoreQueryOptions;
		return ApplyTo(query, new ODataQuerySettings());
	}

	public virtual IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings, AllowedQueryOptions ignoreQueryOptions)
	{
		_ignoreQueryOptions = ignoreQueryOptions;
		return ApplyTo(query, querySettings);
	}

	public virtual IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
	{
		if (query == null)
		{
			throw Error.ArgumentNull("query");
		}
		if (querySettings == null)
		{
			throw Error.ArgumentNull("querySettings");
		}
		IQueryable queryable = query;
		if (IsAvailableODataQueryOption(Apply, AllowedQueryOptions.Apply))
		{
			queryable = Apply.ApplyTo(queryable, querySettings);
			Request.ODataProperties().ApplyClause = Apply.ApplyClause;
			Context.ElementClrType = Apply.ResultClrType;
		}
		if (IsAvailableODataQueryOption(Filter, AllowedQueryOptions.Filter))
		{
			queryable = Filter.ApplyTo(queryable, querySettings);
		}
		if (IsAvailableODataQueryOption(Count, AllowedQueryOptions.Count))
		{
			if (Request.ODataProperties().TotalCountFunc == null)
			{
				Func<long> entityCountFunc = Count.GetEntityCountFunc(queryable);
				if (entityCountFunc != null)
				{
					Request.ODataProperties().TotalCountFunc = entityCountFunc;
				}
			}
			if (ODataCountMediaTypeMapping.IsCountRequest(Request))
			{
				return queryable;
			}
		}
		OrderByQueryOption orderByQueryOption = OrderBy;
		if (querySettings.EnsureStableOrdering && (IsAvailableODataQueryOption(Skip, AllowedQueryOptions.Skip) || IsAvailableODataQueryOption(Top, AllowedQueryOptions.Top) || querySettings.PageSize.HasValue))
		{
			orderByQueryOption = ((orderByQueryOption == null) ? GenerateDefaultOrderBy(Context) : EnsureStableSortOrderBy(orderByQueryOption, Context));
		}
		if (IsAvailableODataQueryOption(orderByQueryOption, AllowedQueryOptions.OrderBy))
		{
			queryable = orderByQueryOption.ApplyTo(queryable, querySettings);
		}
		if (IsAvailableODataQueryOption(Skip, AllowedQueryOptions.Skip))
		{
			queryable = Skip.ApplyTo(queryable, querySettings);
		}
		if (IsAvailableODataQueryOption(Top, AllowedQueryOptions.Top))
		{
			queryable = Top.ApplyTo(queryable, querySettings);
		}
		AddAutoSelectExpandProperties();
		if (SelectExpand != null)
		{
			IQueryable queryable2 = ApplySelectExpand(queryable, querySettings);
			if (queryable2 != null)
			{
				queryable = queryable2;
			}
		}
		int num = -1;
		if (querySettings.PageSize.HasValue)
		{
			num = querySettings.PageSize.Value;
		}
		else if (querySettings.ModelBoundPageSize.HasValue)
		{
			num = querySettings.ModelBoundPageSize.Value;
		}
		if (num > 0)
		{
			queryable = LimitResults(queryable, num, out var resultsLimited);
			if (resultsLimited && Request.RequestUri != null && Request.RequestUri.IsAbsoluteUri && Request.ODataProperties().NextLink == null)
			{
				Uri nextPageLink = Request.GetNextPageLink(num);
				Request.ODataProperties().NextLink = nextPageLink;
			}
		}
		return queryable;
	}

	public virtual object ApplyTo(object entity, ODataQuerySettings querySettings, AllowedQueryOptions ignoreQueryOptions)
	{
		_ignoreQueryOptions = ignoreQueryOptions;
		return ApplyTo(entity, new ODataQuerySettings());
	}

	public virtual object ApplyTo(object entity, ODataQuerySettings querySettings)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		if (querySettings == null)
		{
			throw Error.ArgumentNull("querySettings");
		}
		if (Filter != null || OrderBy != null || Top != null || Skip != null || Count != null)
		{
			throw Error.InvalidOperation(SRResources.NonSelectExpandOnSingleEntity);
		}
		AddAutoSelectExpandProperties();
		if (SelectExpand != null)
		{
			object obj = ApplySelectExpand(entity, querySettings);
			if (obj != null)
			{
				return obj;
			}
		}
		return entity;
	}

	public virtual void Validate(ODataValidationSettings validationSettings)
	{
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (Validator != null)
		{
			Validator.Validate(this, validationSettings);
		}
	}

	private static void ThrowIfEmpty(string queryValue, string queryName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(queryValue))
		{
			throw new ODataException(Error.Format(SRResources.QueryCannotBeEmpty, queryName));
		}
	}

	private static IEnumerable<IEdmStructuralProperty> GetAvailableOrderByProperties(ODataQueryContext context)
	{
		IEdmType elementType = context.ElementType;
		IEdmEntityType val = (IEdmEntityType)(object)((elementType is IEdmEntityType) ? elementType : null);
		if (val != null)
		{
			IEnumerable<IEdmStructuralProperty> source = (ExtensionMethods.Key(val).Any() ? ExtensionMethods.Key(val) : (from property in ExtensionMethods.StructuralProperties((IEdmStructuredType)(object)val)
				where EdmTypeSemantics.IsPrimitive(((IEdmProperty)property).Type) && !EdmTypeSemantics.IsStream(((IEdmProperty)property).Type)
				select property));
			return source.OrderBy((IEdmStructuralProperty property) => ((IEdmNamedElement)property).Name);
		}
		return Enumerable.Empty<IEdmStructuralProperty>();
	}

	private static OrderByQueryOption GenerateDefaultOrderBy(ODataQueryContext context)
	{
		string empty = string.Empty;
		empty = ((!EdmLibHelpers.IsDynamicTypeWrapper(context.ElementClrType)) ? string.Join(",", from property in GetAvailableOrderByProperties(context)
			select ((IEdmNamedElement)property).Name) : string.Join(",", from property in context.ElementClrType.GetProperties()
			where EdmLibHelpers.GetEdmPrimitiveTypeOrNull(property.PropertyType) != null
			select property.Name));
		if (!string.IsNullOrEmpty(empty))
		{
			return new OrderByQueryOption(empty, context);
		}
		return null;
	}

	private static OrderByQueryOption EnsureStableSortOrderBy(OrderByQueryOption orderBy, ODataQueryContext context)
	{
		HashSet<string> usedPropertyNames = new HashSet<string>(from node in orderBy.OrderByNodes.OfType<OrderByPropertyNode>()
			select ((IEdmNamedElement)node.Property).Name);
		IEnumerable<IEdmStructuralProperty> enumerable = from prop in GetAvailableOrderByProperties(context)
			where !usedPropertyNames.Contains(((IEdmNamedElement)prop).Name)
			select prop;
		if (enumerable.Any())
		{
			orderBy = new OrderByQueryOption(orderBy);
			foreach (IEdmStructuralProperty item in enumerable)
			{
				orderBy.OrderByNodes.Add(new OrderByPropertyNode((IEdmProperty)(object)item, (OrderByDirection)0));
			}
		}
		return orderBy;
	}

	internal static IQueryable LimitResults(IQueryable queryable, int limit, out bool resultsLimited)
	{
		MethodInfo methodInfo = _limitResultsGenericMethod.MakeGenericMethod(queryable.ElementType);
		object[] array = new object[3] { queryable, limit, null };
		IQueryable result = methodInfo.Invoke(null, array) as IQueryable;
		resultsLimited = (bool)array[2];
		return result;
	}

	public static IQueryable<T> LimitResults<T>(IQueryable<T> queryable, int limit, out bool resultsLimited)
	{
		TruncatedCollection<T> truncatedCollection = new TruncatedCollection<T>(queryable, limit);
		resultsLimited = truncatedCollection.IsTruncated;
		return truncatedCollection.AsQueryable();
	}

	internal virtual ETag GetETag(EntityTagHeaderValue etagHeaderValue)
	{
		return Request.GetETag(etagHeaderValue);
	}

	internal void AddAutoSelectExpandProperties()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		bool flag = false;
		string text = GetAutoExpandRawValue();
		string text2 = GetAutoSelectRawValue();
		IDictionary<string, string> oDataQueryParameters = GetODataQueryParameters();
		if (!string.IsNullOrEmpty(text) && !text.Equals(RawValues.Expand))
		{
			oDataQueryParameters["$expand"] = text;
			flag = true;
		}
		else
		{
			text = RawValues.Expand;
		}
		if (!string.IsNullOrEmpty(text2) && !text2.Equals(RawValues.Select))
		{
			oDataQueryParameters["$select"] = text2;
			flag = true;
		}
		else
		{
			text2 = RawValues.Select;
		}
		if (flag)
		{
			_queryOptionParser = new ODataQueryOptionParser(Context.Model, Context.ElementType, Context.NavigationSource, oDataQueryParameters);
			SelectExpandQueryOption selectExpand = SelectExpand;
			SelectExpand = new SelectExpandQueryOption(text2, text, Context, _queryOptionParser);
			if (selectExpand != null && selectExpand.LevelsMaxLiteralExpansionDepth > 0)
			{
				SelectExpand.LevelsMaxLiteralExpansionDepth = selectExpand.LevelsMaxLiteralExpansionDepth;
			}
		}
	}

	private IDictionary<string, string> GetODataQueryParameters()
	{
		return (from p in HttpRequestMessageExtensions.GetQueryNameValuePairs(Request)
			where p.Key.StartsWith("$", StringComparison.Ordinal) || p.Key.StartsWith("@", StringComparison.Ordinal)
			select p).ToDictionary((KeyValuePair<string, string> p) => p.Key, (KeyValuePair<string, string> p) => p.Value);
	}

	private string GetAutoSelectRawValue()
	{
		string text = RawValues.Select;
		string text2 = string.Empty;
		IEdmStructuredType targetStructuredType = Context.TargetStructuredType;
		IEdmEntityType val = (IEdmEntityType)(object)((targetStructuredType is IEdmEntityType) ? targetStructuredType : null);
		if (string.IsNullOrEmpty(text))
		{
			IEnumerable<IEdmStructuralProperty> autoSelectProperties = EdmLibHelpers.GetAutoSelectProperties(Context.TargetProperty, Context.TargetStructuredType, Context.Model);
			foreach (IEdmStructuralProperty item in autoSelectProperties)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					text2 += ",";
				}
				if (val != null && (object)((IEdmProperty)item).DeclaringType != val)
				{
					text2 += string.Format(CultureInfo.InvariantCulture, "{0}/", new object[1] { ExtensionMethods.FullTypeName((IEdmType)(object)((IEdmProperty)item).DeclaringType) });
				}
				text2 += ((IEdmNamedElement)item).Name;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text = (string.IsNullOrEmpty(text) ? text2 : string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { text2, text }));
			}
		}
		return text;
	}

	private string GetAutoExpandRawValue()
	{
		string text = RawValues.Expand;
		IEdmStructuredType targetStructuredType = Context.TargetStructuredType;
		IEdmEntityType val = (IEdmEntityType)(object)((targetStructuredType is IEdmEntityType) ? targetStructuredType : null);
		string text2 = string.Empty;
		IEnumerable<IEdmNavigationProperty> autoExpandNavigationProperties = EdmLibHelpers.GetAutoExpandNavigationProperties(Context.TargetProperty, Context.TargetStructuredType, Context.Model, !string.IsNullOrEmpty(RawValues.Select));
		foreach (IEdmNavigationProperty item in autoExpandNavigationProperties)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				text2 += ",";
			}
			if (ExtensionMethods.DeclaringEntityType(item) != val)
			{
				text2 += string.Format(CultureInfo.InvariantCulture, "{0}/", new object[1] { ExtensionMethods.FullTypeName((IEdmType)(object)ExtensionMethods.DeclaringEntityType(item)) });
			}
			text2 += ((IEdmNamedElement)item).Name;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text = (string.IsNullOrEmpty(text) ? text2 : string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { text2, text }));
		}
		return text;
	}

	private void BuildQueryOptions(IDictionary<string, string> queryParameters)
	{
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Expected O, but got Unknown
		foreach (KeyValuePair<string, string> queryParameter in queryParameters)
		{
			switch (queryParameter.Key.ToLowerInvariant())
			{
			case "$filter":
				ThrowIfEmpty(queryParameter.Value, "$filter");
				RawValues.Filter = queryParameter.Value;
				Filter = new FilterQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			case "$orderby":
				ThrowIfEmpty(queryParameter.Value, "$orderby");
				RawValues.OrderBy = queryParameter.Value;
				OrderBy = new OrderByQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			case "$top":
				ThrowIfEmpty(queryParameter.Value, "$top");
				RawValues.Top = queryParameter.Value;
				Top = new TopQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			case "$skip":
				ThrowIfEmpty(queryParameter.Value, "$skip");
				RawValues.Skip = queryParameter.Value;
				Skip = new SkipQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			case "$select":
				RawValues.Select = queryParameter.Value;
				break;
			case "$count":
				ThrowIfEmpty(queryParameter.Value, "$count");
				RawValues.Count = queryParameter.Value;
				Count = new CountQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			case "$expand":
				RawValues.Expand = queryParameter.Value;
				break;
			case "$format":
				RawValues.Format = queryParameter.Value;
				break;
			case "$skiptoken":
				RawValues.SkipToken = queryParameter.Value;
				break;
			case "$deltatoken":
				RawValues.DeltaToken = queryParameter.Value;
				break;
			case "$apply":
				ThrowIfEmpty(queryParameter.Value, "$apply");
				RawValues.Apply = queryParameter.Value;
				Apply = new ApplyQueryOption(queryParameter.Value, Context, _queryOptionParser);
				break;
			}
		}
		if (RawValues.Select != null || RawValues.Expand != null)
		{
			SelectExpand = new SelectExpandQueryOption(RawValues.Select, RawValues.Expand, Context, _queryOptionParser);
		}
		if (ODataCountMediaTypeMapping.IsCountRequest(Request))
		{
			Count = new CountQueryOption("true", Context, new ODataQueryOptionParser(Context.Model, Context.ElementType, Context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string> { { "$count", "true" } }));
		}
	}

	private bool IsAvailableODataQueryOption(object queryOption, AllowedQueryOptions queryOptionFlag)
	{
		if (queryOption != null)
		{
			return (_ignoreQueryOptions & queryOptionFlag) == 0;
		}
		return false;
	}

	private T ApplySelectExpand<T>(T entity, ODataQuerySettings querySettings)
	{
		T result = default(T);
		bool flag = IsAvailableODataQueryOption(SelectExpand.RawSelect, AllowedQueryOptions.Select);
		bool flag2 = IsAvailableODataQueryOption(SelectExpand.RawExpand, AllowedQueryOptions.Expand);
		if (flag || flag2)
		{
			if ((!flag && SelectExpand.RawSelect != null) || (!flag2 && SelectExpand.RawExpand != null))
			{
				SelectExpand = new SelectExpandQueryOption(flag ? RawValues.Select : null, flag2 ? RawValues.Expand : null, SelectExpand.Context);
			}
			SelectExpandClause selectExpandClause = SelectExpand.ProcessLevels();
			SelectExpandQueryOption selectExpandQueryOption = new SelectExpandQueryOption(SelectExpand.RawSelect, SelectExpand.RawExpand, SelectExpand.Context, selectExpandClause);
			Request.ODataProperties().SelectExpandClause = selectExpandClause;
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(IQueryable))
			{
				return (T)selectExpandQueryOption.ApplyTo((IQueryable)(object)entity, querySettings);
			}
			if (typeFromHandle == typeof(object))
			{
				return (T)selectExpandQueryOption.ApplyTo(entity, querySettings);
			}
		}
		return result;
	}
}
[ODataQueryParameterBinding]
public class ODataQueryOptions<TEntity> : ODataQueryOptions
{
	public new ETag<TEntity> IfMatch => base.IfMatch as ETag<TEntity>;

	public new ETag<TEntity> IfNoneMatch => base.IfNoneMatch as ETag<TEntity>;

	public ODataQueryOptions(ODataQueryContext context, HttpRequestMessage request)
		: base(context, request)
	{
		if (base.Context.ElementClrType == null)
		{
			throw Error.Argument("context", SRResources.ElementClrTypeNull, typeof(ODataQueryContext).Name);
		}
		if (context.ElementClrType != typeof(TEntity))
		{
			throw Error.Argument("context", SRResources.EntityTypeMismatch, context.ElementClrType.FullName, typeof(TEntity).FullName);
		}
	}

	public override IQueryable ApplyTo(IQueryable query)
	{
		ValidateQuery(query);
		return base.ApplyTo(query);
	}

	public override IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
	{
		ValidateQuery(query);
		return base.ApplyTo(query, querySettings);
	}

	internal override ETag GetETag(EntityTagHeaderValue etagHeaderValue)
	{
		return base.Request.GetETag<TEntity>(etagHeaderValue);
	}

	private static void ValidateQuery(IQueryable query)
	{
		if (query == null)
		{
			throw Error.ArgumentNull("query");
		}
		if (!typeof(TEntity).IsAssignableFrom(query.ElementType))
		{
			throw Error.Argument("query", SRResources.CannotApplyODataQueryOptionsOfT, typeof(ODataQueryOptions).Name, typeof(TEntity).FullName, typeof(IQueryable).Name, query.ElementType.FullName);
		}
	}
}
