using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher;

public interface IHttpControllerActivator
{
	IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType);
}
