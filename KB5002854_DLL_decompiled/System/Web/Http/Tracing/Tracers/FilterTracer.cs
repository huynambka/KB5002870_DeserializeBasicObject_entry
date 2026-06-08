using System.Collections.Generic;
using System.Web.Http.Filters;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class FilterTracer : IFilter, IDecorator<IFilter>
{
	public IFilter Inner => InnerFilter;

	public IFilter InnerFilter { get; set; }

	public ITraceWriter TraceWriter { get; set; }

	public bool AllowMultiple => InnerFilter.AllowMultiple;

	public FilterTracer(IFilter innerFilter, ITraceWriter traceWriter)
	{
		InnerFilter = innerFilter;
		TraceWriter = traceWriter;
	}

	public static IEnumerable<IFilter> CreateFilterTracers(IFilter filter, ITraceWriter traceWriter)
	{
		List<IFilter> list = new List<IFilter>();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (filter is ActionFilterAttribute innerFilter)
		{
			list.Add(new ActionFilterAttributeTracer(innerFilter, traceWriter));
			flag = true;
		}
		if (filter is AuthorizationFilterAttribute innerFilter2)
		{
			list.Add(new AuthorizationFilterAttributeTracer(innerFilter2, traceWriter));
			flag2 = true;
		}
		if (filter is ExceptionFilterAttribute innerFilter3)
		{
			list.Add(new ExceptionFilterAttributeTracer(innerFilter3, traceWriter));
			flag3 = true;
		}
		if (filter is IActionFilter innerFilter4 && !flag)
		{
			list.Add(new ActionFilterTracer(innerFilter4, traceWriter));
		}
		if (filter is IAuthorizationFilter innerFilter5 && !flag2)
		{
			list.Add(new AuthorizationFilterTracer(innerFilter5, traceWriter));
		}
		if (filter is IAuthenticationFilter innerFilter6)
		{
			list.Add(new AuthenticationFilterTracer(innerFilter6, traceWriter));
		}
		if (filter is IExceptionFilter innerFilter7 && !flag3)
		{
			list.Add(new ExceptionFilterTracer(innerFilter7, traceWriter));
		}
		if (filter is IOverrideFilter innerFilter8)
		{
			list.Add(new OverrideFilterTracer(innerFilter8, traceWriter));
		}
		if (list.Count == 0)
		{
			list.Add(new FilterTracer(filter, traceWriter));
		}
		return list;
	}

	public static IEnumerable<FilterInfo> CreateFilterTracers(FilterInfo filter, ITraceWriter traceWriter)
	{
		IFilter instance = filter.Instance;
		IEnumerable<IFilter> enumerable = CreateFilterTracers(instance, traceWriter);
		List<FilterInfo> list = new List<FilterInfo>();
		foreach (IFilter item in enumerable)
		{
			list.Add(new FilterInfo(item, filter.Scope));
		}
		return list;
	}

	public static bool IsFilterTracer(IFilter filter)
	{
		if (!(filter is FilterTracer) && !(filter is ActionFilterAttributeTracer) && !(filter is AuthorizationFilterAttributeTracer))
		{
			return filter is ExceptionFilterAttributeTracer;
		}
		return true;
	}
}
