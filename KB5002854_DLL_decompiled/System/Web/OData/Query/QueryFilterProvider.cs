using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace System.Web.OData.Query;

public class QueryFilterProvider : IFilterProvider
{
	public IActionFilter QueryFilter { get; private set; }

	public QueryFilterProvider(IActionFilter queryFilter)
	{
		if (queryFilter == null)
		{
			throw Error.ArgumentNull("queryFilter");
		}
		QueryFilter = queryFilter;
	}

	public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (actionDescriptor != null && (IsIQueryable(actionDescriptor.ReturnType) || typeof(SingleResult).IsAssignableFrom(actionDescriptor.ReturnType)) && !actionDescriptor.GetParameters().Any((HttpParameterDescriptor parameter) => typeof(ODataQueryOptions).IsAssignableFrom(parameter.ParameterType)))
		{
			return (IEnumerable<FilterInfo>)(object)new FilterInfo[1]
			{
				new FilterInfo((IFilter)(object)QueryFilter, (FilterScope)0)
			};
		}
		return Enumerable.Empty<FilterInfo>();
	}

	internal static bool IsIQueryable(Type type)
	{
		if (!(type == typeof(IQueryable)))
		{
			if (type != null && type.IsGenericType)
			{
				return type.GetGenericTypeDefinition() == typeof(IQueryable<>);
			}
			return false;
		}
		return true;
	}
}
