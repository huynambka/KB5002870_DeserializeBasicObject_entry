using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;

namespace System.Web.OData;

internal class PerRequestActionValueBinder : IActionValueBinder
{
	private IActionValueBinder _innerActionValueBinder;

	public PerRequestActionValueBinder(IActionValueBinder innerActionValueBinder)
	{
		if (innerActionValueBinder == null)
		{
			throw Error.ArgumentNull("innerActionValueBinder");
		}
		_innerActionValueBinder = innerActionValueBinder;
	}

	public HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor)
	{
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		HttpActionBinding binding = _innerActionValueBinder.GetBinding(actionDescriptor);
		if (binding == null)
		{
			return null;
		}
		HttpParameterBinding[] parameterBindings = binding.ParameterBindings;
		if (parameterBindings != null)
		{
			for (int i = 0; i < binding.ParameterBindings.Length; i++)
			{
				HttpParameterBinding val = binding.ParameterBindings[i];
				if (val != null && val is FormatterParameterBinding)
				{
					binding.ParameterBindings[i] = (HttpParameterBinding)(object)new PerRequestParameterBinding(val.Descriptor, (IEnumerable<MediaTypeFormatter>)actionDescriptor.Configuration.Formatters);
				}
			}
		}
		return binding;
	}
}
