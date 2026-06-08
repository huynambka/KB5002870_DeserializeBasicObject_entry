using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.WebServices;

public sealed class DelveApiControllerSelector : IHttpControllerSelector
{
	private HttpConfiguration config;

	private HttpControllerDescriptor descriptor;

	public DelveApiControllerSelector(HttpConfiguration configuration)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		config = configuration;
		descriptor = new HttpControllerDescriptor(config, "DelveApi", typeof(DelveApiController));
	}

	public IDictionary<string, HttpControllerDescriptor> GetControllerMapping()
	{
		Dictionary<string, HttpControllerDescriptor> dictionary = new Dictionary<string, HttpControllerDescriptor>();
		dictionary.Add("DelveApi", descriptor);
		return dictionary;
	}

	public HttpControllerDescriptor SelectController(HttpRequestMessage request)
	{
		return descriptor;
	}
}
