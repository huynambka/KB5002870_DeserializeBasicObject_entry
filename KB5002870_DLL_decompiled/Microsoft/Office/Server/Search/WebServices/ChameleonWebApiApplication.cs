using System;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonWebApiApplication : HttpApplication
{
	protected void Application_Start()
	{
		SearchServiceApplication ssa = SearchServiceApplication.GetApplicationByName("Search");
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(36275024u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Unable to initialize endpoint because no ssa was found");
			throw new ArgumentNullException("Can not get ssa on farm");
		}
		Action<HttpConfiguration> action = delegate(HttpConfiguration config)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			HttpControllerDispatcher dispatcher = new HttpControllerDispatcher(config);
			WebApiConfig.Register(config, WebApiConfig.CreateHandlersWithSsaId((HttpMessageHandler)(object)dispatcher, ((SPPersistedObject)ssa).Id));
		};
		GlobalConfiguration.Configure(action);
		GlobalConfiguration.Configuration.MessageHandlers.Add(new FlightHandler());
	}
}
