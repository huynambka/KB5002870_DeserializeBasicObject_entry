using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Internal;

internal static class HttpParameterBindingExtensions
{
	public static bool WillReadUri(this HttpParameterBinding parameterBinding)
	{
		if (parameterBinding == null)
		{
			throw Error.ArgumentNull("parameterBinding");
		}
		if (parameterBinding is IValueProviderParameterBinding { ValueProviderFactories: var valueProviderFactories } && valueProviderFactories.Any() && valueProviderFactories.All((ValueProviderFactory factory) => factory is IUriValueProviderFactory))
		{
			return true;
		}
		return false;
	}
}
