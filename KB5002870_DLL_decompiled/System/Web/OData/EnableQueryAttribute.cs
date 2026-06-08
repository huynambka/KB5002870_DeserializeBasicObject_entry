using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public class EnableQueryAttribute : ActionFilterAttribute
{
	private const char CommaSeparator = ',';

	private ODataValidationSettings _validationSettings;

	private string _allowedOrderByProperties;

	private ODataQuerySettings _querySettings;

	public bool EnsureStableOrdering
	{
		get
		{
			return _querySettings.EnsureStableOrdering;
		}
		set
		{
			_querySettings.EnsureStableOrdering = value;
		}
	}

	public HandleNullPropagationOption HandleNullPropagation
	{
		get
		{
			return _querySettings.HandleNullPropagation;
		}
		set
		{
			_querySettings.HandleNullPropagation = value;
		}
	}

	public bool EnableConstantParameterization
	{
		get
		{
			return _querySettings.EnableConstantParameterization;
		}
		set
		{
			_querySettings.EnableConstantParameterization = value;
		}
	}

	public int MaxAnyAllExpressionDepth
	{
		get
		{
			return _validationSettings.MaxAnyAllExpressionDepth;
		}
		set
		{
			_validationSettings.MaxAnyAllExpressionDepth = value;
		}
	}

	public int MaxNodeCount
	{
		get
		{
			return _validationSettings.MaxNodeCount;
		}
		set
		{
			_validationSettings.MaxNodeCount = value;
		}
	}

	public int PageSize
	{
		get
		{
			return _querySettings.PageSize ?? 0;
		}
		set
		{
			_querySettings.PageSize = value;
		}
	}

	public AllowedQueryOptions AllowedQueryOptions
	{
		get
		{
			return _validationSettings.AllowedQueryOptions;
		}
		set
		{
			_validationSettings.AllowedQueryOptions = value;
		}
	}

	public AllowedFunctions AllowedFunctions
	{
		get
		{
			return _validationSettings.AllowedFunctions;
		}
		set
		{
			_validationSettings.AllowedFunctions = value;
		}
	}

	public AllowedArithmeticOperators AllowedArithmeticOperators
	{
		get
		{
			return _validationSettings.AllowedArithmeticOperators;
		}
		set
		{
			_validationSettings.AllowedArithmeticOperators = value;
		}
	}

	public AllowedLogicalOperators AllowedLogicalOperators
	{
		get
		{
			return _validationSettings.AllowedLogicalOperators;
		}
		set
		{
			_validationSettings.AllowedLogicalOperators = value;
		}
	}

	public string AllowedOrderByProperties
	{
		get
		{
			return _allowedOrderByProperties;
		}
		set
		{
			_allowedOrderByProperties = value;
			if (string.IsNullOrEmpty(value))
			{
				_validationSettings.AllowedOrderByProperties.Clear();
				return;
			}
			string[] array = _allowedOrderByProperties.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_validationSettings.AllowedOrderByProperties.Add(array[i].Trim());
			}
		}
	}

	public int MaxSkip
	{
		get
		{
			return _validationSettings.MaxSkip ?? 0;
		}
		set
		{
			_validationSettings.MaxSkip = value;
		}
	}

	public int MaxTop
	{
		get
		{
			return _validationSettings.MaxTop ?? 0;
		}
		set
		{
			_validationSettings.MaxTop = value;
		}
	}

	public int MaxExpansionDepth
	{
		get
		{
			return _validationSettings.MaxExpansionDepth;
		}
		set
		{
			_validationSettings.MaxExpansionDepth = value;
		}
	}

	public int MaxOrderByNodeCount
	{
		get
		{
			return _validationSettings.MaxOrderByNodeCount;
		}
		set
		{
			_validationSettings.MaxOrderByNodeCount = value;
		}
	}

	public EnableQueryAttribute()
	{
		_validationSettings = new ODataValidationSettings();
		_querySettings = new ODataQuerySettings();
	}

	public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
	{
		if (actionExecutedContext == null)
		{
			throw Error.ArgumentNull("actionExecutedContext");
		}
		HttpRequestMessage request = actionExecutedContext.Request;
		if (request == null)
		{
			throw Error.Argument("actionExecutedContext", SRResources.ActionExecutedContextMustHaveRequest);
		}
		HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(request);
		if (configuration == null)
		{
			throw Error.Argument("actionExecutedContext", SRResources.RequestMustContainConfiguration);
		}
		if (actionExecutedContext.ActionContext == null)
		{
			throw Error.Argument("actionExecutedContext", SRResources.ActionExecutedContextMustHaveActionContext);
		}
		HttpActionDescriptor actionDescriptor = actionExecutedContext.ActionContext.ActionDescriptor;
		if (actionDescriptor == null)
		{
			throw Error.Argument("actionExecutedContext", SRResources.ActionContextMustHaveDescriptor);
		}
		HttpResponseMessage response = actionExecutedContext.Response;
		if (response == null || !response.IsSuccessStatusCode || response.Content == null)
		{
			return;
		}
		HttpContent content = response.Content;
		ObjectContent val = (ObjectContent)(object)((content is ObjectContent) ? content : null);
		if (val == null)
		{
			throw Error.Argument("actionExecutedContext", SRResources.QueryingRequiresObjectContent, response.Content.GetType().FullName);
		}
		ODataQueryContext queryContext = null;
		if (!_querySettings.PageSize.HasValue && val.Value != null)
		{
			GetModelBoundPageSize(queryContext, val, request, actionDescriptor, actionExecutedContext);
		}
		if (val.Value == null || !(request.RequestUri != null) || (string.IsNullOrWhiteSpace(request.RequestUri.Query) && !_querySettings.PageSize.HasValue && !_querySettings.ModelBoundPageSize.HasValue && !(val.Value is SingleResult) && !ODataCountMediaTypeMapping.IsCountRequest(request) && !ContainsAutoSelectExpandProperty(val.Value, request, actionDescriptor)))
		{
			return;
		}
		try
		{
			object obj = ExecuteQuery(val.Value, request, actionDescriptor, queryContext);
			if (obj == null && IsNonODataPathOrSingleResult(request, val.Value))
			{
				actionExecutedContext.Response = HttpRequestMessageExtensions.CreateResponse(request, HttpStatusCode.NotFound);
			}
			else
			{
				val.Value = obj;
			}
		}
		catch (NotImplementedException ex)
		{
			actionExecutedContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.UriQueryStringInvalid, ex.Message), (Exception)ex);
		}
		catch (NotSupportedException ex2)
		{
			actionExecutedContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.UriQueryStringInvalid, ex2.Message), (Exception)ex2);
		}
		catch (InvalidOperationException ex3)
		{
			actionExecutedContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.UriQueryStringInvalid, ex3.Message), (Exception)ex3);
		}
	}

	public virtual void ValidateQuery(HttpRequestMessage request, ODataQueryOptions queryOptions)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (queryOptions == null)
		{
			throw Error.ArgumentNull("queryOptions");
		}
		IEnumerable<KeyValuePair<string, string>> queryNameValuePairs = HttpRequestMessageExtensions.GetQueryNameValuePairs(request);
		foreach (KeyValuePair<string, string> item in queryNameValuePairs)
		{
			if (!queryOptions.IsSupportedQueryOption(item.Key) && item.Key.StartsWith("$", StringComparison.Ordinal))
			{
				throw new HttpResponseException(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.QueryParameterNotSupported, item.Key)));
			}
		}
		queryOptions.Validate(_validationSettings);
	}

	public virtual IQueryable ApplyQuery(IQueryable queryable, ODataQueryOptions queryOptions)
	{
		if (queryable == null)
		{
			throw Error.ArgumentNull("queryable");
		}
		if (queryOptions == null)
		{
			throw Error.ArgumentNull("queryOptions");
		}
		return queryOptions.ApplyTo(queryable, _querySettings);
	}

	public virtual object ApplyQuery(object entity, ODataQueryOptions queryOptions)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		if (queryOptions == null)
		{
			throw Error.ArgumentNull("queryOptions");
		}
		return queryOptions.ApplyTo(entity, _querySettings);
	}

	private ODataQueryContext GetODataQueryContext(object response, HttpRequestMessage request, HttpActionDescriptor actionDescriptor)
	{
		Type elementType = GetElementType(response, actionDescriptor);
		IEdmModel model = GetModel(elementType, request, actionDescriptor);
		if (model == null)
		{
			throw Error.InvalidOperation(SRResources.QueryGetModelMustNotReturnNull);
		}
		return new ODataQueryContext(model, elementType, request.ODataProperties().Path);
	}

	private void GetModelBoundPageSize(ODataQueryContext queryContext, ObjectContent responseContent, HttpRequestMessage request, HttpActionDescriptor actionDescriptor, HttpActionExecutedContext actionExecutedContext)
	{
		try
		{
			queryContext = GetODataQueryContext(responseContent.Value, request, actionDescriptor);
		}
		catch (InvalidOperationException ex)
		{
			actionExecutedContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.UriQueryStringInvalid, ex.Message), (Exception)ex);
			return;
		}
		ModelBoundQuerySettings modelBoundQuerySettings = EdmLibHelpers.GetModelBoundQuerySettings(queryContext.TargetProperty, queryContext.TargetStructuredType, queryContext.Model);
		if (modelBoundQuerySettings != null && modelBoundQuerySettings.PageSize.HasValue)
		{
			_querySettings.ModelBoundPageSize = modelBoundQuerySettings.PageSize;
		}
	}

	private object ExecuteQuery(object response, HttpRequestMessage request, HttpActionDescriptor actionDescriptor, ODataQueryContext queryContext)
	{
		if (queryContext == null)
		{
			queryContext = GetODataQueryContext(response, request, actionDescriptor);
		}
		ODataQueryOptions queryOptions = new ODataQueryOptions(queryContext, request);
		ValidateQuery(request, queryOptions);
		if (!(response is IEnumerable enumerable))
		{
			ValidateSelectExpandOnly(queryOptions);
			SingleResult val = (SingleResult)((response is SingleResult) ? response : null);
			if (val == null)
			{
				return ApplyQuery(response, queryOptions);
			}
			IQueryable queryable = val.Queryable;
			queryable = ApplyQuery(queryable, queryOptions);
			return SingleOrDefault(queryable, actionDescriptor);
		}
		IQueryable queryable2 = (enumerable as IQueryable) ?? enumerable.AsQueryable();
		queryable2 = ApplyQuery(queryable2, queryOptions);
		if (ODataCountMediaTypeMapping.IsCountRequest(request))
		{
			long? totalCount = request.ODataProperties().TotalCount;
			if (totalCount.HasValue)
			{
				return totalCount.Value;
			}
		}
		return queryable2;
	}

	public virtual IEdmModel GetModel(Type elementClrType, HttpRequestMessage request, HttpActionDescriptor actionDescriptor)
	{
		IEdmModel val = request.GetModel();
		if ((object)val == EdmCoreModel.Instance || val.GetEdmType(elementClrType) == null)
		{
			val = actionDescriptor.GetEdmModel(elementClrType);
		}
		return val;
	}

	internal static Type GetElementType(object response, HttpActionDescriptor actionDescriptor)
	{
		IEnumerable enumerable = response as IEnumerable;
		if (enumerable == null)
		{
			SingleResult val = (SingleResult)((response is SingleResult) ? response : null);
			if (val == null)
			{
				return response.GetType();
			}
			enumerable = val.Queryable;
		}
		Type implementedIEnumerableType = TypeHelper.GetImplementedIEnumerableType(enumerable.GetType());
		if (implementedIEnumerableType == null)
		{
			throw Error.InvalidOperation(SRResources.FailedToRetrieveTypeToBuildEdmModel, typeof(EnableQueryAttribute).Name, actionDescriptor.ActionName, actionDescriptor.ControllerDescriptor.ControllerName, response.GetType().FullName);
		}
		return implementedIEnumerableType;
	}

	internal static object SingleOrDefault(IQueryable queryable, HttpActionDescriptor actionDescriptor)
	{
		IEnumerator enumerator = queryable.GetEnumerator();
		try
		{
			object result = (enumerator.MoveNext() ? enumerator.Current : null);
			if (enumerator.MoveNext())
			{
				throw new InvalidOperationException(Error.Format(SRResources.SingleResultHasMoreThanOneEntity, actionDescriptor.ActionName, actionDescriptor.ControllerDescriptor.ControllerName, typeof(SingleResult).Name));
			}
			return result;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	internal static void ValidateSelectExpandOnly(ODataQueryOptions queryOptions)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (queryOptions.Filter != null || queryOptions.Count != null || queryOptions.OrderBy != null || queryOptions.Skip != null || queryOptions.Top != null)
		{
			throw new ODataException(Error.Format(SRResources.NonSelectExpandOnSingleEntity));
		}
	}

	private bool ContainsAutoSelectExpandProperty(object response, HttpRequestMessage request, HttpActionDescriptor actionDescriptor)
	{
		Type elementType = GetElementType(response, actionDescriptor);
		IEdmModel model = GetModel(elementType, request, actionDescriptor);
		if (model == null)
		{
			throw Error.InvalidOperation(SRResources.QueryGetModelMustNotReturnNull);
		}
		IEdmType edmType = model.GetEdmType(elementType);
		IEdmEntityType val = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		IEdmType edmType2 = model.GetEdmType(elementType);
		IEdmStructuredType structuredType = (IEdmStructuredType)(object)((edmType2 is IEdmStructuredType) ? edmType2 : null);
		IEdmProperty property = null;
		if (request.ODataProperties().Path != null)
		{
			EdmLibHelpers.GetPropertyAndStructuredTypeFromPath(request.ODataProperties().Path.Segments, out property, out structuredType, out var _);
		}
		if (val != null)
		{
			List<IEdmEntityType> list = new List<IEdmEntityType>();
			list.Add(val);
			list.AddRange(EdmLibHelpers.GetAllDerivedEntityTypes(val, model));
			foreach (IEdmEntityType entityType in list)
			{
				IEnumerable<IEdmNavigationProperty> enumerable = ((entityType == val) ? ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)entityType) : ExtensionMethods.DeclaredNavigationProperties((IEdmStructuredType)(object)entityType));
				if (enumerable != null && enumerable.Any((IEdmNavigationProperty navigationProperty) => EdmLibHelpers.IsAutoExpand((IEdmProperty)(object)navigationProperty, property, (IEdmStructuredType)(object)entityType, model)))
				{
					return true;
				}
				IEnumerable<IEdmStructuralProperty> enumerable2 = ((entityType == val) ? ExtensionMethods.StructuralProperties((IEdmStructuredType)(object)entityType) : ExtensionMethods.DeclaredStructuralProperties((IEdmStructuredType)(object)entityType));
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (IEdmStructuralProperty item in enumerable2)
				{
					if (EdmLibHelpers.IsAutoSelect((IEdmProperty)(object)item, property, (IEdmStructuredType)(object)entityType, model))
					{
						return true;
					}
				}
			}
		}
		else if (structuredType != null)
		{
			IEnumerable<IEdmStructuralProperty> enumerable3 = ExtensionMethods.StructuralProperties(structuredType);
			if (enumerable3 != null)
			{
				foreach (IEdmStructuralProperty item2 in enumerable3)
				{
					if (EdmLibHelpers.IsAutoSelect((IEdmProperty)(object)item2, property, structuredType, model))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool IsNonODataPathOrSingleResult(HttpRequestMessage request, object value)
	{
		if (request.ODataProperties().Path != null)
		{
			return value is SingleResult;
		}
		return true;
	}
}
