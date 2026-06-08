namespace System.Web.Http.Filters;

public interface IOverrideFilter : IFilter
{
	Type FiltersToOverride { get; }
}
