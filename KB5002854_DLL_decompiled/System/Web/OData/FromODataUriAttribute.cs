using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using System.Web.OData.Formatter;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public sealed class FromODataUriAttribute : ModelBinderAttribute
{
	private static readonly ModelBinderProvider _provider = (ModelBinderProvider)(object)new ODataModelBinderProvider();

	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (parameter == null)
		{
			throw Error.ArgumentNull("parameter");
		}
		IModelBinder binder = _provider.GetBinder(parameter.Configuration, parameter.ParameterType);
		IEnumerable<ValueProviderFactory> valueProviderFactories = ((ModelBinderAttribute)this).GetValueProviderFactories(parameter.Configuration);
		return (HttpParameterBinding)new ModelBinderParameterBinding(parameter, binder, valueProviderFactories);
	}
}
