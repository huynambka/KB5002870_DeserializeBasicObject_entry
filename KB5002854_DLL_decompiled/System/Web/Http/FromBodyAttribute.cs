using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Validation;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public sealed class FromBodyAttribute : ParameterBindingAttribute
{
	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		if (parameter == null)
		{
			throw Error.ArgumentNull("parameter");
		}
		IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)parameter.Configuration.Formatters;
		IBodyModelValidator bodyModelValidator = parameter.Configuration.Services.GetBodyModelValidator();
		return parameter.BindWithFormatter(formatters, bodyModelValidator);
	}
}
