using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Validation;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
internal sealed class NonValidatingParameterBindingAttribute : ParameterBindingAttribute
{
	private sealed class NonValidatingParameterBinding : PerRequestParameterBinding
	{
		public NonValidatingParameterBinding(HttpParameterDescriptor descriptor, IEnumerable<MediaTypeFormatter> formatters)
			: base(descriptor, formatters)
		{
		}

		protected override HttpParameterBinding CreateInnerBinding(IEnumerable<MediaTypeFormatter> perRequestFormatters)
		{
			return ParameterBindingExtensions.BindWithFormatter(((HttpParameterBinding)this).Descriptor, perRequestFormatters, (IBodyModelValidator)null);
		}
	}

	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)parameter.Configuration.Formatters;
		return (HttpParameterBinding)(object)new NonValidatingParameterBinding(parameter, formatters);
	}
}
