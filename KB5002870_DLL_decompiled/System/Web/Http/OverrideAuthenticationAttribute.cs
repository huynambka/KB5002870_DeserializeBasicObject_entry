using System.Web.Http.Filters;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public sealed class OverrideAuthenticationAttribute : Attribute, IOverrideFilter, IFilter
{
	public bool AllowMultiple => false;

	public Type FiltersToOverride => typeof(IAuthenticationFilter);
}
