using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding;

public class DefaultActionValueBinder : IActionValueBinder
{
	public virtual HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor)
	{
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		HttpParameterDescriptor[] array = actionDescriptor.GetParameters().ToArray();
		HttpParameterBinding[] bindings = Array.ConvertAll(array, GetParameterBinding);
		HttpActionBinding httpActionBinding = new HttpActionBinding(actionDescriptor, bindings);
		EnsureOneBodyParameter(httpActionBinding);
		return httpActionBinding;
	}

	private static void EnsureOneBodyParameter(HttpActionBinding actionBinding)
	{
		IList<HttpParameterDescriptor> parameters = actionBinding.ActionDescriptor.GetParameters();
		int num = -1;
		for (int i = 0; i < actionBinding.ParameterBindings.Length; i++)
		{
			if (actionBinding.ParameterBindings[i].WillReadBody)
			{
				if (num >= 0)
				{
					string parameterName = parameters[num].ParameterName;
					string parameterName2 = parameters[i].ParameterName;
					string message = Error.Format(SRResources.ParameterBindingCantHaveMultipleBodyParameters, parameterName, parameterName2);
					actionBinding.ParameterBindings[i] = new ErrorParameterBinding(parameters[i], message);
					actionBinding.ParameterBindings[num] = new ErrorParameterBinding(parameters[num], message);
				}
				else
				{
					num = i;
				}
			}
		}
	}

	protected virtual HttpParameterBinding GetParameterBinding(HttpParameterDescriptor parameter)
	{
		ParameterBindingAttribute parameterBinderAttribute = parameter.ParameterBinderAttribute;
		if (parameterBinderAttribute != null)
		{
			return parameterBinderAttribute.GetBinding(parameter);
		}
		ParameterBindingRulesCollection parameterBindingRules = parameter.Configuration.ParameterBindingRules;
		if (parameterBindingRules != null)
		{
			HttpParameterBinding httpParameterBinding = parameterBindingRules.LookupBinding(parameter);
			if (httpParameterBinding != null)
			{
				return httpParameterBinding;
			}
		}
		Type parameterType = parameter.ParameterType;
		if (TypeHelper.CanConvertFromString(parameterType))
		{
			return parameter.BindWithAttribute(new FromUriAttribute());
		}
		parameterBinderAttribute = new FromBodyAttribute();
		return parameterBinderAttribute.GetBinding(parameter);
	}

	internal static ParameterBindingRulesCollection GetDefaultParameterBinders()
	{
		ParameterBindingRulesCollection parameterBindingRulesCollection = new ParameterBindingRulesCollection();
		parameterBindingRulesCollection.Add(typeof(CancellationToken), (HttpParameterDescriptor parameter) => new CancellationTokenParameterBinding(parameter));
		parameterBindingRulesCollection.Add(typeof(HttpRequestMessage), (HttpParameterDescriptor parameter) => new HttpRequestParameterBinding(parameter));
		parameterBindingRulesCollection.Add((HttpParameterDescriptor parameter) => (!typeof(HttpContent).IsAssignableFrom(parameter.ParameterType)) ? null : parameter.BindAsError(Error.Format(SRResources.ParameterBindingIllegalType, parameter.ParameterType.Name, parameter.ParameterName)));
		return parameterBindingRulesCollection;
	}
}
