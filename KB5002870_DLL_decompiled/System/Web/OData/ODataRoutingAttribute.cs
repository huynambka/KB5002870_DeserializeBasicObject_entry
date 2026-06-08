using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ValueProviders;
using System.Web.OData.Routing;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class ODataRoutingAttribute : Attribute, IControllerConfiguration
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
		ServicesContainer services = controllerSettings.Services;
		IHttpActionSelector actionSelector = ServicesExtensions.GetActionSelector(services);
		IHttpActionSelector val = (IHttpActionSelector)(object)new ODataActionSelector(actionSelector);
		services.Replace(typeof(IHttpActionSelector), (object)val);
		services.Insert(typeof(ValueProviderFactory), 0, (object)new ODataValueProviderFactory());
	}
}
