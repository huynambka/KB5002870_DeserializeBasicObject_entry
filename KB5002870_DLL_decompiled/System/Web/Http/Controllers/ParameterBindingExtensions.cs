using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Controllers;

public static class ParameterBindingExtensions
{
	public static HttpParameterBinding BindAsError(this HttpParameterDescriptor parameter, string message)
	{
		return new ErrorParameterBinding(parameter, message);
	}

	public static HttpParameterBinding BindWithAttribute(this HttpParameterDescriptor parameter, ParameterBindingAttribute attribute)
	{
		return attribute.GetBinding(parameter);
	}

	public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter)
	{
		return parameter.BindWithAttribute(new ModelBinderAttribute());
	}

	public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder)
	{
		HttpConfiguration configuration = parameter.Configuration;
		IEnumerable<ValueProviderFactory> valueProviderFactories = new ModelBinderAttribute().GetValueProviderFactories(configuration);
		return parameter.BindWithModelBinding(binder, valueProviderFactories);
	}

	public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, params ValueProviderFactory[] valueProviderFactories)
	{
		return parameter.BindWithModelBinding((IEnumerable<ValueProviderFactory>)valueProviderFactories);
	}

	public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IEnumerable<ValueProviderFactory> valueProviderFactories)
	{
		HttpConfiguration configuration = parameter.Configuration;
		IModelBinder modelBinder = new ModelBinderAttribute().GetModelBinder(configuration, parameter.ParameterType);
		return new ModelBinderParameterBinding(parameter, modelBinder, valueProviderFactories);
	}

	public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder, IEnumerable<ValueProviderFactory> valueProviderFactories)
	{
		return new ModelBinderParameterBinding(parameter, binder, valueProviderFactories);
	}

	public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter)
	{
		HttpConfiguration configuration = parameter.Configuration;
		IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)configuration.Formatters;
		IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
		return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
	}

	public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, params MediaTypeFormatter[] formatters)
	{
		return parameter.BindWithFormatter((IEnumerable<MediaTypeFormatter>)formatters);
	}

	public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters)
	{
		HttpConfiguration configuration = parameter.Configuration;
		IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
		return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
	}

	public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters, IBodyModelValidator bodyModelValidator)
	{
		return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
	}
}
