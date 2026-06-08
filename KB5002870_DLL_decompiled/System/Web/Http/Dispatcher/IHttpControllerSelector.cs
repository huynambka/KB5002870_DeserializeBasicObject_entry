using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher;

public interface IHttpControllerSelector
{
	HttpControllerDescriptor SelectController(HttpRequestMessage request);

	IDictionary<string, HttpControllerDescriptor> GetControllerMapping();
}
