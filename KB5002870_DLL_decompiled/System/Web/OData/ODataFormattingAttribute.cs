using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Services;
using System.Web.OData.Formatter;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class ODataFormattingAttribute : Attribute, IControllerConfiguration
{
	public void Initialize(HttpControllerSettings controllerSettings, HttpControllerDescriptor controllerDescriptor)
	{
		if (controllerSettings == null)
		{
			throw Error.ArgumentNull("controllerSettings");
		}
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		MediaTypeFormatterCollection formatters = controllerSettings.Formatters;
		if (!((IEnumerable<MediaTypeFormatter>)formatters).Where((MediaTypeFormatter f) => f != null && Decorator.GetInner<MediaTypeFormatter>(f) is ODataMediaTypeFormatter).Any())
		{
			RemoveFormatters(formatters, ((IEnumerable<MediaTypeFormatter>)formatters).Where((MediaTypeFormatter f) => f is XmlMediaTypeFormatter || f is JsonMediaTypeFormatter));
			formatters.InsertRange(0, (IEnumerable<MediaTypeFormatter>)CreateODataFormatters());
		}
		ServicesContainer services = controllerSettings.Services;
		IActionValueBinder actionValueBinder = ServicesExtensions.GetActionValueBinder(services);
		IActionValueBinder val = (IActionValueBinder)(object)new PerRequestActionValueBinder(actionValueBinder);
		controllerSettings.Services.Replace(typeof(IActionValueBinder), (object)val);
		IContentNegotiator contentNegotiator = ServicesExtensions.GetContentNegotiator(services);
		IContentNegotiator val2 = (IContentNegotiator)(object)new PerRequestContentNegotiator(contentNegotiator);
		controllerSettings.Services.Replace(typeof(IContentNegotiator), (object)val2);
	}

	public virtual IList<ODataMediaTypeFormatter> CreateODataFormatters()
	{
		return ODataMediaTypeFormatters.Create();
	}

	private static void RemoveFormatters(MediaTypeFormatterCollection formatterCollection, IEnumerable<MediaTypeFormatter> formattersToRemove)
	{
		MediaTypeFormatter[] array = formattersToRemove.ToArray();
		foreach (MediaTypeFormatter item in array)
		{
			((Collection<MediaTypeFormatter>)(object)formatterCollection).Remove(item);
		}
	}
}
