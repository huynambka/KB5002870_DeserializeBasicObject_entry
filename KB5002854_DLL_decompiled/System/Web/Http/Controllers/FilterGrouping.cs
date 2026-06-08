using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;

namespace System.Web.Http.Controllers;

internal class FilterGrouping
{
	private IActionFilter[] _actionFilters;

	private IAuthorizationFilter[] _authorizationFilters;

	private IAuthenticationFilter[] _authenticationFilters;

	private IExceptionFilter[] _exceptionFilters;

	public IActionFilter[] ActionFilters => _actionFilters;

	public IAuthorizationFilter[] AuthorizationFilters => _authorizationFilters;

	public IAuthenticationFilter[] AuthenticationFilters => _authenticationFilters;

	public IExceptionFilter[] ExceptionFilters => _exceptionFilters;

	public FilterGrouping(IEnumerable<FilterInfo> filters)
	{
		List<FilterInfo> list = filters.ToList();
		List<FilterInfo> overrideFilters = list.Where((FilterInfo f) => f.Instance is IOverrideFilter).ToList();
		FilterScope overrideFiltersBeforeScope = SelectLastOverrideScope<IActionFilter>(overrideFilters);
		FilterScope overrideFiltersBeforeScope2 = SelectLastOverrideScope<IAuthorizationFilter>(overrideFilters);
		FilterScope overrideFiltersBeforeScope3 = SelectLastOverrideScope<IAuthenticationFilter>(overrideFilters);
		FilterScope overrideFiltersBeforeScope4 = SelectLastOverrideScope<IExceptionFilter>(overrideFilters);
		_actionFilters = SelectAvailable<IActionFilter>(list, overrideFiltersBeforeScope);
		_authorizationFilters = SelectAvailable<IAuthorizationFilter>(list, overrideFiltersBeforeScope2);
		_authenticationFilters = SelectAvailable<IAuthenticationFilter>(list, overrideFiltersBeforeScope3);
		_exceptionFilters = SelectAvailable<IExceptionFilter>(list, overrideFiltersBeforeScope4);
	}

	private static T[] SelectAvailable<T>(List<FilterInfo> filters, FilterScope overrideFiltersBeforeScope)
	{
		return (from f in filters
			where f.Scope >= overrideFiltersBeforeScope && f.Instance is T
			select (T)f.Instance).ToArray();
	}

	private static FilterScope SelectLastOverrideScope<T>(List<FilterInfo> overrideFilters)
	{
		return overrideFilters.Where((FilterInfo f) => ((IOverrideFilter)f.Instance).FiltersToOverride == typeof(T)).LastOrDefault()?.Scope ?? FilterScope.Global;
	}
}
