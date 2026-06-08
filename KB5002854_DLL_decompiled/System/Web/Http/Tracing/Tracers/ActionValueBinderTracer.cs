using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ActionValueBinderTracer : IActionValueBinder, IDecorator<IActionValueBinder>
{
	private readonly IActionValueBinder _innerBinder;

	private readonly ITraceWriter _traceWriter;

	public IActionValueBinder Inner => _innerBinder;

	public ActionValueBinderTracer(IActionValueBinder innerBinder, ITraceWriter traceWriter)
	{
		_innerBinder = innerBinder;
		_traceWriter = traceWriter;
	}

	HttpActionBinding IActionValueBinder.GetBinding(HttpActionDescriptor actionDescriptor)
	{
		HttpActionBinding binding = _innerBinder.GetBinding(actionDescriptor);
		if (binding == null)
		{
			return null;
		}
		HttpParameterBinding[] parameterBindings = binding.ParameterBindings;
		HttpParameterBinding[] array = new HttpParameterBinding[parameterBindings.Length];
		for (int i = 0; i < array.Length; i++)
		{
			HttpParameterBinding httpParameterBinding = parameterBindings[i];
			FormatterParameterBinding formatterParameterBinding = httpParameterBinding as FormatterParameterBinding;
			array[i] = ((formatterParameterBinding != null) ? ((HttpParameterBinding)new FormatterParameterBindingTracer(formatterParameterBinding, _traceWriter)) : ((HttpParameterBinding)new HttpParameterBindingTracer(httpParameterBinding, _traceWriter)));
		}
		binding.ParameterBindings = array;
		if (!(binding is HttpActionBindingTracer))
		{
			return new HttpActionBindingTracer(binding, _traceWriter);
		}
		return binding;
	}
}
