using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Routing;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.Tracing;

internal static class FormattingUtilities
{
	public static readonly string NullMessage = "null";

	public static string ActionArgumentsToString(IDictionary<string, object> actionArguments)
	{
		return string.Join(", ", actionArguments.Keys.Select((string k) => k + "=" + ValueToString(actionArguments[k], CultureInfo.CurrentCulture)));
	}

	public static string ActionDescriptorToString(HttpActionDescriptor actionDescriptor)
	{
		string text = string.Join(", ", from p in actionDescriptor.GetParameters()
			select p.ParameterType.Name + " " + p.ParameterName);
		return actionDescriptor.ActionName + "(" + text + ")";
	}

	public static string ActionInvokeToString(HttpActionContext actionContext)
	{
		return ActionInvokeToString(actionContext.ActionDescriptor.ActionName, actionContext.ActionArguments);
	}

	public static string ActionInvokeToString(string actionName, IDictionary<string, object> arguments)
	{
		return actionName + "(" + ActionArgumentsToString(arguments) + ")";
	}

	public static string FormattersToString(IEnumerable<MediaTypeFormatter> formatters)
	{
		return string.Join(", ", formatters.Select((MediaTypeFormatter f) => ((object)f).GetType().Name));
	}

	public static string ModelBinderToString(ModelBinderProvider provider)
	{
		if (!(provider is CompositeModelBinderProvider compositeModelBinderProvider))
		{
			return provider.GetType().Name;
		}
		string text = string.Join(", ", compositeModelBinderProvider.Providers.Select(ModelBinderToString));
		return provider.GetType().Name + "(" + text + ")";
	}

	public static string ModelStateToString(ModelStateDictionary modelState)
	{
		if (modelState.IsValid)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in modelState.Keys)
		{
			ModelState modelState2 = modelState[key];
			if (modelState2.Errors.Count <= 0)
			{
				continue;
			}
			foreach (ModelError error in modelState2.Errors)
			{
				string value = Error.Format(SRResources.TraceModelStateErrorMessage, key, error.ErrorMessage);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString();
	}

	public static string RouteToString(IHttpRouteData routeData)
	{
		return string.Join(",", routeData.Values.Select((KeyValuePair<string, object> pair) => Error.Format("{0}:{1}", pair.Key, pair.Value)));
	}

	public static string ValueProviderToString(IValueProvider provider)
	{
		if (!(provider is CompositeValueProvider source))
		{
			return provider.GetType().Name;
		}
		string text = string.Join(", ", source.Select(ValueProviderToString));
		return provider.GetType().Name + "(" + text + ")";
	}

	public static string ValueToString(object value, CultureInfo cultureInfo)
	{
		if (value == null)
		{
			return NullMessage;
		}
		return Convert.ToString(value, cultureInfo);
	}
}
