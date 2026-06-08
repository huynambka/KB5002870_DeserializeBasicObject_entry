using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class OverrideFilterTracer : FilterTracer, IOverrideFilter, IFilter, IDecorator<IOverrideFilter>
{
	private readonly IOverrideFilter _innerFilter;

	public new IOverrideFilter Inner => _innerFilter;

	public Type FiltersToOverride => _innerFilter.FiltersToOverride;

	public OverrideFilterTracer(IOverrideFilter innerFilter, ITraceWriter traceWriter)
		: base(innerFilter, traceWriter)
	{
		_innerFilter = innerFilter;
	}
}
