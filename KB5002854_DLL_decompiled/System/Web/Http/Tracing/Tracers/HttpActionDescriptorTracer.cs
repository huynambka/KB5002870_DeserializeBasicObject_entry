using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpActionDescriptorTracer : HttpActionDescriptor, IDecorator<HttpActionDescriptor>
{
	private const string ExecuteMethodName = "ExecuteAsync";

	private readonly HttpActionDescriptor _innerDescriptor;

	private readonly ITraceWriter _traceWriter;

	public HttpActionDescriptor Inner => _innerDescriptor;

	public override ConcurrentDictionary<object, object> Properties => _innerDescriptor.Properties;

	public override HttpActionBinding ActionBinding
	{
		get
		{
			return _innerDescriptor.ActionBinding;
		}
		set
		{
			_innerDescriptor.ActionBinding = value;
		}
	}

	public override Collection<HttpMethod> SupportedHttpMethods => _innerDescriptor.SupportedHttpMethods;

	public override string ActionName => _innerDescriptor.ActionName;

	public override IActionResultConverter ResultConverter => _innerDescriptor.ResultConverter;

	public override Type ReturnType => _innerDescriptor.ReturnType;

	public HttpActionDescriptorTracer(HttpControllerContext controllerContext, HttpActionDescriptor innerDescriptor, ITraceWriter traceWriter)
		: base(controllerContext.ControllerDescriptor)
	{
		_innerDescriptor = innerDescriptor;
		_traceWriter = traceWriter;
	}

	public override Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(controllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, _innerDescriptor.GetType().Name, "ExecuteAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceInvokingAction, FormattingUtilities.ActionInvokeToString(ActionName, arguments));
		}, () => _innerDescriptor.ExecuteAsync(controllerContext, arguments, cancellationToken), delegate(TraceRecord tr, object value)
		{
			tr.Message = Error.Format(SRResources.TraceActionReturnValue, FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture));
		}, null);
	}

	public override Collection<T> GetCustomAttributes<T>()
	{
		return _innerDescriptor.GetCustomAttributes<T>();
	}

	public override Collection<T> GetCustomAttributes<T>(bool inherit)
	{
		return _innerDescriptor.GetCustomAttributes<T>(inherit);
	}

	public override Collection<IFilter> GetFilters()
	{
		List<IFilter> list = new List<IFilter>(_innerDescriptor.GetFilters());
		List<IFilter> list2 = new List<IFilter>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			if (FilterTracer.IsFilterTracer(list[i]))
			{
				list2.Add(list[i]);
				continue;
			}
			IEnumerable<IFilter> enumerable = FilterTracer.CreateFilterTracers(list[i], _traceWriter);
			foreach (IFilter item in enumerable)
			{
				list2.Add(item);
			}
		}
		return new Collection<IFilter>(list2);
	}

	public override Collection<FilterInfo> GetFilterPipeline()
	{
		List<FilterInfo> list = new List<FilterInfo>(_innerDescriptor.GetFilterPipeline());
		List<FilterInfo> list2 = new List<FilterInfo>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			if (FilterTracer.IsFilterTracer(list[i].Instance))
			{
				list2.Add(list[i]);
				continue;
			}
			IEnumerable<FilterInfo> enumerable = FilterTracer.CreateFilterTracers(list[i], _traceWriter);
			foreach (FilterInfo item in enumerable)
			{
				list2.Add(item);
			}
		}
		return new Collection<FilterInfo>(list2);
	}

	public override Collection<HttpParameterDescriptor> GetParameters()
	{
		return _innerDescriptor.GetParameters();
	}
}
